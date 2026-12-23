// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Change a client.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.updateClient
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Change a client.
/// </summary>
public class ClientV1WorkspacesUpdateClientCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesUpdateClientCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesUpdateClientCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients/{clientId}",
            method: "patch",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
