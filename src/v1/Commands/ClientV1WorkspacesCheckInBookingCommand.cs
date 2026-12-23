// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Check a booking in at the front desk.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.checkInBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Check a booking in at the front desk.
/// </summary>
public class ClientV1WorkspacesCheckInBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesCheckInBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesCheckInBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/check-in",
            method: "post",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
