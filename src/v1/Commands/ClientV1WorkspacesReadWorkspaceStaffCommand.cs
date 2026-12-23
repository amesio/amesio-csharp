// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List the members of a workspace.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listWorkspaceStaff
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List the members of a workspace.
/// </summary>
public class ClientV1WorkspacesReadWorkspaceStaffCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadWorkspaceStaffCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadWorkspaceStaffCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/staff",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
