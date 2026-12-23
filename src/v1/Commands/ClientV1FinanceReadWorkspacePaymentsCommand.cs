// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List a workspace's payments (paginated).
/// See: https://amesio.com/business/docs/api/operation/client.v1.finance.listWorkspacePayments
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List a workspace's payments (paginated).
/// </summary>
public class ClientV1FinanceReadWorkspacePaymentsCommand : Command
{
    /// <summary>
    /// Create a new ClientV1FinanceReadWorkspacePaymentsCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1FinanceReadWorkspacePaymentsCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/payments",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
