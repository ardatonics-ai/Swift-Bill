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
    public static class TaxHandler
    {
        public class TaxModel
        {
            public int id { get; set; }
            public string description { get; set; }
            public double gst_percent { get; set; }
        }

        // ================= GET =================
        public static async Task GetAll(HttpListenerContext context)
        {
            try
            {
                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "SELECT id, description, gst_percent FROM gst_slabs", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(reader["id"]),
                            description = reader["description"].ToString(),
                            percentage = Convert.ToDouble(reader["gst_percent"])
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
                var model = JsonConvert.DeserializeObject<TaxModel>(body);

                if (model == null || string.IsNullOrWhiteSpace(model.description))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid data"), 400);
                    return;
                }

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "INSERT INTO gst_slabs (description, gst_percent) VALUES (@d, @p)", conn))
                {
                    cmd.Parameters.AddWithValue("@d", model.description);
                    cmd.Parameters.AddWithValue("@p", model.gst_percent);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Tax added")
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

                using (var conn = DbConfig.GetConnection())
                {
                    // 🔍 Check usage before delete
                    using (var check = new SQLiteCommand(
                        "SELECT COUNT(*) FROM products WHERE gst_id=@id", conn))
                    {
                        check.Parameters.AddWithValue("@id", id);

                        long count = (long)check.ExecuteScalar();

                        if (count > 0)
                        {
                            await HttpHelpers.WriteJsonAsync(
                                context.Response,
                                JsonResponse.Fail("Tax is used in products. Cannot delete."),
                                400
                            );
                            return;
                        }
                    }

                    // ✅ Safe delete
                    using (var cmd = new SQLiteCommand(
                        "DELETE FROM gst_slabs WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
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
                    JsonResponse.Fail(ex.Message),
                    500
                );
            }
        }
        //UPDATE
        public static async Task Update(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);
                string body = await HttpHelpers.ReadBodyAsync(context.Request);

                var model = JsonConvert.DeserializeObject<TaxModel>(body);

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "UPDATE gst_slabs SET description=@d, gst_percent=@p WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@d", model.description);
                    cmd.Parameters.AddWithValue("@p", model.gst_percent);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Update failed"), 500);
            }
        }
    }
}