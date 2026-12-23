// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Find a client by email, phone or external reference, and fill it or create it.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.upsertWorkspaceClient
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Find a client by email, phone or external reference, and fill it or create it.
/// </summary>
public class ClientV1WorkspacesUpsertClientCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesUpsertClientCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesUpsertClientCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/clients/upsert",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
