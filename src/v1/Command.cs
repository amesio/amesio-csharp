// Copyright (c) Amesio <support@amesio.com>

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Amesio.Sdk.V1;

/// <summary>
/// Encapsulates an API request with typed input and HTTP transport logic.
/// </summary>
public abstract partial class Command
{
    private static readonly Regex PathParamRegex = new(@"\{([a-zA-Z0-9]+)\}", RegexOptions.Compiled);

    /// <summary>
    /// URL path template for the request.
    /// </summary>
    public string Path { get; }

    /// <summary>
    /// HTTP method for the request.
    /// </summary>
    public string Method { get; }

    /// <summary>
    /// Request headers.
    /// </summary>
    public Dictionary<string, string> Headers { get; }

    /// <summary>
    /// Path parameters.
    /// </summary>
    public Dictionary<string, string>? Params { get; }

    /// <summary>
    /// Query string parameters.
    /// </summary>
    public Dictionary<string, object>? Query { get; }

    /// <summary>
    /// Request body.
    /// </summary>
    public object? Body { get; }

    /// <summary>
    /// Create a new Command.
    /// </summary>
    protected Command(
        string path,
        string method,
        Dictionary<string, string> headers,
        Dictionary<string, string>? @params = null,
        Dictionary<string, object>? query = null,
        object? body = null)
    {
        Path = path;
        Method = method;
        Headers = headers;
        Params = @params;
        Query = query;
        Body = body;
    }

    /// <summary>
    /// Replace path parameter placeholders with actual values.
    /// </summary>
    private string CompilePath()
    {
        if (Params is null)
            return Path;

        // A value is one path segment: `/`, `?` or `#` in it would otherwise
        // change the route, start the query or cut the URL short.
        return PathParamRegex.Replace(Path, match =>
        {
            var key = match.Groups[1].Value;
            return Params.TryGetValue(key, out var value) ? Uri.EscapeDataString(value) : match.Value;
        });
    }

    /// <summary>
    /// Whether a retry could apply this command twice and the caller has not
    /// already named the logical call with an Idempotency-Key.
    /// </summary>
    internal bool NeedsIdempotencyKey()
    {
        var method = Method.ToUpperInvariant();

        if (method != "POST" && method != "PATCH")
            return false;

        return !Headers.Keys.Any(name => string.Equals(name, "Idempotency-Key", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Execute the command against the API client.
    /// </summary>
    /// <param name="client">The HttpClient to use for sending the request.</param>
    /// <param name="extraHeaders">
    /// Per-call headers the client adds without touching <see cref="Headers"/>. A header the command
    /// sets, in any case, wins over one of the same name here.
    /// </param>
    /// <returns>A CommandResult with success flag, status code, headers, and body.</returns>
    public async Task<CommandResult> SendAsync(HttpClient client, IReadOnlyDictionary<string, string>? extraHeaders = null)
    {
        var url = CompilePath();

        if (Query is not null && Query.Count > 0)
        {
            var queryString = string.Join("&", Query.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"));
            url = $"{url}?{queryString}";
        }

        using var request = new HttpRequestMessage(new HttpMethod(Method), url);

        foreach (var header in Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (extraHeaders is not null)
        {
            foreach (var header in extraHeaders)
            {
                // TryAddWithoutValidation adds a value rather than replacing one, so both would go out.
                var isOverridden = Headers.Keys.Any(name => string.Equals(name, header.Key, StringComparison.OrdinalIgnoreCase));

                if (!isOverridden)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }
        }

        if (Body is not null)
        {
            request.Content = JsonContent.Create(Body);
        }

        var response = await client.SendAsync(request);
        var success = (int)response.StatusCode >= 200 && (int)response.StatusCode < 300;

        var responseHeaders = response.Headers
            .Concat(response.Content.Headers)
            .ToDictionary(h => h.Key, h => string.Join(", ", h.Value));

        object? body = null;
        var content = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrEmpty(content))
        {
            body = JsonSerializer.Deserialize<JsonElement>(content);
        }

        return new CommandResult(
            Success: success,
            StatusCode: ((int)response.StatusCode).ToString(),
            Headers: responseHeaders,
            Body: body
        );
    }
}
