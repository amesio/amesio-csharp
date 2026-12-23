// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Get a webhook subscription by ID.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.getWebhookSubscription
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Get a webhook subscription by ID.
/// </summary>
public class ClientV1WebhooksReadOneCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksReadOneCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksReadOneCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
