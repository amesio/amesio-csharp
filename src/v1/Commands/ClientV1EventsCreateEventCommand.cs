// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Create a new calendar event.
/// See: https://amesio.com/business/docs/api/operation/client.v1.events.createEvent
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Create a new calendar event.
/// </summary>
public class ClientV1EventsCreateEventCommand : Command
{
    /// <summary>
    /// Create a new ClientV1EventsCreateEventCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1EventsCreateEventCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/events",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
