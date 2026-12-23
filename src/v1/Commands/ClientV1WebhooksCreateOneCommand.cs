// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Create a webhook subscription.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.createWebhookSubscription
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Create a webhook subscription.
/// </summary>
public class ClientV1WebhooksCreateOneCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksCreateOneCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WebhooksCreateOneCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/integrations/webhooks",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
