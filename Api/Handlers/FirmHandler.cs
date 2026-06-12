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
    public class FirmHandler
    {
        // ================= GET ALL =================
        public static async Task GetAll(HttpListenerContext context)
        {
            try
            {
                var list = new List<object>();

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    SELECT
                        id,
                        firm_name,
                        gst_no,
                        phone,
                        email,
                        address,
                        is_default,
                        is_active
                    FROM firms
                    ORDER BY firm_name
                ", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = reader["id"],
                            firm_name = reader["firm_name"]?.ToString(),
                            gst_no = reader["gst_no"]?.ToString(),
                            phone = reader["phone"]?.ToString(),
                            email = reader["email"]?.ToString(),
                            address = reader["address"]?.ToString(),

                            is_default =
                                Convert.ToInt32(reader["is_default"]) == 1,

                            is_active =
                                Convert.ToInt32(reader["is_active"]) == 1
                        });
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
        //================== GET ACTIVE ==============
        public static async Task GetActive(HttpListenerContext context)
        {
            try
            {
                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
            SELECT
                id,
                firm_name,
                address,
                phone,
                email,
                gst_no,
                is_default,
                is_active
            FROM firms
            WHERE is_default = 1
            LIMIT 1
        ", con))
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        await HttpHelpers.WriteJsonAsync(
                            context.Response,
                            JsonResponse.Fail("No default firm found"));
                        return;
                    }

                    var firm = new
                    {
                        id = reader["id"],
                        firm_name = reader["firm_name"]?.ToString(),
                        address = reader["address"]?.ToString(),
                        phone = reader["phone"]?.ToString(),
                        email = reader["email"]?.ToString(),
                        gst_no = reader["gst_no"]?.ToString(),

                        is_default =
                            Convert.ToInt32(
                                reader["is_default"]
                            ) == 1,

                        is_active =
                            Convert.ToInt32(
                                reader["is_active"]
                            ) == 1
                    };

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok(firm));
                }
            }
            catch (Exception ex)
            {
                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(ex.Message),
                    500);
            }
        }
        // ================= GET ONE =================
        public static async Task Get(HttpListenerContext context)
        {
            try
            {
                string idStr = context.Request.QueryString["id"];

                if (!int.TryParse(idStr, out int id))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid ID"));
                    return;
                }

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    SELECT
                        id,
                        firm_name,
                        gst_no,
                        phone,
                        email,
                        address,
                        is_default,
                        is_active
                    FROM firms
                    WHERE id=@id
                ", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            await HttpHelpers.WriteJsonAsync(
                                context.Response,
                                JsonResponse.Fail("Firm not found"));
                            return;
                        }

                        var obj = new
                        {
                            id = reader["id"],
                            firm_name = reader["firm_name"]?.ToString(),
                            gst_no = reader["gst_no"]?.ToString(),
                            phone = reader["phone"]?.ToString(),
                            email = reader["email"]?.ToString(),
                            address = reader["address"]?.ToString(),

                            is_default =
                                Convert.ToInt32(reader["is_default"]) == 1,

                            is_active =
                                Convert.ToInt32(reader["is_active"]) == 1
                        };

                        await HttpHelpers.WriteJsonAsync(
                            context.Response,
                            JsonResponse.Ok(obj));
                    }
                }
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

                string name =
                    data?.firm_name;

                if (string.IsNullOrWhiteSpace(name))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Firm name required"));
                    return;
                }

                using (var con = DbConfig.GetConnection())
                {
                    if ((bool)data.is_default)
                    {
                        using (var resetCmd = new SQLiteCommand(
                            "UPDATE firms SET is_default=0",
                            con))
                        {
                            resetCmd.ExecuteNonQuery();
                        }
                    }

                    using (var cmd = new SQLiteCommand(@"
                        INSERT INTO firms
                        (
                            firm_name,
                            gst_no,
                            phone,
                            email,
                            address,
                            is_default,
                            is_active
                        )
                        VALUES
                        (
                            @name,
                            @gst,
                            @phone,
                            @email,
                            @address,
                            @default,
                            @active
                        )
                    ", con))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@gst",
                            (string)(data.gst_no ?? ""));
                        cmd.Parameters.AddWithValue("@phone",
                            (string)(data.phone ?? ""));
                        cmd.Parameters.AddWithValue("@email",
                            (string)(data.email ?? ""));
                        cmd.Parameters.AddWithValue("@address",
                            (string)(data.address ?? ""));

                        cmd.Parameters.AddWithValue("@default",
                            (bool)data.is_default ? 1 : 0);

                        cmd.Parameters.AddWithValue("@active",
                            (bool)data.is_active ? 1 : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Firm added"));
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

                int id = data.id;

                using (var con = DbConfig.GetConnection())
                {
                    if ((bool)data.is_default)
                    {
                        using (var resetCmd = new SQLiteCommand(
                            "UPDATE firms SET is_default=0",
                            con))
                        {
                            resetCmd.ExecuteNonQuery();
                        }
                    }

                    using (var cmd = new SQLiteCommand(@"
                        UPDATE firms
                        SET
                            firm_name=@name,
                            gst_no=@gst,
                            phone=@phone,
                            email=@email,
                            address=@address,
                            is_default=@default,
                            is_active=@active
                        WHERE id=@id
                    ", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.Parameters.AddWithValue("@name",
                            (string)data.firm_name);

                        cmd.Parameters.AddWithValue("@gst",
                            (string)(data.gst_no ?? ""));

                        cmd.Parameters.AddWithValue("@phone",
                            (string)(data.phone ?? ""));

                        cmd.Parameters.AddWithValue("@email",
                            (string)(data.email ?? ""));

                        cmd.Parameters.AddWithValue("@address",
                            (string)(data.address ?? ""));

                        cmd.Parameters.AddWithValue("@default",
                            (bool)data.is_default ? 1 : 0);

                        cmd.Parameters.AddWithValue("@active",
                            (bool)data.is_active ? 1 : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Firm updated"));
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
                string idStr =
                    context.Request.QueryString["id"];

                if (!int.TryParse(idStr, out int id))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Invalid ID"));
                    return;
                }

                using (var con = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "DELETE FROM firms WHERE id=@id",
                    con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(null, "Firm deleted"));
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