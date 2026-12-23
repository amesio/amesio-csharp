// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// Withdraw time off the app wrote.
/// See: https://amesio.com/business/docs/api/operation/client.v1.staff.removeStaffTimeOff
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// Withdraw time off the app wrote.
/// </summary>
public class ClientV1StaffRemoveTimeOffCommand : Command
{
    /// <summary>
    /// Create a new ClientV1StaffRemoveTimeOffCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1StaffRemoveTimeOffCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/staff/{memberId}/time-off/{externalRef}",
            method: "delete",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
