// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Read one service.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.readServiceType
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Read one service.
/// </summary>
public class ClientV1WorkspacesReadServiceTypeCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesReadServiceTypeCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WorkspacesReadServiceTypeCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/service-types/{serviceTypeId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
