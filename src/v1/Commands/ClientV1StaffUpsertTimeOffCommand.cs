// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Write a staff member's time off under the app's own reference.
/// See: https://amesio.com/business/docs/api/operation/client.v1.staff.upsertStaffTimeOff
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Write a staff member's time off under the app's own reference.
/// </summary>
public class ClientV1StaffUpsertTimeOffCommand : Command
{
    /// <summary>
    /// Create a new ClientV1StaffUpsertTimeOffCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    /// <param name="body">Request body.</param>
    public ClientV1StaffUpsertTimeOffCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null,
        object? body = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/staff/{memberId}/time-off/{externalRef}",
            method: "put",
            headers: headers,
            @params: @params,
            query: query,
            body: body)
    {
    }
}
