// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Book a service for a client.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.createWorkspaceBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Book a service for a client.
/// </summary>
public class ClientV1WorkspacesCreateBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesCreateBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesCreateBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
