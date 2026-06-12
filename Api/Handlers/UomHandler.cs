using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Api;
using Swift_Bill.Data;

namespace Swift_Bill.Api.Handlers
{
    public static class UomHandler
    {
        public class UomModel
        {
            public int id { get; set; }
            public string description { get; set; }
        }

        // ================= GET =================
        public static async Task GetAll(HttpListenerContext context)
        {
            try
            {
                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand("SELECT id, description FROM uoms", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(reader["id"]),
                            description = reader["description"].ToString()
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(list)
                );
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail("DB error"),
                    500
                );
            }
        }

        // ================= ADD =================
        public static async Task Add(HttpListenerContext context)
        {
            try
            {
                string body = await HttpHelpers.ReadBodyAsync(context.Request);
                var model = JsonConvert.DeserializeObject<UomModel>(body);

                if (model == null || string.IsNullOrWhiteSpace(model.description))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid data"), 400);
                    return;
                }

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "INSERT INTO uoms (description) VALUES (@d)", conn))
                {
                    cmd.Parameters.AddWithValue("@d", model.description);
                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "UOM added")
                );
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail("Insert failed"),
                    500
                );
            }
        }

        // ================= DELETE =================
        public static async Task Delete(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "DELETE FROM uoms WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Deleted")
                );
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail("Delete failed"),
                    500
                );
            }
        }
        //UPDATE
        public static async Task Update(HttpListenerContext context)
        {
            try
            {
                var idStr = context.Request.QueryString["id"];

                if (!int.TryParse(idStr, out int id))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid ID"),
                        400
                    );
                    return;
                }

                string body = await HttpHelpers.ReadBodyAsync(context.Request);

                if (string.IsNullOrWhiteSpace(body))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Empty body"),
                        400
                    );
                    return;
                }

                dynamic d = Newtonsoft.Json.JsonConvert.DeserializeObject(body);

                if (d == null || d.description == null)
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid data"),
                        400
                    );
                    return;
                }

                string desc = d.description.ToString().Trim();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "UPDATE uoms SET description=@d WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@d", desc);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        await HttpHelpers.WriteJsonAsync(
                            context.Response,
                            JsonResponse.Fail("No record updated"),
                            404
                        );
                        return;
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Updated")
                );
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500
                );
            }
        }
    }
}