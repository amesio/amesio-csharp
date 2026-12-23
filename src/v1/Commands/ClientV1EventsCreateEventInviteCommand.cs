// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Invite a user to an event.
/// See: https://amesio.com/business/docs/api/operation/client.v1.events.createEventInvite
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Invite a user to an event.
/// </summary>
public class ClientV1EventsCreateEventInviteCommand : Command
{
    /// <summary>
    /// Create a new ClientV1EventsCreateEventInviteCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1EventsCreateEventInviteCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/events/{eventId}/invites",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
