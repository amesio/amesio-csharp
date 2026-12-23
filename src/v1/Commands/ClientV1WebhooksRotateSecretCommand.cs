// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Rotate the signing secret of a webhook subscription.
/// See: https://amesio.com/business/docs/api/operation/client.v1.webhooks.rotateWebhookSecret
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Rotate the signing secret of a webhook subscription.
/// </summary>
public class ClientV1WebhooksRotateSecretCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WebhooksRotateSecretCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WebhooksRotateSecretCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/integrations/webhooks/{webhookId}/rotate-secret",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
