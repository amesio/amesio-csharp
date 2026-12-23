// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Send a past delivery to the subscription again.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.replayWebhookDelivery
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Send a past delivery to the subscription again.
/// </summary>
public class ClientV1WebhooksReplayDeliveryCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksReplayDeliveryCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksReplayDeliveryCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}/deliveries/{deliveryId}/replay",
            method: "post",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
