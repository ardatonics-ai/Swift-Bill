using Newtonsoft.Json;
using Swift_Bill.Data;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Swift_Bill.Api.Handlers
{
    class SecurityHandler
    {
        public static async Task GetRoles(HttpListenerContext context)
        {
            try
            {
                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"
                SELECT
                    id,
                    description,
                    is_system
                FROM roles
                ORDER BY description
            ", conn))
                using (var r =
                    cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new
                        {
                            id =
                                Convert.ToInt32(
                                    r["id"]),

                            description =
                                r["description"]
                                    .ToString(),

                            is_system =
                                Convert.ToInt32(
                                    r["is_system"])
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task AddRole(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic data =
                    JsonConvert
                        .DeserializeObject(body);

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

INSERT INTO roles
(
    description,
    is_system
)
VALUES
(
    @description,
    0
)

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@description",
                        (string)data.description);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task UpdateRole(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic data =
                    JsonConvert
                        .DeserializeObject(body);

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

UPDATE roles
SET description=@description
WHERE id=@id
AND is_system=0

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        (int)data.id);

                    cmd.Parameters.AddWithValue(
                        "@description",
                        (string)data.description);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task DeleteRole(HttpListenerContext context)
        {
            try
            {
                int id =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["id"]);

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

DELETE FROM roles
WHERE id=@id
AND is_system=0

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        id);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task GetPermissions(HttpListenerContext context)
                        {
                            try
                            {
                                var list =
                                    new List<object>();

                                using (var conn =
                                    DbConfig.GetConnection())
                                using (var cmd =
                                    new SQLiteCommand(@"

                SELECT
                    id,
                    permission_key,
                    description
                FROM permissions
                ORDER BY permission_key

                ", conn))
                                using (var r =
                                    cmd.ExecuteReader())
                                {
                                    while (r.Read())
                                    {
                                        list.Add(new
                                        {
                                            id =
                                                Convert.ToInt32(
                                                    r["id"]),

                                            permission_key =
                                                r["permission_key"]
                                                    .ToString(),

                                            description =
                                                r["description"]
                                                    .ToString()
                                        });
                                    }
                                }

                                await HttpHelpers.WriteJsonAsync(
                                    context.Response,
                                    JsonResponse.Ok(list));
                            }
                            catch (Exception ex)
                            {
                                Logger.LogException(ex);

                                await HttpHelpers.WriteJsonAsync(
                                    context.Response,
                                    JsonResponse.Fail(
                                        ex.Message),
                                    500);
                            }
        }

        public static async Task GetRolePermissions(HttpListenerContext context)
        {
            try
            {
                int roleId =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["roleId"]);

                var list =
                    new List<string>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT
    p.permission_key
FROM role_permissions rp

INNER JOIN permissions p
ON p.id = rp.permission_id

WHERE rp.role_id=@roleId

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@roleId",
                        roleId);

                    using (var r =
                        cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(
                                r["permission_key"]
                                    .ToString());
                        }
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task SaveRolePermissions(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic data =
                    JsonConvert
                        .DeserializeObject(body);

                int roleId =
                    (int)data.role_id;

                using (var conn =
                    DbConfig.GetConnection())
                using (var tx =
                    conn.BeginTransaction())
                {
                    var deleteCmd =
                        new SQLiteCommand(@"

DELETE FROM role_permissions
WHERE role_id=@roleId

", conn, tx);

                    deleteCmd.Parameters
                        .AddWithValue(
                            "@roleId",
                            roleId);

                    deleteCmd.ExecuteNonQuery();

                    foreach (var p
                        in data.permissions)
                    {
                        var insertCmd =
                            new SQLiteCommand(@"

INSERT INTO role_permissions
(
    role_id,
    permission_id
)
SELECT
    @roleId,
    id
FROM permissions
WHERE permission_key=@key

", conn, tx);

                        insertCmd.Parameters
                            .AddWithValue(
                                "@roleId",
                                roleId);

                        insertCmd.Parameters
                            .AddWithValue(
                                "@key",
                                (string)p);

                        insertCmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task GetUsers(HttpListenerContext context)
        {
            try
            {
                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

                    SELECT
                        id,
                        username
                    FROM users
                    WHERE is_active=1
                    ORDER BY username

                    ", conn))
                using (var r =
                    cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new
                        {
                            id =
                                Convert.ToInt32(
                                    r["id"]),

                            username =
                                r["username"]
                                    .ToString()
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task GetUserRoles(HttpListenerContext context)
        {
            try
            {
                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

                    SELECT

                        ur.user_id,
                        ur.firm_id,
                        ur.role_id,

                        u.username,

                        f.firm_name,

                        r.description
                            AS role_name

                    FROM user_roles ur

                    INNER JOIN users u
                    ON u.id = ur.user_id

                    INNER JOIN firms f
                    ON f.id = ur.firm_id

                    INNER JOIN roles r
                    ON r.id = ur.role_id

                    ORDER BY
                        u.username,
                        f.firm_name

                    ", conn))
                using (var r =
                    cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new
                        {
                            user_id =
                                Convert.ToInt32(
                                    r["user_id"]),

                            firm_id =
                                Convert.ToInt32(
                                    r["firm_id"]),

                            role_id =
                                Convert.ToInt32(
                                    r["role_id"]),

                            username =
                                r["username"]
                                    .ToString(),

                            firm_name =
                                r["firm_name"]
                                    .ToString(),

                            role_name =
                                r["role_name"]
                                    .ToString()
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task SaveUserRole(
    HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic data =
                    JsonConvert
                        .DeserializeObject(body);

                int userId =
                    (int)data.user_id;

                int firmId =
                    (int)data.firm_id;

                int roleId =
                    (int)data.role_id;

                using (var conn =
                    DbConfig.GetConnection())
                {
                    // ================= VALIDATE USER-FIRM =================

                    using (var validateCmd =
                        new SQLiteCommand(@"

                    SELECT COUNT(*)

                    FROM user_firms

                    WHERE user_id=@userId
                    AND firm_id=@firmId

                ", conn))
                    {
                        validateCmd.Parameters
                            .AddWithValue(
                                "@userId",
                                userId);

                        validateCmd.Parameters
                            .AddWithValue(
                                "@firmId",
                                firmId);

                        long exists =
                            (long)validateCmd
                                .ExecuteScalar();

                        if (exists == 0)
                        {
                            await HttpHelpers
                                .WriteJsonAsync(
                                    context.Response,
                                    JsonResponse.Fail(
                                        "User is not assigned to selected firm"
                                    ),
                                    400);

                            return;
                        }
                    }

                    // ================= SAVE ROLE =================

                    using (var cmd =
                        new SQLiteCommand(@"

                    INSERT INTO user_roles
                    (
                        user_id,
                        firm_id,
                        role_id
                    )
                    VALUES
                    (
                        @userId,
                        @firmId,
                        @roleId
                    )

                    ON CONFLICT(user_id, firm_id)

                    DO UPDATE SET

                        role_id =
                            excluded.role_id

                ", conn))
                    {
                        cmd.Parameters
                            .AddWithValue(
                                "@userId",
                                userId);

                        cmd.Parameters
                            .AddWithValue(
                                "@firmId",
                                firmId);

                        cmd.Parameters
                            .AddWithValue(
                                "@roleId",
                                roleId);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        public static async Task DeleteUserRole(HttpListenerContext context)
        {
            try
            {
                int userId =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["userId"]);

                int firmId =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["firmId"]);

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

                    DELETE FROM user_roles

                    WHERE user_id=@userId
                    AND firm_id=@firmId

                    ", conn))
                {
                    cmd.Parameters
                        .AddWithValue(
                            "@userId",
                            userId);

                    cmd.Parameters
                        .AddWithValue(
                            "@firmId",
                            firmId);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }
    
    
    }
}
