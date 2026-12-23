// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Get one workspace invoice without the payer.
/// See: https://amesio.com/business/docs/api/operation/client.v1.finance.getWorkspaceInvoiceSummary
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Get one workspace invoice without the payer.
/// </summary>
public class ClientV1FinanceReadInvoiceSummaryCommand : Command
{
    /// <summary>
    /// Create a new ClientV1FinanceReadInvoiceSummaryCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1FinanceReadInvoiceSummaryCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/invoice-summaries/{invoiceId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
