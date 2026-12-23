// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Move a booking to a new range.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.rescheduleBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Move a booking to a new range.
/// </summary>
public class ClientV1WorkspacesRescheduleBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesRescheduleBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesRescheduleBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/reschedule",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
