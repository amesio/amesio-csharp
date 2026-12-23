// Copyright (c) Amesio <support@amesio.com>

namespace Amesio.Sdk.V1;

/// <summary>
/// Base exception for all Amesio API errors.
/// </summary>
public class AmesioException : Exception
{
    /// <summary>HTTP status code.</summary>
    public int StatusCode { get; }

    /// <summary>Raw response body.</summary>
    public object? Body { get; }

    /// <summary>
    /// Create a new AmesioException.
    /// </summary>
    /// <param name="message">Human-readable error message.</param>
    /// <param name="statusCode">HTTP status code.</param>
    /// <param name="body">Raw response body.</param>
    public AmesioException(string message = "", int statusCode = 0, object? body = null)
        : base(message)
    {
        StatusCode = statusCode;
        Body = body;
    }
}

/// <summary>Raised when the request input is invalid (400).</summary>
public class ValidationException : AmesioException
{
    public ValidationException(string message = "", int statusCode = 400, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when authentication fails (401).</summary>
public class UnauthorizedException : AmesioException
{
    public UnauthorizedException(string message = "", int statusCode = 401, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when the user lacks permission (403).</summary>
public class ForbiddenException : AmesioException
{
    public ForbiddenException(string message = "", int statusCode = 403, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when the resource is not found (404).</summary>
public class NotFoundException : AmesioException
{
    public NotFoundException(string message = "", int statusCode = 404, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when a resource conflict occurs (409).</summary>
public class ConflictException : AmesioException
{
    public ConflictException(string message = "", int statusCode = 409, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when the rate limit is exceeded (429).</summary>
public class RateLimitException : AmesioException
{
    public RateLimitException(string message = "", int statusCode = 429, object? body = null)
        : base(message, statusCode, body) { }
}

/// <summary>Raised when the server encounters an error (5xx).</summary>
public class ServerException : AmesioException
{
    public ServerException(string message = "", int statusCode = 500, object? body = null)
        : base(message, statusCode, body) { }
}
