# Amesio

[![NuGet](https://img.shields.io/nuget/v/Amesio.Sdk)](https://www.nuget.org/packages/Amesio.Sdk)

Official Amesio C# SDK.

📖 **[Documentation](https://amesio.com/business/docs/sdks/csharp)** · 📦 **[NuGet](https://www.nuget.org/packages/Amesio.Sdk)** · 🐙 **[Source](https://github.com/amesio/amesio-csharp)**

## Install

On **NuGet**: [`Amesio.Sdk`](https://www.nuget.org/packages/Amesio.Sdk)

```bash
dotnet add package Amesio.Sdk
```

## Supported runtimes

.NET 10 or later: the package targets `net10.0`.

## Quick start

```csharp
using Amesio.Sdk.V1;
using Amesio.Sdk.V1.Commands;

using var client = new Client(apiKey: Environment.GetEnvironmentVariable("AMESIO_API_KEY"));

var result = await client.SendAsync(new ClientV1UsersWhoamiCommand(headers: new(), @params: new()));

Console.WriteLine(result.Body);
```

The client talks to `https://api.amesio.com` unless you pass `endpoint`.

## Authentication

| Option | Sent as | For |
|---|---|---|
| `apiKey` | `X-API-Key: <key>` | Server-side code acting for your own workspace. Never ship a key to a browser or an app. |
| `accessToken` | `Authorization: Bearer <token>` | An app's OAuth access token, for workspaces and people who installed it. |

Pass one or the other: both throw an `ArgumentException`. An API key cannot book, move or cancel a booking, charge, or add a client: those take an app's access token.

To send one request with another credential, pass `apiKey` or `accessToken` to `SendAsync`:

```csharp
var result = await client.SendAsync(
    new ClientV1UsersWhoamiCommand(headers: new(), @params: new()),
    accessToken: "<user-access-token>");
```

A credential given to `SendAsync` replaces the client's for that request only.

## Errors

`SendAsync` throws a typed exception on a non-2xx answer (pass `raiseOnError: false` to get the result instead):
`ValidationException` (400), `UnauthorizedException` (401), `ForbiddenException` (403), `NotFoundException` (404),
`ConflictException` (409), `RateLimitException` (429) and `ServerException` (5xx), all extending `AmesioException`,
with `StatusCode` and `Body`.

```csharp
try
{
    await client.SendAsync(new ClientV1WorkspacesReadWorkspaceBookingCommand(
        headers: new(),
        @params: new() { ["workspaceId"] = "<workspace-id>", ["bookingId"] = "<booking-id>" }));
}
catch (NotFoundException e)
{
    Console.WriteLine(e.Message);
}
```

## Pagination

A list answers `{ "items": [...], "nextCursor": "..." }`. Send the same command again with `cursor` set to
`nextCursor` until it is absent:

```csharp
using System.Text.Json;

string? cursor = null;

do
{
    var query = new Dictionary<string, object> { ["limit"] = 100 };

    if (cursor is not null)
    {
        query["cursor"] = cursor;
    }

    var result = await client.SendAsync(new ClientV1WorkspacesReadWorkspaceBookingsCommand(
        headers: new(),
        @params: new() { ["workspaceId"] = "<workspace-id>" },
        query: query));

    var page = (JsonElement)result.Body!;

    Console.WriteLine(page.GetProperty("items"));

    cursor = page.TryGetProperty("nextCursor", out var next) ? next.GetString() : null;
} while (cursor is not null);
```

For full usage and API reference, see the [documentation](https://amesio.com/business/docs/sdks/csharp).

## Telemetry

Every request this SDK sends carries an `X-User-Agent` header naming the SDK and its version, for example
`amesio-csharp/1.0.0`. Nothing else about the
machine it runs on is collected: never host names, internal IP addresses, directory paths, environment variables,
installed package lists, the language or runtime version, the operating system or the user.

Amesio uses this header only for maintaining API compatibility, debugging, and planning SDK deprecations. It keeps
only aggregate counts per software name and version, never stored with your account, API key or IP address. See the
[Privacy Policy](https://amesio.com/legal/privacy).

To turn it off, pass `telemetryDisabled: true` when you create the client, or set the environment variable
`AMESIO_TELEMETRY_DISABLED=1`. In a browser (Blazor WebAssembly) there is no
environment to read, so only the option works there.

```csharp
using var client = new Client(
    apiKey: Environment.GetEnvironmentVariable("AMESIO_API_KEY"),
    telemetryDisabled: true);
```

## License

[Apache 2.0](https://github.com/amesio/amesio-csharp/blob/main/LICENSE)
