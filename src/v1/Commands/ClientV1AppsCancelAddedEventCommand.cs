// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Cancel an event the app added.
/// See: https://amesio.com/business/docs/api/operation/client.v1.apps.cancelAddedEvent
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Cancel an event the app added.
/// </summary>
public class ClientV1AppsCancelAddedEventCommand : Command
{
    /// <summary>
    /// Create a new ClientV1AppsCancelAddedEventCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1AppsCancelAddedEventCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/apps/added-events/{externalRef}",
            method: "delete",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
