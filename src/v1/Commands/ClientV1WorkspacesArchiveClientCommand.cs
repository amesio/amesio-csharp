// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Archive a client.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.archiveClient
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Archive a client.
/// </summary>
public class ClientV1WorkspacesArchiveClientCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesArchiveClientCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesArchiveClientCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients/{clientId}",
            method: "delete",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
