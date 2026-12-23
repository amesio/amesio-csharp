// Copyright (c) Amesio <support@amesio.com>

/// <summary>
/// List the time off the calling app wrote.
/// See: https://amesio.com/business/docs/api/operation/client.v1.staff.listStaffTimeOff
/// </summary>

namespace Amesio.Sdk.V1.Commands;

/// <summary>
/// List the time off the calling app wrote.
/// </summary>
public class ClientV1StaffReadTimeOffCommand : Command
{
    /// <summary>
    /// Create a new ClientV1StaffReadTimeOffCommand.
    /// </summary>
    /// <param name="headers">Request headers including authorization.</param>
    /// <param name="params">Path parameters.</param>
    /// <param name="query">Query string parameters.</param>
    public ClientV1StaffReadTimeOffCommand(
        Dictionary<string, string> headers,
        Dictionary<string, string> @params,
        Dictionary<string, object>? query = null)
        : base(
            path: "/v1/workspaces/{workspaceId}/staff/time-off",
            method: "get",
            headers: headers,
            @params: @params,
            query: query)
    {
    }
}
