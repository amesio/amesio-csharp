// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List workspace service types.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.listServiceTypes
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List workspace service types.
/// </summary>
public class ClientV1WorkspacesListServiceTypesCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesListServiceTypesCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesListServiceTypesCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/service-types",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
