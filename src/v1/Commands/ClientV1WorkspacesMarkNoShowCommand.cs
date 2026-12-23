// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Mark a booking as no-show.
/// See: https://amesio.com/business/docs/api/operation/client.v1.workspaces.markNoShow
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Mark a booking as no-show.
/// </summary>
public class ClientV1WorkspacesMarkNoShowCommand : Command
{
    /// <summary>
    /// Create a new ClientV1WorkspacesMarkNoShowCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1WorkspacesMarkNoShowCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/bookings/{bookingId}/no-show",
            method: "post",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
