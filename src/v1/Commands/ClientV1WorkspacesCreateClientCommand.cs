// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Create a workspace client.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.createWorkspaceClient
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Create a workspace client.
/// </summary>
public class ClientV1WorkspacesCreateClientCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesCreateClientCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesCreateClientCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
