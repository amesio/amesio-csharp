// Copyright (c) Amesio <support@amesio.com>

namespace Amesio.Sdk.V1;

/// <summary>
/// Result of an API command execution.
/// </summary>
/// <param name="Success">Whether the request was successful (2xx status).</param>
/// <param name="StatusCode">HTTP status code as a string.</param>
/// <param name="Headers">Response headers.</param>
/// <param name="Body">Deserialized response body.</param>
public record CommandResult(
    bool Success,
    string StatusCode,
    Dictionary<string, string> Headers,
    object? Body
);
