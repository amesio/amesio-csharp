// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Read a single workspace.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.getWorkspace
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Read a single workspace.
/// </summary>
public class ClientV1WorkspacesReadOneCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadOneCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadOneCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
