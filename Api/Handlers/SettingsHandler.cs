using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Data;
using System;

namespace Swift_Bill.Api.Handlers
{
    public static class SettingsHandler
    {
        public static async Task GetAll(HttpListenerContext context)
        {
            var list =
                new List<object>();

            using (var conn =
                DbConfig.GetConnection())
            using (var cmd =
                new SQLiteCommand(
                    @"SELECT
                        setting_key,
                        setting_value,
                        setting_group
                    FROM settings
                    WHERE scope='global'
                    ORDER BY
                        setting_group,
                        display_order,
                        setting_key",
                    conn))
            {
                var r =
                    cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        setting_key =
        r["setting_key"].ToString(),

                        setting_value =
        r["setting_value"].ToString(),

                        setting_group =
        r["setting_group"]?.ToString()
                    });
                }
            }

            await HttpHelpers.WriteJsonAsync(
                context.Response,
                JsonResponse.Ok(list));
        }

        public static async Task Save(HttpListenerContext context)
        {
            string body =
                await HttpHelpers
                    .ReadBodyAsync(
                        context.Request);

            dynamic items =
                JsonConvert
                    .DeserializeObject(body);

            using (var conn =
                DbConfig.GetConnection())
            using (var tran =
                conn.BeginTransaction())
            {
                foreach (var item in items)
                {
                    var cmd =
                        new SQLiteCommand(@"

                    INSERT INTO settings
                    (
                        scope,
                        scope_id,
                        setting_key,
                        setting_value
                    )
                    VALUES
                    (
                        'global',
                        NULL,
                        @key,
                        @value
                    )
                    ON CONFLICT
                    (
                        scope,
                        scope_id,
                        setting_key
                    )
                    DO UPDATE SET
                        setting_value = excluded.setting_value
                    ", conn, tran);

                    cmd.Parameters.AddWithValue(
                        "@key",
                        (string)item.setting_key);

                    cmd.Parameters.AddWithValue(
                        "@value",
                        (string)item.setting_value);

                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }

            await HttpHelpers.WriteJsonAsync(
                context.Response,
                JsonResponse.Ok());
        }

        public static async Task GetFirmSettings(HttpListenerContext context)
        {
            try
            {
                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firmId"]);

                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"
                SELECT
    setting_key,
    setting_value,
    setting_group
FROM settings
WHERE scope='firm'
AND scope_id=@id
ORDER BY
    setting_group,
    display_order,
    setting_key
            ", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        firmId);

                    using (var r =
                        cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new
                            {
                                setting_key =
        r["setting_key"].ToString(),

                                setting_value =
        r["setting_value"].ToString(),

                                setting_group =
        r["setting_group"]?.ToString()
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

        public static async Task SaveFirmSettings(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firmId"]);

                dynamic items =
                    JsonConvert.DeserializeObject(body);

                using (var conn =
                    DbConfig.GetConnection())
                using (var tran =
                    conn.BeginTransaction())
                {
                    foreach (var item in items)
                    {
                        using (var cmd =
                            new SQLiteCommand(@"

                    INSERT INTO settings
                    (
                        scope,
                        scope_id,
                        setting_key,
                        setting_value
                    )
                    VALUES
                    (
                        'firm',
                        @scopeId,
                        @key,
                        @value
                    )

                    ON CONFLICT
                    (
                        scope,
                        scope_id,
                        setting_key
                    )
                    DO UPDATE SET
                        setting_value =
                        excluded.setting_value

                    ", conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@scopeId",
                                firmId);

                            cmd.Parameters.AddWithValue(
                                "@key",
                                (string)item.setting_key);

                            cmd.Parameters.AddWithValue(
                                "@value",
                                (string)item.setting_value);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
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
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }
        public static async Task GetGrouped(
    HttpListenerContext context)
        {
            try
            {
                string scope =
                    context.Request.QueryString["scope"]
                    ?? "global";

                int scopeId = 0;

                int.TryParse(
                    context.Request.QueryString["scopeId"],
                    out scopeId);

                var result =
                    new Dictionary<string, List<object>>();

                using (var conn =
                    DbConfig.GetConnection())
                {
                    string sql;

                    if (scope == "firm")
                    {
                        sql = @"
                SELECT
                    setting_group,
                    setting_key,
                    setting_value
                FROM settings
                WHERE scope='firm'
                AND scope_id=@scopeId
                ORDER BY
                    setting_group,
                    display_order,
                    setting_key";
                    }
                    else
                    {
                        sql = @"
                SELECT
                    setting_group,
                    setting_key,
                    setting_value
                FROM settings
                WHERE scope='global'
                ORDER BY
                    setting_group,
                    display_order,
                    setting_key";
                    }

                    using (var cmd =
                        new SQLiteCommand(sql, conn))
                    {
                        if (scope == "firm")
                        {
                            cmd.Parameters.AddWithValue(
                                "@scopeId",
                                scopeId);
                        }

                        using (var r =
                            cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string group =
                                    r["setting_group"]
                                        ?.ToString()
                                    ?? "General";

                                if (!result.ContainsKey(group))
                                {
                                    result[group] =
                                        new List<object>();
                                }

                                result[group].Add(
                                    new
                                    {
                                        setting_key =
                                            r["setting_key"]
                                                .ToString(),

                                        setting_value =
                                            r["setting_value"]
                                                .ToString()
                                    });
                            }
                        }
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(result));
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
    }

}