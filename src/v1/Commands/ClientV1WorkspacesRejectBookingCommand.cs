// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Reject a workspace booking.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.rejectBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Reject a workspace booking.
/// </summary>
public class ClientV1WorkspacesRejectBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesRejectBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesRejectBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/reject",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
