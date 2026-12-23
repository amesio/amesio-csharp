// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Read a workspace client by ID.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.readWorkspaceClient
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Read a workspace client by ID.
/// </summary>
public class ClientV1WorkspacesReadClientCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadClientCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadClientCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients/{clientId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
