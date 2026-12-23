// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Cancel a booking of the workspace.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.cancelWorkspaceBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Cancel a booking of the workspace.
/// </summary>
public class ClientV1WorkspacesCancelBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesCancelBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesCancelBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/cancel",
            method: "post",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
