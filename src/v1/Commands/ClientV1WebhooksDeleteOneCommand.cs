// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Delete a webhook subscription.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.deleteWebhookSubscription
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Delete a webhook subscription.
/// </summary>
public class ClientV1WebhooksDeleteOneCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksDeleteOneCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksDeleteOneCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}",
            method: "delete",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
