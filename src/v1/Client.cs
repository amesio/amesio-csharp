// Copyright (c) Amesio <support@amesio.com>

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Amesio.Sdk.V1;

/// <summary>
/// HTTP client for communicating with the Amesio API.
/// </summary>
/// <remarks>
/// Every request carries <c>X-User-Agent</c>: <c>amesio-csharp/&lt;version&gt;</c>, behind any
/// <c>userAgentProducts</c>, such as <c>my-crm-sync/2.1.0 amesio-csharp/1.2.3</c>. The SDK never sets
/// <c>User-Agent</c>, which stays whatever <c>HttpClient</c> or the browser sends. A header in
/// <c>headers</c> is sent as given, and an <c>X-User-Agent</c> there replaces the SDK's.
/// <c>telemetryDisabled</c>, or the environment variable <c>AMESIO_TELEMETRY_DISABLED</c> set to
/// <c>1</c> or <c>true</c> (read outside a browser only), sends no <c>X-User-Agent</c>.
/// </remarks>
public sealed class Client : IDisposable
{
    /// <summary>
    /// SDK version.
    /// </summary>
    public const string Version = "1.0.8";

    /// <summary>
    /// The SDK's own product. Each client puts its own products in front of it.
    /// </summary>
    private const string UserAgent = $"amesio-csharp/{Version}";

    /// <summary>
    /// One <c>name/version</c> product, both halves RFC 9110 token characters. <c>\z</c>, not <c>$</c>,
    /// which would also accept a trailing newline.
    /// </summary>
    private static readonly Regex UserAgentProduct = new(@"^[!#$%&'*+.^_`|~0-9A-Za-z-]+/[!#$%&'*+.^_`|~0-9A-Za-z-]+\z");

    private const int MaxUserAgentProducts = 8;

    private const int MaxUserAgentProductLength = 64;

    private const string TelemetryDisabledVariable = "AMESIO_TELEMETRY_DISABLED";

    private readonly HttpClient _httpClient;
    private readonly Dictionary<string, string> _defaultHeaders;
    private readonly int _maxRetries;
    private readonly double _retryBaseDelay;

    /// <summary>
    /// Create a new Client with the given configuration options.
    /// </summary>
    /// <param name="endpoint">Base URL for the API.</param>
    /// <param name="apiKey">Workspace API key, sent in the <c>X-API-Key</c> header.</param>
    /// <param name="headers">Default headers to include in every request.</param>
    /// <param name="timeout">Request timeout in seconds.</param>
    /// <param name="maxRetries">Maximum number of retries for retryable errors.</param>
    /// <param name="retryBaseDelay">Base delay in seconds for exponential backoff.</param>
    /// <param name="accessToken">
    /// OAuth access token of an installed app, sent as <c>Authorization: Bearer &lt;token&gt;</c>. Pass
    /// <c>apiKey</c> or <c>accessToken</c>, not both; an empty string counts as not given.
    /// </param>
    /// <param name="userAgentProducts">
    /// What is built on this SDK, named in front of <c>amesio-csharp/&lt;version&gt;</c> in the order given, such as
    /// <c>new[] { "my-crm-sync/2.1.0" }</c>. Each entry is one <c>name/version</c> product of RFC 9110 token
    /// characters, at most 64 characters long; any other entry is ignored, and only the first 8 valid entries are kept.
    /// </param>
    /// <param name="telemetryDisabled">
    /// Send no <c>X-User-Agent</c>, and ignore <c>userAgentProducts</c>; headers in <c>headers</c> still go out
    /// untouched. Outside a browser, setting the environment variable
    /// <c>AMESIO_TELEMETRY_DISABLED</c> to <c>1</c> or <c>true</c> (any case) has the same effect.
    /// </param>
    /// <exception cref="ArgumentException">Both <c>apiKey</c> and <c>accessToken</c> are given.</exception>
    public Client(
        string endpoint = "https://api.amesio.com",
        string? apiKey = null,
        Dictionary<string, string>? headers = null,
        double timeout = 30.0,
        int maxRetries = 3,
        double retryBaseDelay = 0.5,
        string? accessToken = null,
        IEnumerable<string>? userAgentProducts = null,
        bool telemetryDisabled = false)
    {
        // Refused before anything is built: which credential to send would be ambiguous.
        if (!string.IsNullOrEmpty(apiKey) && !string.IsNullOrEmpty(accessToken))
        {
            throw new ArgumentException("Pass either apiKey or accessToken to the Amesio client, not both.");
        }

        _maxRetries = maxRetries;
        _retryBaseDelay = retryBaseDelay;

        // Case-insensitive, so the caller's own headers replace the SDK's however they are spelled.
        _defaultHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (!telemetryDisabled && !IsTelemetryDisabledByEnvironment())
        {
            _defaultHeaders["X-User-Agent"] = UserAgentWith(userAgentProducts);
        }

        foreach (var header in headers ?? new Dictionary<string, string>())
        {
            _defaultHeaders[header.Key] = header.Value;
        }

        if (!string.IsNullOrEmpty(apiKey))
        {
            _defaultHeaders["X-API-Key"] = apiKey;
        }

        if (!string.IsNullOrEmpty(accessToken))
        {
            _defaultHeaders["Authorization"] = $"Bearer {accessToken}";
        }

        // The defaults go out with each request rather than as DefaultRequestHeaders,
        // which a request cannot take away: a credential given to SendAsync replaces the
        // client's for that request only.
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(endpoint),
            Timeout = TimeSpan.FromSeconds(timeout)
        };
    }

    // An entry that is not a valid product is dropped rather than thrown on: a library
    // passing an unset version must not break its users' requests.
    private static string UserAgentWith(IEnumerable<string?>? products)
    {
        if (products is null)
        {
            return UserAgent;
        }

        var kept = products
            .Where(product => product is not null
                && product.Length <= MaxUserAgentProductLength
                && UserAgentProduct.IsMatch(product))
            .Take(MaxUserAgentProducts);

        return string.Join(" ", kept.Append(UserAgent));
    }

    // A browser (Blazor WebAssembly) has no process environment to read.
    private static bool IsTelemetryDisabledByEnvironment()
    {
        if (OperatingSystem.IsBrowser())
        {
            return false;
        }

        var flag = Environment.GetEnvironmentVariable(TelemetryDisabledVariable)?.Trim();

        return flag == "1" || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsRetryable(int statusCode)
    {
        return statusCode == 429 || statusCode >= 500;
    }

    /// <summary>
    /// A one-line message for an error response: the status, the envelope's
    /// <c>code</c> and <c>details.code</c>, and its <c>message</c>
    /// (<c>HTTP 404 NotFound: Not found</c>).
    /// </summary>
    private static string Summarize(int status, object? body)
    {
        var summary = $"HTTP {status}";

        if (body is not JsonElement json || json.ValueKind != JsonValueKind.Object)
        {
            return summary;
        }

        if (json.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.String)
        {
            summary += $" {code.GetString()}";
        }

        if (json.TryGetProperty("details", out var details)
            && details.ValueKind == JsonValueKind.Object
            && details.TryGetProperty("code", out var detail)
            && detail.ValueKind == JsonValueKind.String)
        {
            summary += $" ({detail.GetString()})";
        }

        if (json.TryGetProperty("message", out var text) && text.ValueKind == JsonValueKind.String)
        {
            summary += $": {text.GetString()}";
        }

        return summary;
    }

    private static void RaiseForStatus(CommandResult result)
    {
        var status = int.Parse(result.StatusCode);

        if (status >= 200 && status < 300) return;

        var message = Summarize(status, result.Body);

        throw status switch
        {
            400 => new ValidationException(message, status, result.Body),
            401 => new UnauthorizedException(message, status, result.Body),
            403 => new ForbiddenException(message, status, result.Body),
            404 => new NotFoundException(message, status, result.Body),
            409 => new ConflictException(message, status, result.Body),
            429 => new RateLimitException(message, status, result.Body),
            >= 500 => new ServerException(message, status, result.Body),
            _ => new AmesioException(message, status, result.Body),
        };
    }

    /// <summary>
    /// The client's headers for one call, on a copy, so the client and concurrent calls never
    /// see another call's credential. A credential given to <see cref="SendAsync"/> replaces
    /// every credential header the client would send, however it was spelled in <c>headers</c>.
    /// </summary>
    private Dictionary<string, string> HeadersFor(string? apiKey, string? accessToken)
    {
        var hasApiKey = !string.IsNullOrEmpty(apiKey);
        var hasAccessToken = !string.IsNullOrEmpty(accessToken);

        if (hasApiKey && hasAccessToken)
        {
            throw new ArgumentException("Pass either apiKey or accessToken to SendAsync, not both.");
        }

        var headers = new Dictionary<string, string>(_defaultHeaders, StringComparer.OrdinalIgnoreCase);

        if (!hasApiKey && !hasAccessToken)
        {
            return headers;
        }

        headers.Remove("X-API-Key");
        headers.Remove("Authorization");

        if (hasApiKey)
        {
            headers["X-API-Key"] = apiKey!;
        }
        else
        {
            headers["Authorization"] = $"Bearer {accessToken}";
        }

        return headers;
    }

    /// <summary>
    /// Send a command to the API with automatic retries.
    /// </summary>
    /// <remarks>
    /// An <paramref name="apiKey"/> or <paramref name="accessToken"/> given here authenticates this
    /// request, and every retry of it, instead of the client's credential: the client's
    /// <c>X-API-Key</c> and <c>Authorization</c> headers, from its credential or its <c>headers</c>,
    /// are left out. Headers set on the command still win. The client itself is unchanged.
    /// </remarks>
    /// <param name="command">The command instance to execute against the API.</param>
    /// <param name="raiseOnError">If true, raises typed exceptions on non-2xx responses.</param>
    /// <param name="apiKey">Workspace API key for this request only, sent in the <c>X-API-Key</c> header.</param>
    /// <param name="accessToken">OAuth access token for this request only, sent as <c>Authorization: Bearer &lt;token&gt;</c>.</param>
    /// <returns>A CommandResult with success flag, status code, headers, and body.</returns>
    /// <exception cref="ArgumentException">Both <paramref name="apiKey"/> and <paramref name="accessToken"/> are given; no request is sent.</exception>
    public async Task<CommandResult> SendAsync(
        Command command,
        bool raiseOnError = true,
        string? apiKey = null,
        string? accessToken = null)
    {
        CommandResult? lastResult = null;
        var callHeaders = HeadersFor(apiKey, accessToken);

        // A retried POST that reached the server the first time would create the
        // record twice. One key per logical call, minted before the loop, lets the
        // server recognise every attempt as the same request; it is passed per call
        // so the caller's command is left as it was built.
        if (command.NeedsIdempotencyKey())
        {
            callHeaders["Idempotency-Key"] = Guid.NewGuid().ToString();
        }

        for (var attempt = 0; attempt <= _maxRetries; attempt++)
        {
            var result = await command.SendAsync(_httpClient, callHeaders);
            lastResult = result;

            if (result.Success) return result;

            var status = int.Parse(result.StatusCode);

            if (!IsRetryable(status) || attempt == _maxRetries) break;

            var delay = _retryBaseDelay * Math.Pow(2, attempt);
            await Task.Delay(TimeSpan.FromSeconds(delay));
        }

        if (raiseOnError && lastResult != null && !lastResult.Success)
        {
            RaiseForStatus(lastResult);
        }

        return lastResult!;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
