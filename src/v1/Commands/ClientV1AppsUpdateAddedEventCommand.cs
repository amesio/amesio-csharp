// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Change an event the app added.
/// See: https://amesio.com/business/docs/api/operation/client.v1.apps.updateAddedEvent
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Change an event the app added.
/// </summary>
public class ClientV1AppsUpdateAddedEventCommand : Command
{
    /// <summary>
    /// Create a new ClientV1AppsUpdateAddedEventCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1AppsUpdateAddedEventCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/apps/added-events/{externalRef}",
            method: "patch",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
