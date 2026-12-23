// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List a workspace's invoices without the payer (paginated).
/// See: https://amesio.com/business/docs/api/operation/client.v1.finance.listWorkspaceInvoiceSummaries
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List a workspace's invoices without the payer (paginated).
/// </summary>
public class ClientV1FinanceReadInvoiceSummariesCommand : Command
{
    /// <summary>
    /// Create a new ClientV1FinanceReadInvoiceSummariesCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1FinanceReadInvoiceSummariesCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/invoice-summaries",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
