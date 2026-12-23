// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Read the history of a booking.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.readBookingTimeline
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Read the history of a booking.
/// </summary>
public class ClientV1WorkspacesReadBookingTimelineCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadBookingTimelineCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadBookingTimelineCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/timeline",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
