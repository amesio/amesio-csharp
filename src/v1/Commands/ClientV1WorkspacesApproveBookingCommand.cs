// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Approve a workspace booking.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.approveBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Approve a workspace booking.
/// </summary>
public class ClientV1WorkspacesApproveBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesApproveBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesApproveBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/approve",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
