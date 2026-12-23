// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List all webhook subscriptions.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.listWebhookSubscriptions
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List all webhook subscriptions.
/// </summary>
public class ClientV1WebhooksReadManyCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksReadManyCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1WebhooksReadManyCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/integrations/webhooks",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
