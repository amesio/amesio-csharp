// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Send a test delivery to a webhook subscription.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.testWebhookSubscription
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Send a test delivery to a webhook subscription.
/// </summary>
public class ClientV1WebhooksTestOneCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksTestOneCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksTestOneCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}/test",
            method: "post",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
