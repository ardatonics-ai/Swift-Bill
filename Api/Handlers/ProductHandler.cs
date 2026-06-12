using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Swift_Bill.Data;

namespace Swift_Bill.Api.Handlers
{
    public static class ProductHandler
    {
        // =====================================
        // SETTINGS HELPER
        // =====================================

        private static string GetFirmSetting(
            SQLiteConnection conn,
            int firmId,
            string key,
            string defaultValue)
        {
            using (var cmd =
                new SQLiteCommand(@"

SELECT setting_value
FROM settings
WHERE scope='firm'
AND scope_id=@firm
AND setting_key=@key

", conn))
            {
                cmd.Parameters.AddWithValue(
                    "@firm",
                    firmId);

                cmd.Parameters.AddWithValue(
                    "@key",
                    key);

                var value =
                    cmd.ExecuteScalar();

                return value == null
                    ? defaultValue
                    : value.ToString();
            }
        }

        // =====================================
        // VALIDATION
        // =====================================

        private static void ValidateProduct(
            SQLiteConnection conn,
            int firmId,
            dynamic d)
        {
            string requireHsn =
                GetFirmSetting(
                    conn,
                    firmId,
                    "require_hsn",
                    "0");

            string requireGst =
                GetFirmSetting(
                    conn,
                    firmId,
                    "require_gst",
                    "1");

            string allowZeroRate =
                GetFirmSetting(
                    conn,
                    firmId,
                    "allow_zero_rate",
                    "0");

            string description =
                (string)d.description ?? "";

            string hsn =
                (string)(d.hsn_code ?? "");

            double rate =
                Convert.ToDouble(
                    d.rate ?? 0);

            int gstId =
                Convert.ToInt32(
                    d.gst_id ?? 0);

            if (string.IsNullOrWhiteSpace(
                description))
            {
                throw new Exception(
                    "Description is required");
            }

            if (
                requireHsn == "1"
                &&
                string.IsNullOrWhiteSpace(
                    hsn))
            {
                throw new Exception(
                    "HSN Code is required");
            }

            if (
                requireGst == "1"
                &&
                gstId <= 0)
            {
                throw new Exception(
                    "GST Slab is required");
            }

            if (
                allowZeroRate == "0"
                &&
                rate <= 0)
            {
                throw new Exception(
                    "Rate must be greater than zero");
            }
        }

        // =====================================
        // GET ALL
        // =====================================

        public static async Task GetAll(
            HttpListenerContext context)
        {
            try
            {
                int firmId =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["firmId"]);

                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT
    p.id,

    p.description,

    p.hsn_code,

    p.rate,

    p.firm_id,

    p.brand_id,

    p.model_id,

    p.category_id,

    p.uom_id,

    p.gst_id,

    p.is_active,

    c.description
        AS category,

    b.description
        AS brand,

    m.description
        AS model,

    u.description
        AS uom,

    g.description
        AS gst,

    COALESCE(
        g.gst_percent,
        0
    ) AS gst_percent

FROM products p

LEFT JOIN categories c
    ON p.category_id = c.id

LEFT JOIN brands b
    ON p.brand_id = b.id

LEFT JOIN product_models m
    ON p.model_id = m.id

LEFT JOIN uoms u
    ON p.uom_id = u.id

LEFT JOIN gst_slabs g
    ON p.gst_id = g.id

WHERE p.firm_id=@firm

AND P.is_active= 1

ORDER BY p.description

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    using (var reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(
                                new
                                {
                                    id =
                                        Convert.ToInt32(
                                            reader["id"]),

                                    description =
                                        reader["description"]
                                            ?.ToString(),

                                    hsn_code =
                                        reader["hsn_code"]
                                            ?.ToString(),

                                    rate =
                                        Convert.ToDouble(
                                            reader["rate"]),

                                    firm_id =
                                        Convert.ToInt32(
                                            reader["firm_id"]),

                                    brand_id =
                                        reader["brand_id"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["brand_id"]),

                                    model_id =
                                        reader["model_id"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["model_id"]),

                                    category_id =
                                        reader["category_id"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["category_id"]),

                                    uom_id =
                                        reader["uom_id"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["uom_id"]),

                                    gst_id =
                                        reader["gst_id"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["gst_id"]),

                                    category =
                                        reader["category"]
                                            ?.ToString(),

                                    brand =
                                        reader["brand"]
                                            ?.ToString(),

                                    model =
                                        reader["model"]
                                            ?.ToString(),

                                    uom =
                                        reader["uom"]
                                            ?.ToString(),

                                    gst =
                                        reader["gst"]
                                            ?.ToString(),

                                    gst_percent =
                                        Convert.ToDouble(
                                            reader["gst_percent"]),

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
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }
        // =====================================
        // SEARCH
        // =====================================

        public static async Task Search(
            HttpListenerContext context)
        {
            try
            {
                int firmId =
                    Convert.ToInt32(
                        context.Request
                            .QueryString["firmId"]);

                string q =
                    context.Request
                        .QueryString["q"] ?? "";

                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT
    p.id,

    p.description,

    p.rate,

    COALESCE(
        g.gst_percent,
        0
    ) AS gst_percent

FROM products p

LEFT JOIN gst_slabs g
    ON g.id=p.gst_id

WHERE
    p.firm_id=@firm

    AND p.is_active=1

    AND
    (
        p.description
            LIKE '%' || @q || '%'

        OR

        p.hsn_code
            LIKE '%' || @q || '%'
    )

ORDER BY
    p.description

LIMIT 50

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    cmd.Parameters.AddWithValue(
                        "@q",
                        q);

                    using (var reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(
                                new
                                {
                                    id =
                                        Convert.ToInt32(
                                            reader["id"]),

                                    description =
                                        reader["description"]
                                            ?.ToString(),

                                    rate =
                                        Convert.ToDouble(
                                            reader["rate"]),

                                    gst_percent =
                                        Convert.ToDouble(
                                            reader["gst_percent"])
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
                    JsonResponse.Fail(
                        ex.Message),
                    500);
            }
        }

        // =====================================
        // ADD
        // =====================================

        public static async Task Add(
            HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic d =
                    JsonConvert
                        .DeserializeObject(
                            body);

                int firmId =
                    (int)d.firm_id;

                using (var conn =
                    DbConfig.GetConnection())
                {
                    ValidateProduct(
                        conn,
                        firmId,
                        d);

                    using (var cmd =
                        new SQLiteCommand(@"

INSERT INTO products
(
    description,

    category_id,

    brand_id,

    model_id,

    uom_id,

    gst_id,

    hsn_code,

    rate,

    firm_id,

    is_active
)
VALUES
(
    @description,

    @category,

    @brand,

    @model,

    @uom,

    @gst,

    @hsn,

    @rate,

    @firm,

    @active
)

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@description",
                            (string)d.description);

                        cmd.Parameters.AddWithValue(
                            "@category",
                            (int)(
                                d.category_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@brand",
                            (int)(
                                d.brand_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@model",
                            (int)(
                                d.model_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@uom",
                            (int)(
                                d.uom_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@gst",
                            (int)(
                                d.gst_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@hsn",
                            (string)(
                                d.hsn_code ?? ""));

                        cmd.Parameters.AddWithValue(
                            "@rate",
                            Convert.ToDouble(
                                d.rate ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@firm",
                            firmId);

                        cmd.Parameters.AddWithValue(
                            "@active",
                            (bool)d.is_active
                                ? 1
                                : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Product Added"));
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
        // =====================================
        // UPDATE
        // =====================================

        public static async Task Update(
            HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers
                        .ReadBodyAsync(
                            context.Request);

                dynamic d =
                    JsonConvert
                        .DeserializeObject(
                            body);

                int firmId =
                    (int)d.firm_id;

                using (var conn =
                    DbConfig.GetConnection())
                {
                    ValidateProduct(
                        conn,
                        firmId,
                        d);

                    using (var cmd =
                        new SQLiteCommand(@"

UPDATE products
SET
    description=@description,

    category_id=@category,

    brand_id=@brand,

    model_id=@model,

    uom_id=@uom,

    gst_id=@gst,

    hsn_code=@hsn,

    rate=@rate,

    is_active=@active

WHERE id=@id

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            (int)d.id);

                        cmd.Parameters.AddWithValue(
                            "@description",
                            (string)d.description);

                        cmd.Parameters.AddWithValue(
                            "@category",
                            (int)(
                                d.category_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@brand",
                            (int)(
                                d.brand_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@model",
                            (int)(
                                d.model_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@uom",
                            (int)(
                                d.uom_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@gst",
                            (int)(
                                d.gst_id ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@hsn",
                            (string)(
                                d.hsn_code ?? ""));

                        cmd.Parameters.AddWithValue(
                            "@rate",
                            Convert.ToDouble(
                                d.rate ?? 0));

                        cmd.Parameters.AddWithValue(
                            "@active",
                            (bool)d.is_active
                                ? 1
                                : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Product Updated"));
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

        // =====================================
        // DELETE
        // =====================================

        public static async Task Delete(
            HttpListenerContext context)
        {
            try
            {
                string idText =
                    context.Request
                        .QueryString["id"];

                if (!int.TryParse(
                    idText,
                    out int id))
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail(
                            "Invalid Product Id"),
                        400);

                    return;
                }

                using (var conn =
                    DbConfig.GetConnection())
                {
                    // Prevent delete if used in bills

                    using (var chk =
                        new SQLiteCommand(@"

SELECT COUNT(*)
FROM sale_bill_details
WHERE product_id=@id

", conn))
                    {
                        chk.Parameters.AddWithValue(
                            "@id",
                            id);

                        long count =
                            Convert.ToInt64(
                                chk.ExecuteScalar());

                        if (count > 0)
                        {
                            await HttpHelpers.WriteJsonAsync(
                                context.Response,
                                JsonResponse.Fail(
                                    "Product already used in billing"),
                                400);

                            return;
                        }
                    }

                    using (var cmd =
                        new SQLiteCommand(@"

DELETE FROM products
WHERE id=@id

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            id);

                        cmd.ExecuteNonQuery();
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        null,
                        "Product Deleted"));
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

        public static async Task Deactivate(
    HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                dynamic d =
                    JsonConvert.DeserializeObject(
                        body);

                int id =
                    (int)d.id;

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

UPDATE products
SET is_active=0
WHERE id=@id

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

        public static async Task Restore(
    HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                dynamic d =
                    JsonConvert.DeserializeObject(
                        body);

                int id =
                    (int)d.id;

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

UPDATE products
SET is_active=1
WHERE id=@id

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


    }
}