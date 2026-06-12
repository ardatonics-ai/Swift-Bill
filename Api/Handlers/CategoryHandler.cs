using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Swift_Bill.Data;

namespace Swift_Bill.Api.Handlers
{
    public class CategoryHandler
    {
        // ================= GET ALL =================
        public static async Task GetAll(HttpListenerContext context)
        {
            try
            {
                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firmId"]);

                var list = new List<object>();

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
            SELECT
                id,
                description,
                is_active
            FROM categories
            WHERE firm_id=@firm
            ORDER BY description
        ", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    using (var reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new
                            {
                                id = reader["id"],
                                description =
                                    reader["description"],

                                is_active =
                                    Convert.ToInt32(
                                        reader["is_active"]
                                    ) == 1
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
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }
        // ================= ADD =================
        public static async Task Add(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                dynamic data =
                    JsonConvert.DeserializeObject(body);

                int firmId =
                    (int)data.firm_id;

                string desc =
                    (string)data.description;

                if (string.IsNullOrWhiteSpace(desc))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail(
                            "Category required"));
                    return;
                }

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    INSERT INTO categories
                    (
                        firm_id,
                        description,
                        is_active
                    )
                    VALUES
                    (
                        @firm,
                        @desc,
                        1
                    )
                ", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    cmd.Parameters.AddWithValue(
                        "@desc",
                        desc);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Category Added"));
            }
            catch (Exception ex)
            {
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }

        // ================= UPDATE =================
        public static async Task Update(HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                dynamic data =
                    JsonConvert.DeserializeObject(body);

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    UPDATE categories
                    SET
                        firm_id=@firm,
                        description=@desc,
                        is_active=@active
                    WHERE id=@id
                ", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        (int)data.id);

                    cmd.Parameters.AddWithValue(
                        "@firm",
                        (int)data.firm_id);

                    cmd.Parameters.AddWithValue(
                        "@desc",
                        (string)data.description);

                    cmd.Parameters.AddWithValue(
                        "@active",
                        (bool)data.is_active ? 1 : 0);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Category Updated"));
            }
            catch (Exception ex)
            {
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }

        // ================= DELETE =================
        public static async Task Delete(HttpListenerContext context)
        {
            try
            {
                int id = Convert.ToInt32(
                    context.Request.QueryString["id"]);

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    DELETE FROM categories
                    WHERE id=@id
                ", con))
                {
                    cmd.Parameters.AddWithValue(
                        "@id",
                        id);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Category Deleted"));
            }
            catch (Exception ex)
            {
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }
    }
}