// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List workspace clients.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listWorkspaceClients
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List workspace clients.
/// </summary>
public class ClientV1WorkspacesListClientsCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesListClientsCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesListClientsCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
