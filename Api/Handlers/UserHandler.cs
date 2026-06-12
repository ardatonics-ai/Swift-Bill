using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Swift_Bill.Api;
using Swift_Bill.Data;

namespace Swift_Bill.Api.Handlers
{
    public static class UserHandler
    {
        public static async Task Login(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(context.Request);

                dynamic data =
                    JsonConvert.DeserializeObject(body);

                string username =
                    data?.username?.ToString() ?? "";

                string password =
                    data?.password?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(username)
                    || string.IsNullOrWhiteSpace(password))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Username/password required"),
                        400
                    );

                    return;
                }

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
            SELECT id, username
            FROM users
            WHERE username=@u
            AND password=@p
            AND is_active=1
        ", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            await HttpHelpers.WriteJsonAsync(
                                context.Response,
                                JsonResponse.Ok(new
                                {
                                    id =
                                        Convert.ToInt32(r["id"]),

                                    username =
                                        r["username"]?.ToString(),

                                   
                                })
                            );
                        }
                        else
                        {
                            await HttpHelpers.WriteJsonAsync(
                                context.Response,
                                JsonResponse.Fail("Invalid credentials"),
                                401
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.ToString()),
                    500
                );
            }
        }
        public static async Task ChangePassword(HttpListenerContext context)
        {
            string body = await HttpHelpers.ReadBodyAsync(context.Request);
            dynamic data = JsonConvert.DeserializeObject(body);

            using (var conn = DbConfig.GetConnection())
            {
                var cmd = new SQLiteCommand(@"
            UPDATE users
            SET password=@new
            WHERE username=@u AND password=@old
        ", conn);

                cmd.Parameters.AddWithValue("@u", (string)data.username);
                cmd.Parameters.AddWithValue("@old", (string)data.old_password);
                cmd.Parameters.AddWithValue("@new", (string)data.new_password);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
                else
                    await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Invalid user"));
            }
        }
        public static async Task GetAll(HttpListenerContext context)
        {
            var list = new List<object>();

            using (var conn = DbConfig.GetConnection())
            using (var cmd = new SQLiteCommand("SELECT id, username FROM users WHERE is_active=1", conn))
            {
                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        id = r["id"],
                        username = r["username"],
                       
                    });
                }
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
        }
        public static async Task Add(HttpListenerContext context)
        {
            string body = await HttpHelpers.ReadBodyAsync(context.Request);
            dynamic data = JsonConvert.DeserializeObject(body);

            using (var conn = DbConfig.GetConnection())
            {
                var cmd = new SQLiteCommand(@"
            INSERT INTO users (username, password,  is_active)
            VALUES (@u, @p, 1)
        ", conn);

                cmd.Parameters.AddWithValue("@u", (string)data.username);
                cmd.Parameters.AddWithValue("@p", (string)data.password);
                //cmd.Parameters.AddWithValue("@r", (string)data.role);

                cmd.ExecuteNonQuery();
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
        }
        public static async Task Delete(HttpListenerContext context)
        {
            int id = int.Parse(context.Request.QueryString["id"]);

            using (var conn = DbConfig.GetConnection())
            {
                var cmd = new SQLiteCommand(@"
            UPDATE users SET is_active=0 WHERE id=@id
        ", conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
        }
        public static async Task Update(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request
                    );

                dynamic data =
                    JsonConvert.DeserializeObject(
                        body
                    );

                int id =
                    (int)data.id;

                string username =
                    (string)data.username;

                if (
                    string.IsNullOrWhiteSpace(
                        username
                    )
                )
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail(
                            "Username required"
                        ),
                        400
                    );

                    return;
                }

                using (
                    var conn =
                        DbConfig.GetConnection()
                )
                using (
                    var cmd =
                        new SQLiteCommand(
                            @"
                    UPDATE users
                    SET
                        username=@u
                    WHERE id=@id
                    ",
                            conn
                        )
                )
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        id
                    );

                    cmd.Parameters.AddWithValue(
                        "@u",
                        username
                    );

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok()
                );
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
        public static async Task GetUserFirms(HttpListenerContext context)
        {
            try
            {
                int userId =
                    int.Parse(
                        context.Request.QueryString["userId"]
                    );

                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

                SELECT
    f.id,
    f.firm_name,
    uf.is_default
FROM user_firms uf
INNER JOIN firms f
    ON f.id=uf.firm_id
WHERE uf.user_id=@user
AND f.is_active=1
ORDER BY
    uf.is_default DESC,
    f.firm_name

            ", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@user",
                        userId);

                    using (var r =
                        cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(
                                new
                                {
                                    id =
                                        Convert.ToInt32(
                                            r["id"]
                                        ),

                                    firm_name =
                                        r["firm_name"]
                                            ?.ToString(),

                                    is_default =
                                        Convert.ToInt32(
                                            r["is_default"]
                                        )
                                });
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
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }
        public static async Task GetSession(HttpListenerContext context)
        {
            try
            {
                int userId =
                    int.Parse(
                        context.Request.QueryString["userId"]);

                int firmId =
                    int.Parse(
                        context.Request.QueryString["firmId"]);

                object user = null;

                using (var conn =
                    DbConfig.GetConnection())
                {
                    // ================= USER =================

                    using (var cmd =
                        new SQLiteCommand(@"

                    SELECT
                        id,
                        username

                    FROM users

                    WHERE id=@id
                    AND is_active=1

                ", conn))
                    {
                        cmd.Parameters
                            .AddWithValue(
                                "@id",
                                userId);

                        using (var r =
                            cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                user = new
                                {
                                    id =
                                        Convert.ToInt32(
                                            r["id"]),

                                    username =
                                        r["username"]
                                            ?.ToString()
                                };
                            }
                        }
                    }

                    if (user == null)
                    {
                        await HttpHelpers.WriteJsonAsync(
                            context.Response,
                            JsonResponse.Fail(
                                "User not found"),
                            404);

                        return;
                    }

                    // ================= FIRM =================

                    string firmName = "";

                    using (var cmd =
                        new SQLiteCommand(@"

                    SELECT
                        firm_name

                    FROM firms

                    WHERE id=@id

                ", conn))
                    {
                        cmd.Parameters
                            .AddWithValue(
                                "@id",
                                firmId);

                        var value =
                            cmd.ExecuteScalar();

                        if (value != null)
                        {
                            firmName =
                                value.ToString();
                        }
                    }

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok(
                            new
                            {
                                user_id =
                                    userId,

                                firm_id =
                                    firmId,

                                firm_name =
                                    firmName,

                                user
                            }));
                }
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