using Swift_Bill.Data;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;


namespace Swift_Bill.Api.Handlers
{
    public static class PermissionHandler
    {
        public static async Task GetCurrentUserPermissions(
            HttpListenerContext context)
        {
            try
            {
                int userId =
                    Convert.ToInt32(
                        context.Request.QueryString["userId"]);

                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firmId"]);

                var permissions =
                    new Dictionary<string, bool>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT
    p.permission_key

FROM user_roles ur

INNER JOIN role_permissions rp
    ON rp.role_id = ur.role_id

INNER JOIN permissions p
    ON p.id = rp.permission_id

WHERE ur.user_id = @user
AND ur.firm_id = @firm

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@user",
                        userId);

                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    using (var r =
                        cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            permissions[
                                r["permission_key"]
                                    .ToString()
                            ] = true;
                        }
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        permissions
                    ));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message
                    ),
                    500
                );
            }
        }
    }
}