using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Data;
using Swift_Bill.Helpers;

namespace Swift_Bill.Api.Handlers
{
    public static class BillingHandler
    {
        // =====================================
        // DTO
        // =====================================

        public class BillItem
        {
            public int product_id { get; set; }

            public double quantity { get; set; }

            public double price { get; set; }
        }

        public class BillRequest
        {
            public int financial_year_id { get; set; }

            public int bill_no { get; set; }

            public string bill_date { get; set; }

            public string customer_name { get; set; }

            public string phone_no { get; set; }

            public string payment_mode { get; set; }

            public double discount { get; set; }

            public string discount_type { get; set; }

            public int user_id { get; set; }

            public int firm_id { get; set; }

            public List<BillItem> items { get; set; }
        }

        // =====================================
        // SETTINGS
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
        // ROLE
        // =====================================

        private static string GetUserRole(
            SQLiteConnection conn,
            int userId)
        {
            using (var cmd =
                new SQLiteCommand(@"

SELECT r.description

FROM roles r

INNER JOIN user_roles ur
    ON ur.role_id=r.id

WHERE ur.user_id=@user

LIMIT 1

", conn))
            {
                cmd.Parameters.AddWithValue(
                    "@user",
                    userId);

                var role =
                    cmd.ExecuteScalar();

                return role == null
                    ? ""
                    : role.ToString();
            }
        }

        // =====================================
        // BILL OWNER
        // =====================================

        private static int GetBillCreator(
            SQLiteConnection conn,
            SQLiteTransaction tran,
            int billId)
        {
            using (var cmd =
                new SQLiteCommand(@"

SELECT created_by
FROM sale_bills
WHERE id=@id

", conn, tran))
            {
                cmd.Parameters.AddWithValue(
                    "@id",
                    billId);

                var obj =
                    cmd.ExecuteScalar();

                return obj == null
                    ? 0
                    : Convert.ToInt32(obj);
            }
        }

        // =====================================
        // BILL FIRM VALIDATION
        // =====================================

        private static void ValidateBillFirm(
            SQLiteConnection conn,
            int billId,
            int firmId)
        {
            using (var cmd =
                new SQLiteCommand(@"

SELECT firm_id
FROM sale_bills
WHERE id=@id

", conn))
            {
                cmd.Parameters.AddWithValue(
                    "@id",
                    billId);

                var obj =
                    cmd.ExecuteScalar();

                if (obj == null)
                {
                    throw new Exception(
                        "Bill not found");
                }

                int dbFirm =
                    Convert.ToInt32(obj);

                if (dbFirm != firmId)
                {
                    throw new Exception(
                        "Firm mismatch");
                }
            }
        }

        // =====================================
        // BILLING ENABLED
        // =====================================

        private static void ValidateBillingEnabled(
            SQLiteConnection conn,
            int firmId)
        {
            string enabled =
                GetFirmSetting(
                    conn,
                    firmId,
                    "enable_billing",
                    "1");

            if (enabled != "1")
            {
                throw new Exception(
                    "Billing disabled");
            }
        }

        // =====================================
        // BILL DATE
        // =====================================

        private static void ValidateBillingDate(
            SQLiteConnection conn,
            int firmId,
            DateTime billDate)
        {
            string allowBackdated =
                GetFirmSetting(
                    conn,
                    firmId,
                    "allow_backdated_billing",
                    "0");

            string allowFuture =
                GetFirmSetting(
                    conn,
                    firmId,
                    "allow_future_dated_billing",
                    "0");

            DateTime today =
                DateTime.Today;

            if (
                billDate.Date < today &&
                allowBackdated != "1")
            {
                throw new Exception(
                    "Backdated billing not allowed");
            }

            if (
                billDate.Date > today &&
                allowFuture != "1")
            {
                throw new Exception(
                    "Future dated billing not allowed");
            }
        }

        // =====================================
        // HEADER VALIDATION
        // =====================================

        private static void ValidateHeader(
            SQLiteConnection conn,
            BillRequest bill)
        {
            string requireCustomer =
                GetFirmSetting(
                    conn,
                    bill.firm_id,
                    "require_customer_name",
                    "0");

            string requirePhone =
                GetFirmSetting(
                    conn,
                    bill.firm_id,
                    "require_phone",
                    "0");

            if (
                requireCustomer == "1"
                &&
                string.IsNullOrWhiteSpace(
                    bill.customer_name))
            {
                throw new Exception(
                    "Customer Name required");
            }

            if (
                requirePhone == "1"
                &&
                string.IsNullOrWhiteSpace(
                    bill.phone_no))
            {
                throw new Exception(
                    "Phone Number required");
            }

            if (
                bill.items == null
                ||
                bill.items.Count == 0)
            {
                throw new Exception(
                    "No bill items");
            }
        }

        // =====================================
        // DISCOUNT
        // =====================================

        private static double CalculateDiscount(
            double grossAmount,
            double discount,
            string discountType)
        {
            if (discount <= 0)
                return 0;

            if (
                discountType != null
                &&
                discountType.Equals(
                    "percent",
                    StringComparison.OrdinalIgnoreCase))
            {
                return
                    grossAmount *
                    discount /
                    100.0;
            }

            return discount;
        }

        // =====================================
        // NEXT BILL NUMBER
        // =====================================

        public static async Task GetNextBill(
            HttpListenerContext context)
        {
            try
            {
                int fy =
                    Convert.ToInt32(
                        context.Request.QueryString["fy_id"]);

                int firm =
                    Convert.ToInt32(
                        context.Request.QueryString["firm_id"]);

                int next = 1;

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT next_bill_no

FROM firm_sequences

WHERE firm_id=@firm
AND financial_year_id=@fy

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firm);

                    cmd.Parameters.AddWithValue(
                        "@fy",
                        fy);

                    var obj =
                        cmd.ExecuteScalar();

                    if (obj != null)
                    {
                        next =
                            Convert.ToInt32(
                                obj);
                    }
                }

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Ok(
                        new
                        {
                            bill_no = next
                        }));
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
        // PRODUCT VALIDATION
        // =====================================

        private static void ValidateProduct(
            SQLiteConnection conn,
            int firmId,
            int productId,
            double rate)
        {
            using (var cmd =
                new SQLiteCommand(@"

SELECT
    p.id,
    p.hsn_code,
    p.gst_id

FROM products p

WHERE p.id=@id
AND p.firm_id=@firm
AND p.is_active=1

", conn))
            {
                cmd.Parameters.AddWithValue(
                    "@id",
                    productId);

                cmd.Parameters.AddWithValue(
                    "@firm",
                    firmId);

                using (var r =
                    cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        throw new Exception(
                            $"Invalid Product ({productId})");
                    }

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
                            "0");

                    string allowZeroRate =
                        GetFirmSetting(
                            conn,
                            firmId,
                            "allow_zero_rate",
                            "0");

                    string hsn =
                        r["hsn_code"]
                            ?.ToString();

                    int gstId =
                        r["gst_id"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(
                            r["gst_id"]);

                    if (
                        requireHsn == "1"
                        &&
                        string.IsNullOrWhiteSpace(
                            hsn))
                    {
                        throw new Exception(
                            "HSN required for product");
                    }

                    if (
                        requireGst == "1"
                        &&
                        gstId <= 0)
                    {
                        throw new Exception(
                            "GST slab required for product");
                    }

                    if (
                        allowZeroRate != "1"
                        &&
                        rate <= 0)
                    {
                        throw new Exception(
                            "Zero rate products not allowed");
                    }
                }
            }
        }

        // =====================================
        // SAVE
        // =====================================

        public static async Task Save(
            HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                var bill =
                    JsonConvert.DeserializeObject<BillRequest>(
                        body);

                using (var conn =
                    DbConfig.GetConnection())
                using (var tran =
                    conn.BeginTransaction())
                {
                    ValidateBillingEnabled(
                        conn,
                        bill.firm_id);

                    ValidateBillingDate(
                        conn,
                        bill.firm_id,
                        Convert.ToDateTime(
                            bill.bill_date));

                    ValidateHeader(
                        conn,
                        bill);

                    double grossAmount = 0;
                    double totalTax = 0;

                    long billId;

                    // =====================
                    // INSERT BILL HEADER
                    // =====================

                    using (var cmd =
                        new SQLiteCommand(@"

INSERT INTO sale_bills
(
    bill_no,
    fin_year_id,

    user_id,
    firm_id,

    bill_date,

    customer_name,
    phone_no,

    payment_mode,

    discount,
    discount_type,

    gross_amount,
    discount_amount,

    total_amount,
    total_tax,

    payment_reference,
    payment_link,
    payment_status,

    created_by,
    created_at,

    is_deleted
)
VALUES
(
    @billNo,
    @fy,

    @user,
    @firm,

    @billDate,

    @customer,
    @phone,

    @payment,

    @discount,
    @discountType,

    0,
    0,

    0,
    0,

    '',
    '',
    'Pending',

    @user,
    @createdAt,

    0
)

", conn, tran))
                    {
                        cmd.Parameters.AddWithValue(
                            "@billNo",
                            bill.bill_no);

                        cmd.Parameters.AddWithValue(
                            "@fy",
                            bill.financial_year_id);

                        cmd.Parameters.AddWithValue(
                            "@user",
                            bill.user_id);

                        cmd.Parameters.AddWithValue(
                            "@firm",
                            bill.firm_id);

                        cmd.Parameters.AddWithValue(
                            "@billDate",
                            bill.bill_date);

                        cmd.Parameters.AddWithValue(
                            "@customer",
                            bill.customer_name ?? "");

                        cmd.Parameters.AddWithValue(
                            "@phone",
                            bill.phone_no ?? "");

                        cmd.Parameters.AddWithValue(
                            "@payment",
                            bill.payment_mode ?? "Cash");

                        cmd.Parameters.AddWithValue(
                            "@discount",
                            bill.discount);

                        cmd.Parameters.AddWithValue(
                            "@discountType",
                            bill.discount_type ?? "amount");

                        cmd.Parameters.AddWithValue(
                            "@createdAt",
                            DateTime.Now);

                        cmd.ExecuteNonQuery();

                        billId =
                            conn.LastInsertRowId;
                    }

                    // =====================
                    // SAVE ITEMS
                    // =====================

                    foreach (var item in bill.items)
                    {
                        ValidateProduct(
                            conn,
                            bill.firm_id,
                            item.product_id,
                            item.price);

                        double gstPercent = 0;

                        using (var gstCmd =
                            new SQLiteCommand(@"

SELECT
    COALESCE(
        g.gst_percent,
        0
    )

FROM products p

LEFT JOIN gst_slabs g
    ON g.id=p.gst_id

WHERE p.id=@id

", conn, tran))
                        {
                            gstCmd.Parameters.AddWithValue(
                                "@id",
                                item.product_id);

                            gstPercent =
                                Convert.ToDouble(
                                    gstCmd.ExecuteScalar());
                        }

                        string pricingMode =
                            GetFirmSetting(
                                conn,
                                bill.firm_id,
                                "pricing_mode",
                                "inclusive");

                        double lineTotal =
                            item.quantity *
                            item.price;

                        double taxAmount;

                        if (
                            pricingMode.Equals(
                                "inclusive",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            double baseRate =
                                item.price /
                                (1 +
                                gstPercent / 100);

                            double taxPerUnit =
                                item.price -
                                baseRate;

                            taxAmount =
                                taxPerUnit *
                                item.quantity;
                        }
                        else
                        {
                            taxAmount =
                                lineTotal *
                                gstPercent /
                                100.0;

                            lineTotal +=
                                taxAmount;
                        }

                        grossAmount +=
                            lineTotal;

                        totalTax +=
                            taxAmount;

                        using (var itemCmd =
                            new SQLiteCommand(@"

INSERT INTO sale_bill_details
(
    sale_bill_id,

    product_id,

    qty,

    unit_rate,

    gst_percent,

    gst_amount,

    total_amount
)
VALUES
(
    @bill,

    @product,

    @qty,

    @rate,

    @gstPercent,

    @gstAmount,

    @total
)

", conn, tran))
                        {
                            itemCmd.Parameters.AddWithValue(
                                "@bill",
                                billId);

                            itemCmd.Parameters.AddWithValue(
                                "@product",
                                item.product_id);

                            itemCmd.Parameters.AddWithValue(
                                "@qty",
                                item.quantity);

                            itemCmd.Parameters.AddWithValue(
                                "@rate",
                                item.price);

                            itemCmd.Parameters.AddWithValue(
                                "@gstPercent",
                                gstPercent);

                            itemCmd.Parameters.AddWithValue(
                                "@gstAmount",
                                taxAmount);

                            itemCmd.Parameters.AddWithValue(
                                "@total",
                                lineTotal);

                            itemCmd.ExecuteNonQuery();
                        }
                    }

                    // =====================
                    // DISCOUNT
                    // =====================

                    double discountAmount =
                        CalculateDiscount(
                            grossAmount,
                            bill.discount,
                            bill.discount_type);

                    double netAmount =
                        grossAmount -
                        discountAmount;

                    if (netAmount < 0)
                    {
                        netAmount = 0;
                    }
                    // =====================
                    // UPDATE TOTALS
                    // =====================

                    using (var upd =
                        new SQLiteCommand(@"

UPDATE sale_bills
SET

    gross_amount=@gross,

    discount_amount=@discountAmount,

    total_amount=@net,

    total_tax=@tax

WHERE id=@id

", conn, tran))
                    {
                        upd.Parameters.AddWithValue(
                            "@gross",
                            grossAmount);

                        upd.Parameters.AddWithValue(
                            "@discountAmount",
                            discountAmount);

                        upd.Parameters.AddWithValue(
                            "@net",
                            netAmount);

                        upd.Parameters.AddWithValue(
                            "@tax",
                            totalTax);

                        upd.Parameters.AddWithValue(
                            "@id",
                            billId);

                        upd.ExecuteNonQuery();
                    }

                    // =====================
                    // UPDATE SEQUENCE
                    // =====================

                    using (var seqCmd =
                        new SQLiteCommand(@"

UPDATE firm_sequences

SET next_bill_no =
    next_bill_no + 1

WHERE firm_id=@firm
AND financial_year_id=@fy

", conn, tran))
                    {
                        seqCmd.Parameters.AddWithValue(
                            "@firm",
                            bill.firm_id);

                        seqCmd.Parameters.AddWithValue(
                            "@fy",
                            bill.financial_year_id);

                        seqCmd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    AuditLogger.Log(
                        bill.user_id,
                        bill.firm_id,

                        "BILL_CREATE",

                        "sale_bills",

                        (int)billId,

                        $"Bill No {bill.bill_no}"
                    );

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok(
                            new
                            {
                                bill_id = billId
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

        // =====================================
        // GET BILL
        // =====================================

        public static async Task GetBill(
            HttpListenerContext context)
        {
            try
            {
                int billId =
                    Convert.ToInt32(
                        context.Request.QueryString["id"]);

                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firmId"]);

                using (var conn =
                    DbConfig.GetConnection())
                {
                    ValidateBillFirm(
                        conn,
                        billId,
                        firmId);

                    object header = null;

                    using (var cmd =
                        new SQLiteCommand(@"

SELECT

    id,

    bill_no,

    fin_year_id,

    user_id,

    firm_id,

    bill_date,

    customer_name,

    phone_no,

    payment_mode,

    discount,

    discount_type,

    discount_amount,

    gross_amount,

    total_tax,

    total_amount,

    remarks,

    external_reference,

    payment_reference,

    payment_link,

    payment_status

FROM sale_bills

WHERE id=@id
AND is_deleted=0

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            billId);

                        using (var r =
                            cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                await HttpHelpers.WriteJsonAsync(
                                    context.Response,
                                    JsonResponse.Fail(
                                        "Bill not found"),
                                    404);

                                return;
                            }

                            header =
                                new
                                {
                                    id =
                                        Convert.ToInt32(
                                            r["id"]),

                                    bill_no =
                                        Convert.ToInt32(
                                            r["bill_no"]),

                                    financial_year_id =
                                        Convert.ToInt32(
                                            r["fin_year_id"]),

                                    user_id =
                                        Convert.ToInt32(
                                            r["user_id"]),

                                    firm_id =
                                        Convert.ToInt32(
                                            r["firm_id"]),

                                    bill_date =
                                        r["bill_date"]
                                            ?.ToString(),

                                    customer_name =
                                        r["customer_name"]
                                            ?.ToString(),

                                    phone_no =
                                        r["phone_no"]
                                            ?.ToString(),

                                    payment_mode =
                                        r["payment_mode"]
                                            ?.ToString(),

                                    discount =
                                        Convert.ToDouble(
                                            r["discount"]),

                                    discount_type =
                                        r["discount_type"]
                                            ?.ToString(),

                                    discount_amount =
                                        Convert.ToDouble(
                                            r["discount_amount"]),

                                    gross_amount =
                                        Convert.ToDouble(
                                            r["gross_amount"]),

                                    total_tax =
                                        Convert.ToDouble(
                                            r["total_tax"]),

                                    total_amount =
                                        Convert.ToDouble(
                                            r["total_amount"]),

                                    remarks =
                                        r["remarks"]
                                            ?.ToString(),

                                    external_reference =
                                        r["external_reference"]
                                            ?.ToString(),

                                    payment_reference =
                                        r["payment_reference"]
                                            ?.ToString(),

                                    payment_link =
                                        r["payment_link"]
                                            ?.ToString(),

                                    payment_status =
                                        r["payment_status"]
                                            ?.ToString()
                                };
                        }
                    }

                    var items =
                        new List<object>();

                    using (var cmd =
                        new SQLiteCommand(@"

SELECT

    d.product_id,

    p.description,

    d.qty,

    d.unit_rate,

    d.gst_percent,

    d.gst_amount,

    d.total_amount

FROM sale_bill_details d

INNER JOIN products p
    ON p.id=d.product_id

WHERE d.sale_bill_id=@bill

ORDER BY d.id

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@bill",
                            billId);

                        using (var r =
                            cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                items.Add(
                                    new
                                    {
                                        product_id =
                                            Convert.ToInt32(
                                                r["product_id"]),

                                        description =
                                            r["description"]
                                                ?.ToString(),

                                        quantity =
                                            Convert.ToDouble(
                                                r["qty"]),

                                        price =
                                            Convert.ToDouble(
                                                r["unit_rate"]),

                                        gst_percent =
                                            Convert.ToDouble(
                                                r["gst_percent"]),

                                        tax_amount =
                                            Convert.ToDouble(
                                                r["gst_amount"]),

                                        total =
                                            Convert.ToDouble(
                                                r["total_amount"])
                                    });
                            }
                        }
                    }

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok(
                            new
                            {
                                header,
                                items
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

        // =====================================
        // FIND BILL
        // =====================================

        public static async Task FindBill(
            HttpListenerContext context)
        {
            try
            {
                int billNo =
                    Convert.ToInt32(
                        context.Request.QueryString["billNo"]);

                int fy =
                    Convert.ToInt32(
                        context.Request.QueryString["fy"]);

                int firm =
                    Convert.ToInt32(
                        context.Request.QueryString["firm"]);

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT id

FROM sale_bills

WHERE bill_no=@bill
AND fin_year_id=@fy
AND firm_id=@firm
AND is_deleted=0

LIMIT 1

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@bill",
                        billNo);

                    cmd.Parameters.AddWithValue(
                        "@fy",
                        fy);

                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firm);

                    var obj =
                        cmd.ExecuteScalar();

                    if (obj == null)
                    {
                        await HttpHelpers.WriteJsonAsync(
                            context.Response,
                            JsonResponse.Fail(
                                "Bill not found"));

                        return;
                    }

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok(
                            new
                            {
                                bill_id =
                                    Convert.ToInt32(
                                        obj)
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
        // =====================================
        // UPDATE
        // =====================================

        public static async Task Update(
            HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                var bill =
                    JsonConvert.DeserializeObject<BillRequest>(
                        body);

                dynamic raw =
                    JsonConvert.DeserializeObject(
                        body);

                int billId =
                    (int)raw.bill_id;

                using (var conn =
                    DbConfig.GetConnection())
                using (var tran =
                    conn.BeginTransaction())
                {
                    ValidateBillFirm(
                        conn,
                        billId,
                        bill.firm_id);

                    ValidateBillingEnabled(
                        conn,
                        bill.firm_id);

                    ValidateBillingDate(
                        conn,
                        bill.firm_id,
                        Convert.ToDateTime(
                            bill.bill_date));

                    ValidateHeader(
                        conn,
                        bill);

                    string editPolicy =
                        GetFirmSetting(
                            conn,
                            bill.firm_id,
                            "billing_edit_policy",
                            "admin");

                    string role =
                        GetUserRole(
                            conn,
                            bill.user_id);

                    if (
                        editPolicy.Equals(
                            "admin",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        if (
                            !role.Equals(
                                "Admin",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            throw new Exception(
                                "Only administrators can edit bills");
                        }
                    }
                    else if (
                        editPolicy.Equals(
                            "creator",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        int creator =
                            GetBillCreator(
                                conn,
                                tran,
                                billId);

                        if (
                            creator != bill.user_id)
                        {
                            throw new Exception(
                                "Only bill creator can edit this bill");
                        }
                    }

                    double grossAmount = 0;
                    double totalTax = 0;

                    using (var cmd =
                        new SQLiteCommand(@"

UPDATE sale_bills
SET

    bill_date=@billDate,

    customer_name=@customer,

    phone_no=@phone,

    payment_mode=@payment,

    discount=@discount,

    discount_type=@discountType,

    updated_by=@user,

    updated_at=@updatedAt

WHERE id=@id

", conn, tran))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            billId);

                        cmd.Parameters.AddWithValue(
                            "@billDate",
                            bill.bill_date);

                        cmd.Parameters.AddWithValue(
                            "@customer",
                            bill.customer_name ?? "");

                        cmd.Parameters.AddWithValue(
                            "@phone",
                            bill.phone_no ?? "");

                        cmd.Parameters.AddWithValue(
                            "@payment",
                            bill.payment_mode ?? "Cash");

                        cmd.Parameters.AddWithValue(
                            "@discount",
                            bill.discount);

                        cmd.Parameters.AddWithValue(
                            "@discountType",
                            bill.discount_type ?? "amount");

                        cmd.Parameters.AddWithValue(
                            "@user",
                            bill.user_id);

                        cmd.Parameters.AddWithValue(
                            "@updatedAt",
                            DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    using (var del =
                        new SQLiteCommand(@"

DELETE FROM sale_bill_details
WHERE sale_bill_id=@bill

", conn, tran))
                    {
                        del.Parameters.AddWithValue(
                            "@bill",
                            billId);

                        del.ExecuteNonQuery();
                    }

                    foreach (var item in bill.items)
                    {
                        ValidateProduct(
                            conn,
                            bill.firm_id,
                            item.product_id,
                            item.price);

                        double gstPercent = 0;

                        using (var gstCmd =
                            new SQLiteCommand(@"

SELECT
COALESCE(
    g.gst_percent,
    0
)

FROM products p

LEFT JOIN gst_slabs g
ON g.id=p.gst_id

WHERE p.id=@id

", conn, tran))
                        {
                            gstCmd.Parameters.AddWithValue(
                                "@id",
                                item.product_id);

                            gstPercent =
                                Convert.ToDouble(
                                    gstCmd.ExecuteScalar());
                        }

                        string pricingMode =
                            GetFirmSetting(
                                conn,
                                bill.firm_id,
                                "pricing_mode",
                                "inclusive");

                        double lineTotal =
                            item.quantity *
                            item.price;

                        double taxAmount;

                        if (
                            pricingMode.Equals(
                                "inclusive",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            taxAmount =
                                lineTotal *
                                gstPercent /
                                (100 + gstPercent);
                        }
                        else
                        {
                            taxAmount =
                                lineTotal *
                                gstPercent /
                                100.0;

                            lineTotal +=
                                taxAmount;
                        }

                        grossAmount +=
                            lineTotal;

                        totalTax +=
                            taxAmount;

                        using (var itemCmd =
                            new SQLiteCommand(@"

INSERT INTO sale_bill_details
(
sale_bill_id,
product_id,
qty,
unit_rate,
gst_percent,
gst_amount,
total_amount
)
VALUES
(
@bill,
@product,
@qty,
@rate,
@gstPercent,
@gstAmount,
@total
)

", conn, tran))
                        {
                            itemCmd.Parameters.AddWithValue(
                                "@bill",
                                billId);

                            itemCmd.Parameters.AddWithValue(
                                "@product",
                                item.product_id);

                            itemCmd.Parameters.AddWithValue(
                                "@qty",
                                item.quantity);

                            itemCmd.Parameters.AddWithValue(
                                "@rate",
                                item.price);

                            itemCmd.Parameters.AddWithValue(
                                "@gstPercent",
                                gstPercent);

                            itemCmd.Parameters.AddWithValue(
                                "@gstAmount",
                                taxAmount);

                            itemCmd.Parameters.AddWithValue(
                                "@total",
                                lineTotal);

                            itemCmd.ExecuteNonQuery();
                        }
                    }

                    double discountAmount =
                        CalculateDiscount(
                            grossAmount,
                            bill.discount,
                            bill.discount_type);

                    double netAmount =
                        grossAmount -
                        discountAmount;

                    if (netAmount < 0)
                    {
                        netAmount = 0;
                    }

                    using (var upd =
                        new SQLiteCommand(@"

UPDATE sale_bills
SET

gross_amount=@gross,

discount_amount=@discountAmount,

total_amount=@net,

total_tax=@tax

WHERE id=@id

", conn, tran))
                    {
                        upd.Parameters.AddWithValue(
                            "@gross",
                            grossAmount);

                        upd.Parameters.AddWithValue(
                            "@discountAmount",
                            discountAmount);

                        upd.Parameters.AddWithValue(
                            "@net",
                            netAmount);

                        upd.Parameters.AddWithValue(
                            "@tax",
                            totalTax);

                        upd.Parameters.AddWithValue(
                            "@id",
                            billId);

                        upd.ExecuteNonQuery();
                    }

                    tran.Commit();

                    AuditLogger.Log(
                        bill.user_id,
                        bill.firm_id,
                        "BILL_UPDATE",
                        "sale_bills",
                        billId,
                        $"Bill No {bill.bill_no}"
                    );

                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Ok());
                }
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

        // =====================================
        // DELETE
        // =====================================

        public static async Task Delete(
            HttpListenerContext context)
        {
            try
            {
                string body =
                    await HttpHelpers.ReadBodyAsync(
                        context.Request);

                dynamic data =
                    JsonConvert.DeserializeObject(
                        body);

                int billId =
                    (int)data.bill_id;

                int userId =
                    (int)data.user_id;

                int firmId =
                    (int)data.firm_id;

                using (var conn =
                    DbConfig.GetConnection())
                {
                    ValidateBillFirm(
                        conn,
                        billId,
                        firmId);

                    string policy =
                        GetFirmSetting(
                            conn,
                            firmId,
                            "billing_delete_policy",
                            "never");

                    string role =
                        GetUserRole(
                            conn,
                            userId);

                    if (
                        policy.Equals(
                            "never",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception(
                            "Bill deletion disabled");
                    }

                    if (
                        policy.Equals(
                            "admin",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        if (
                            !role.Equals(
                                "Admin",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            throw new Exception(
                                "Only administrators can delete bills");
                        }
                    }
                    else if (
                        policy.Equals(
                            "creator",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        using (var cmd =
                            new SQLiteCommand(@"

SELECT created_by
FROM sale_bills
WHERE id=@id

", conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@id",
                                billId);

                            int creator =
                                Convert.ToInt32(
                                    cmd.ExecuteScalar());

                            if (
                                creator != userId)
                            {
                                throw new Exception(
                                    "Only bill creator can delete this bill");
                            }
                        }
                    }

                    using (var cmd =
                        new SQLiteCommand(@"

UPDATE sale_bills
SET

is_deleted=1,

deleted_by=@user,

deleted_at=@dt

WHERE id=@id

", conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            billId);

                        cmd.Parameters.AddWithValue(
                            "@user",
                            userId);

                        cmd.Parameters.AddWithValue(
                            "@dt",
                            DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }
                }

                AuditLogger.Log(
                    userId,
                    firmId,
                    "BILL_DELETE",
                    "sale_bills",
                    billId,
                    $"Bill Id {billId}"
                );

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

        // =====================================
        // QUICK SEARCH
        // =====================================

        public static async Task QuickSearchBills(
            HttpListenerContext context)
        {
            try
            {
                string q =
                    context.Request.QueryString["q"] ?? "";

                int firmId =
                    Convert.ToInt32(
                        context.Request.QueryString["firm"]);

                var list =
                    new List<object>();

                using (var conn =
                    DbConfig.GetConnection())
                using (var cmd =
                    new SQLiteCommand(@"

SELECT

id,
bill_no,
bill_date,

customer_name,
phone_no,

payment_mode,

total_amount

FROM sale_bills

WHERE

firm_id=@firm

AND is_deleted=0

AND
(
CAST(bill_no AS TEXT)
LIKE '%' || @q || '%'

OR

COALESCE(customer_name,'')
LIKE '%' || @q || '%'

OR

COALESCE(phone_no,'')
LIKE '%' || @q || '%'
)

ORDER BY
bill_date DESC,
bill_no DESC

LIMIT 50

", conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@firm",
                        firmId);

                    cmd.Parameters.AddWithValue(
                        "@q",
                        q);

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
                                            r["id"]),

                                    bill_no =
                                        Convert.ToInt32(
                                            r["bill_no"]),

                                    bill_date =
                                        r["bill_date"]
                                            ?.ToString(),

                                    customer_name =
                                        r["customer_name"]
                                            ?.ToString(),

                                    phone_no =
                                        r["phone_no"]
                                            ?.ToString(),

                                    payment_mode =
                                        r["payment_mode"]
                                            ?.ToString(),

                                    total_amount =
                                        Convert.ToDouble(
                                            r["total_amount"])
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
    }
}