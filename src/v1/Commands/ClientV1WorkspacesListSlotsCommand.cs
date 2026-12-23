// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List the times a service can be booked.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listWorkspaceSlots
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List the times a service can be booked.
/// </summary>
public class ClientV1WorkspacesListSlotsCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesListSlotsCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesListSlotsCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/slots",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
