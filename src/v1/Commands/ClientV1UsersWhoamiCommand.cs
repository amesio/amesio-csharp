// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Get the authenticated user identity.
/// See: https://amesio.com/business/docs/api/operation/client.v1.users.whoAmI
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Get the authenticated user identity.
/// </summary>
public class ClientV1UsersWhoamiCommand : Command
{
    /// <summary>
    /// Create a new ClientV1UsersWhoamiCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1UsersWhoamiCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/auth/whoami",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
