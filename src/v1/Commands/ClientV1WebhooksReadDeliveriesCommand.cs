// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List the delivery history of a webhook subscription (paginated).
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.listWebhookDeliveries
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List the delivery history of a webhook subscription (paginated).
/// </summary>
public class ClientV1WebhooksReadDeliveriesCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksReadDeliveriesCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksReadDeliveriesCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}/deliveries",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
