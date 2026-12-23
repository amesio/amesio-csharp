// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Read one booking of a workspace by ID.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.readWorkspaceBooking
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Read one booking of a workspace by ID.
/// </summary>
public class ClientV1WorkspacesReadWorkspaceBookingCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadWorkspaceBookingCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadWorkspaceBookingCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
