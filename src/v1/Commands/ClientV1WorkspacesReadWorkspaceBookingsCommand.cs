// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List bookings for a workspace (paginated).
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listWorkspaceBookings
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List bookings for a workspace (paginated).
/// </summary>
public class ClientV1WorkspacesReadWorkspaceBookingsCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadWorkspaceBookingsCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadWorkspaceBookingsCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
