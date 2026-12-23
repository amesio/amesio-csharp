// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List a client's bookings.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listWorkspaceClientBookings
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List a client's bookings.
/// </summary>
public class ClientV1WorkspacesReadClientBookingsCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadClientBookingsCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadClientBookingsCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients/{clientId}/bookings",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
