using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Api;
using Swift_Bill.Data;

namespace Swift_Bill.Api.Handlers
{
    public static class FinancialYearHandler
    {
        public class FinancialYearRequest
        {
            public string description { get; set; }
            public string start_date { get; set; }
            public string end_date { get; set; }
            public bool set_active { get; set; }
        }

        public static async Task Add(HttpListenerContext context)
        {
            try
            {
                string body = await HttpHelpers.ReadBodyAsync(context.Request);
                var model = Newtonsoft.Json.JsonConvert.DeserializeObject<FinancialYearRequest>(body);

                if (model == null ||
                    string.IsNullOrWhiteSpace(model.description) ||
                    string.IsNullOrWhiteSpace(model.start_date) ||
                    string.IsNullOrWhiteSpace(model.end_date))
                {
                    await HttpHelpers.WriteJsonAsync(context.Response,
                        JsonResponse.Fail("Invalid input"), 400);
                    return;
                }

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    // 🚫 Overlap check
                    var checkCmd = new SQLiteCommand(@"
                SELECT COUNT(*) FROM financial_years
                WHERE NOT (
                    date(end_date) < date(@start)
                    OR date(start_date) > date(@end)
                )
            ", conn, tran);

                    checkCmd.Parameters.AddWithValue("@start", model.start_date);
                    checkCmd.Parameters.AddWithValue("@end", model.end_date);

                    long count = (long)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        await HttpHelpers.WriteJsonAsync(context.Response,
                            JsonResponse.Fail("Financial year overlaps existing"), 400);
                        return;
                    }

                    // Insert
                    var insertCmd = new SQLiteCommand(@"
                INSERT INTO financial_years (description, start_date, end_date, is_active)
                VALUES (@desc, @start, @end, 0)
            ", conn, tran);

                    insertCmd.Parameters.AddWithValue("@desc", model.description);
                    insertCmd.Parameters.AddWithValue("@start", model.start_date);
                    insertCmd.Parameters.AddWithValue("@end", model.end_date);

                    insertCmd.ExecuteNonQuery();

                    long newId = conn.LastInsertRowId;

                    // 🔥 Set active if requested
                    if (model.set_active)
                    {
                        new SQLiteCommand("UPDATE financial_years SET is_active = 0", conn, tran).ExecuteNonQuery();

                        var setCmd = new SQLiteCommand("UPDATE financial_years SET is_active = 1 WHERE id = @id", conn, tran);
                        setCmd.Parameters.AddWithValue("@id", newId);
                        setCmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    await HttpHelpers.WriteJsonAsync(context.Response,
                        JsonResponse.Ok(new { id = newId }, "Financial Year created"));
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Create failed"), 500);
            }
        }
        // ✅ Get last 3 FY
        public static async Task GetRecent(HttpListenerContext context)
        {
            try
            {
                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    SELECT id, description, is_active
                    FROM financial_years
                    ORDER BY id DESC
                    LIMIT 3
                ", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(reader["id"]),
                            description = reader["description"].ToString(),
                            is_active = Convert.ToInt32(reader["is_active"]) == 1
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("DB error"), 500);
            }
        }

        // ✅ Get active FY
        public static async Task GetActive(HttpListenerContext context)
        {
            try
            {
                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    SELECT id, description 
                    FROM financial_years 
                    WHERE is_active = 1
                    LIMIT 1
                ", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var data = new
                        {
                            id = Convert.ToInt32(reader["id"]),
                            description = reader["description"].ToString()
                        };

                        await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(data));
                        return;
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("No active FY"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("DB error"), 500);
            }
        }

        // ✅ Set active FY
        public static async Task SetActive(HttpListenerContext context)
        {
            try
            {
                string idText = context.Request.QueryString["id"];

                if (!int.TryParse(idText, out int id))
                {
                    await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Invalid ID"), 400);
                    return;
                }

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    // deactivate all
                    new SQLiteCommand("UPDATE financial_years SET is_active = 0", conn, tran).ExecuteNonQuery();

                    // activate selected
                    var cmd = new SQLiteCommand("UPDATE financial_years SET is_active = 1 WHERE id = @id", conn, tran);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(null, "Active FY updated"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Update failed"), 500);
            }
        }

        // Get all Financial Years
        public static async Task GetAll(HttpListenerContext context)
        {
            try
            {
                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
            SELECT id, description, start_date, end_date, is_active
            FROM financial_years
            ORDER BY id DESC
        ", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(reader["id"]),
                            description = reader["description"].ToString(),
                            start_date = Convert.ToDateTime(reader["start_date"]).ToString("yyyy-MM-dd"),
                            end_date = Convert.ToDateTime(reader["end_date"]).ToString("yyyy-MM-dd"),
                            is_active = Convert.ToInt32(reader["is_active"]) == 1
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("DB error"), 500);
            }
        }

        //Delete Only Bills of FY
        public static async Task DeleteBills(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                {
                    new SQLiteCommand("DELETE FROM sale_bills WHERE fin_year_id = @id", conn)
                    {
                        Parameters = { new SQLiteParameter("@id", id) }
                    }.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(null, "Bills deleted"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Delete failed"), 500);
            }
        }

        //Delte FY Entry With Bills
        public static async Task DeleteFull(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    new SQLiteCommand("DELETE FROM sale_bills WHERE fin_year_id = @id", conn, tran)
                    {
                        Parameters = { new SQLiteParameter("@id", id) }
                    }.ExecuteNonQuery();

                    new SQLiteCommand("DELETE FROM financial_years WHERE id = @id", conn, tran)
                    {
                        Parameters = { new SQLiteParameter("@id", id) }
                    }.ExecuteNonQuery();

                    tran.Commit();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(null, "FY deleted"));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Fail("Delete failed"), 500);
            }
        }
    }
}