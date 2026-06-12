using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Api;
using Swift_Bill.Data;
using System.Windows.Forms;
namespace Swift_Bill.Api.Handlers
{
    public static class BillSearchHandler
    {
        // ================= SEARCH =================
        public static async Task Search(HttpListenerContext context)
        {
            try
            {
                string term = context.Request.QueryString["q"] ?? "";
                string pageStr = context.Request.QueryString["page"] ?? "1";
                string from = context.Request.QueryString["from"];
                string to = context.Request.QueryString["to"];
                string fyText = context.Request.QueryString["fy_id"];
                string deleted = context.Request.QueryString["deleted"];

                int page = int.Parse(pageStr);
                int fy = 0;

                if (!string.IsNullOrEmpty(fyText))
                {
                    int.TryParse(fyText, out fy);
                }

                if (fy == 0)
                {
                    await HttpHelpers.WriteJsonAsync(context.Response,
                        JsonResponse.Fail("Invalid financial year"), 400);
                    return;
                }

                bool showDeleted = deleted == "1";

                int limit = 10;
                int offset = (page - 1) * limit;

                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand($@"
            SELECT id, bill_no, bill_date, customer_name, phone_no, total_amount, is_deleted
            FROM sale_bills
            WHERE fin_year_id = @fy
            AND is_deleted = {(showDeleted ? 1 : 0)}

            AND (
                @q = '' OR
                customer_name LIKE @q OR
                phone_no LIKE @q OR
                 CAST(bill_no AS TEXT) LIKE @q
            )

            AND (@from IS NULL OR date(bill_date) >= date(@from))
            AND (@to IS NULL OR date(bill_date) <= date(@to))

            ORDER BY
            CASE WHEN CAST(bill_no AS TEXT) = @term THEN 0 ELSE 1 END,
            bill_no DESC
            LIMIT @lim OFFSET @off
        ", conn))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);

                    cmd.Parameters.AddWithValue(
                        "@term",
                        string.IsNullOrWhiteSpace(term) ? "" : term
                    );

                    cmd.Parameters.AddWithValue(
                        "@q",
                        "%" + (string.IsNullOrWhiteSpace(term) ? "" : term) + "%"
                    );

                    cmd.Parameters.AddWithValue(
                        "@from",
                        string.IsNullOrWhiteSpace(from)
                            ? (object)DBNull.Value
                            : from
                    );

                    cmd.Parameters.AddWithValue(
                        "@to",
                        string.IsNullOrWhiteSpace(to)
                            ? (object)DBNull.Value
                            : to
                    );

                    cmd.Parameters.AddWithValue("@lim", limit);
                    cmd.Parameters.AddWithValue("@off", offset);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(r["id"]),
                            bill_no = Convert.ToInt32(r["bill_no"]),
                            bill_date = r["bill_date"]?.ToString(),
                            customer_name = r["customer_name"] == DBNull.Value ? "" : r["customer_name"].ToString(),
                            phone_no = r["phone_no"] == DBNull.Value ? "" : r["phone_no"].ToString(),
                            total_amount = Convert.ToDouble(r["total_amount"]),
                            is_deleted = Convert.ToInt32(r["is_deleted"])
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Search failed"), 500);
            }
        }
        // ================= GET ITEMS =================
        public static async Task GetItems(HttpListenerContext context)
        {
            try
            {
                int billId = int.Parse(context.Request.QueryString["id"]);

                var list = new List<object>();

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(@"
                    SELECT d.id, p.description, d.qty, d.unit_rate, d.gst_amount, d.total_amount
                    FROM sale_bill_details d
                    JOIN products p ON d.product_id = p.id
                    WHERE d.sale_bill_id = @id
                ", conn))
                {
                    cmd.Parameters.AddWithValue("@id", billId);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        list.Add(new
                        {
                            id = Convert.ToInt32(r["id"]),
                            description = r["description"].ToString(),
                            qty = Convert.ToDouble(r["qty"]),
                            rate = Convert.ToDouble(r["unit_rate"]),
                            gst = Convert.ToDouble(r["gst_amount"] ?? 0),
                            total = Convert.ToDouble(r["total_amount"])
                        });
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Fetch items failed"), 500);
            }
        }

        // ================= UPDATE ITEM =================
        public static async Task UpdateItem(HttpListenerContext context)
        {
            try
            {
                string body = await HttpHelpers.ReadBodyAsync(context.Request);
                dynamic data = JsonConvert.DeserializeObject(body);

                int itemId = data.id;
                double qty = data.qty;
                double rate = data.rate; // GST inclusive rate

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    // ================= GET GST % =================
                    var gstCmd = new SQLiteCommand(@"
                SELECT p.gst_id, g.gst_percent
                FROM sale_bill_details d
                JOIN products p ON d.product_id = p.id
                LEFT JOIN gst_slabs g ON g.id = p.gst_id
                WHERE d.id=@id
            ", conn, tran);

                    gstCmd.Parameters.AddWithValue("@id", itemId);

                    double gstPercent = 0;
                    var rGst = gstCmd.ExecuteReader();

                    if (rGst.Read() && rGst["gst_percent"] != DBNull.Value)
                    {
                        gstPercent = Convert.ToDouble(rGst["gst_percent"]);
                    }
                    rGst.Close();

                    // ================= GST-INCLUSIVE CALC =================
                    double baseRate = rate / (1 + (gstPercent / 100));
                    double gstPerUnit = rate - baseRate;

                    double totalAmount = qty * rate;          // final amount (inclusive)
                    double gstAmount = qty * gstPerUnit;      // total GST

                    // ================= UPDATE ITEM =================
                    var cmd = new SQLiteCommand(@"
                UPDATE sale_bill_details
                SET qty=@q,
                    unit_rate=@r,
                    gst_percent=@gp,
                    gst_amount=@gst,
                    total_amount=@tot
                WHERE id=@id
            ", conn, tran);

                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@r", rate);
                    cmd.Parameters.AddWithValue("@gp", gstPercent);
                    cmd.Parameters.AddWithValue("@gst", gstAmount);
                    cmd.Parameters.AddWithValue("@tot", totalAmount);
                    cmd.Parameters.AddWithValue("@id", itemId);

                    cmd.ExecuteNonQuery();

                    // ================= GET BILL ID =================
                    var billCmd = new SQLiteCommand(
                        "SELECT sale_bill_id FROM sale_bill_details WHERE id=@id",
                        conn, tran);

                    billCmd.Parameters.AddWithValue("@id", itemId);
                    int billId = Convert.ToInt32(billCmd.ExecuteScalar());

                    // ================= RECALCULATE BILL =================
                    RecalculateBill(conn, tran, billId);

                    tran.Commit();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Update failed"), 500);
            }
        }
        // ================= DELETE ITEM =================
        public static async Task DeleteItem(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    // get bill id
                    var billCmd = new SQLiteCommand(
                        "SELECT sale_bill_id FROM sale_bill_details WHERE id=@id",
                        conn, tran);

                    billCmd.Parameters.AddWithValue("@id", id);
                    int billId = Convert.ToInt32(billCmd.ExecuteScalar());

                    // delete item
                    var del = new SQLiteCommand(
                        "DELETE FROM sale_bill_details WHERE id=@id",
                        conn, tran);

                    del.Parameters.AddWithValue("@id", id);
                    del.ExecuteNonQuery();

                    RecalculateBill(conn, tran, billId);

                    tran.Commit();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Delete item failed"), 500);
            }
        }

        // ================= DELETE BILL =================
        public static async Task DeleteBill(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "UPDATE sale_bills SET is_deleted=1 WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Delete bill failed"), 500);
            }
        }
        
        // ================= COMMON RECALC =================
        private static void RecalculateBill(SQLiteConnection conn, SQLiteTransaction tran, int billId)
        {
            var totalCmd = new SQLiteCommand(@"
                SELECT 
                    COALESCE(SUM(total_amount),0),
                    COALESCE(SUM(gst_amount),0)
                FROM sale_bill_details
                WHERE sale_bill_id = @bid
            ", conn, tran);

            totalCmd.Parameters.AddWithValue("@bid", billId);

            var r = totalCmd.ExecuteReader();
            r.Read();

            double total = Convert.ToDouble(r[0]);
            double gst = Convert.ToDouble(r[1]);

            r.Close();

            var upd = new SQLiteCommand(@"
                UPDATE sale_bills
                SET total_amount=@tot, total_tax=@gst
                WHERE id=@id
            ", conn, tran);

            upd.Parameters.AddWithValue("@tot", total);
            upd.Parameters.AddWithValue("@gst", gst);
            upd.Parameters.AddWithValue("@id", billId);

            upd.ExecuteNonQuery();
        }

        // ================= RESTORE BILL ==================
        public static async Task RestoreBill(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var cmd = new SQLiteCommand(
                    "UPDATE sale_bills SET is_deleted=0 WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Restore failed"), 500);
            }
        }
        
        // ================= TAX BREAKUP ==================
        public static async Task GetTaxBreakup(HttpListenerContext context)
        {
            int billId = int.Parse(context.Request.QueryString["id"]);

            var list = new List<object>();

            using (var conn = DbConfig.GetConnection())
            using (var cmd = new SQLiteCommand(@"
        SELECT gst_percent, SUM(gst_amount) AS total_gst
        FROM sale_bill_details
        WHERE sale_bill_id=@id
        GROUP BY gst_percent
    ", conn))
            {
                cmd.Parameters.AddWithValue("@id", billId);

                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        percent = r["gst_percent"],
                        amount = r["total_gst"]
                    });
                }
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
        }

        //================== GET FULL BILL ================
        public static async Task GetFull(HttpListenerContext context)
        {
            int id = int.Parse(context.Request.QueryString["id"]);

            using (var conn = DbConfig.GetConnection())
            {
                var cmd = new SQLiteCommand(@"
            SELECT bill_no, bill_date, customer_name, phone_no
            FROM sale_bills WHERE id=@id
        ", conn);

                cmd.Parameters.AddWithValue("@id", id);

                var r = cmd.ExecuteReader();
                r.Read();

                var bill = new
                {
                    bill_no = r["bill_no"],
                    bill_date = r["bill_date"],
                    customer_name = r["customer_name"],
                    phone_no = r["phone_no"],
                    items = new List<object>()
                };

                r.Close();

                var itemsCmd = new SQLiteCommand(@"
            SELECT d.id, d.product_id, p.description,
                   d.qty, d.unit_rate, d.gst_percent, d.total_amount
            FROM sale_bill_details d
            JOIN products p ON p.id = d.product_id
            WHERE d.sale_bill_id=@id
        ", conn);

                itemsCmd.Parameters.AddWithValue("@id", id);

                var itemsReader = itemsCmd.ExecuteReader();

                var list = new List<object>();

                while (itemsReader.Read())
                {
                    list.Add(new
                    {
                        id = itemsReader["id"],
                        product_id = itemsReader["product_id"],
                        description = itemsReader["description"],
                        qty = itemsReader["qty"],
                        rate = itemsReader["unit_rate"],
                        gst_percent = itemsReader["gst_percent"],
                        total = itemsReader["total_amount"]
                    });
                }

                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Ok(new
                    {
                        bill_no = bill.bill_no,
                        bill_date = bill.bill_date,
                        customer_name = bill.customer_name,
                        phone_no = bill.phone_no,
                        items = list
                    }));
            }
        }

        //================== UPDATE FULL BILL =============
        public static async Task UpdateFull(HttpListenerContext context)
        {
            string body = await HttpHelpers.ReadBodyAsync(context.Request);
            dynamic data = JsonConvert.DeserializeObject(body);

            int billId = data.id;

            using (var conn = DbConfig.GetConnection())
            using (var tran = conn.BeginTransaction())
            {
                // delete old items
                new SQLiteCommand("DELETE FROM sale_bill_details WHERE sale_bill_id=@id", conn, tran)
                {
                    Parameters = { new SQLiteParameter("@id", billId) }
                }.ExecuteNonQuery();

                double total = 0;
                double tax = 0;

                foreach (var item in data.items)
                {
                    double qty = item.qty;
                    double rate = item.rate;
                    double gst = item.gst_percent;

                    double baseRate = rate / (1 + gst / 100);
                    double gstAmt = rate - baseRate;

                    double lineTotal = qty * rate;

                    total += lineTotal;
                    tax += qty * gstAmt;

                    var cmd = new SQLiteCommand(@"
                INSERT INTO sale_bill_details
                (sale_bill_id, product_id, qty, unit_rate, gst_percent, gst_amount, total_amount)
                VALUES (@bid, @pid, @qty, @rate, @gp, @gst, @tot)
            ", conn, tran);

                    cmd.Parameters.AddWithValue("@bid", billId);
                    cmd.Parameters.AddWithValue("@pid", item.product_id);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@rate", rate);
                    cmd.Parameters.AddWithValue("@gp", gst);
                    cmd.Parameters.AddWithValue("@gst", qty * gstAmt);
                    cmd.Parameters.AddWithValue("@tot", lineTotal);

                    cmd.ExecuteNonQuery();
                }

                // update header
                var upd = new SQLiteCommand(@"
            UPDATE sale_bills
            SET total_amount=@tot, total_tax=@tax,
                bill_date=@dt, customer_name=@name, phone_no=@ph
            WHERE id=@id
        ", conn, tran);

                upd.Parameters.AddWithValue("@tot", total);
                upd.Parameters.AddWithValue("@tax", tax);
                upd.Parameters.AddWithValue("@dt", (string)data.bill_date);
                upd.Parameters.AddWithValue("@name", (string)data.customer_name);
                upd.Parameters.AddWithValue("@ph", (string)data.phone_no);
                upd.Parameters.AddWithValue("@id", billId);

                upd.ExecuteNonQuery();

                tran.Commit();
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
        }

        //================== DELETE BILL PERMANENT ========
        public static async Task DeleteBillPermanent(HttpListenerContext context)
        {
            try
            {
                int id = int.Parse(context.Request.QueryString["id"]);

                using (var conn = DbConfig.GetConnection())
                using (var tran = conn.BeginTransaction())
                {
                    // delete child items first
                    var delItems = new SQLiteCommand(
                        "DELETE FROM sale_bill_details WHERE sale_bill_id=@id",
                        conn, tran);

                    delItems.Parameters.AddWithValue("@id", id);
                    delItems.ExecuteNonQuery();

                    // delete bill
                    var delBill = new SQLiteCommand(
                        "DELETE FROM sale_bills WHERE id=@id",
                        conn, tran);

                    delBill.Parameters.AddWithValue("@id", id);
                    delBill.ExecuteNonQuery();

                    tran.Commit();
                }

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Permanent delete failed"), 500);
            }
        }

    }
}