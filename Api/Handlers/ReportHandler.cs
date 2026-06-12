using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Net;
using System.Threading.Tasks;
using Swift_Bill.Api;
using Swift_Bill.Data;
using Swift_Bill.Printing;
using Swift_Bill.Services;
using System.IO;

namespace Swift_Bill.Api.Handlers
{
    public static class ReportsHandler
    {
        // ================= COMMON QUERY FILTER =================
       private const string filter = @"
    WHERE is_deleted = 0
    AND fin_year_id = @fy
    AND date(bill_date) BETWEEN date(@from) AND date(@to)
";

        private static List<dynamic> GetReportData(string type, string from, string to, int fy)
        {
            var list = new List<dynamic>();

            using (var conn = DbConfig.GetConnection())
            {
                string sql = "";

                if (type == "bill")
                    sql = @"SELECT bill_no, total_amount, total_tax,
                   (total_amount-total_tax)
                   FROM sale_bills
                   WHERE is_deleted=0 AND fin_year_id=@fy
                   AND date(bill_date) BETWEEN date(@from) AND date(@to)";

                if (type == "day")
                    sql = @"SELECT date(bill_date),
                   SUM(total_amount), SUM(total_tax),
                   SUM(total_amount-total_tax)
                   FROM sale_bills
                   WHERE is_deleted=0 AND fin_year_id=@fy
                   AND date(bill_date) BETWEEN date(@from) AND date(@to)
                   GROUP BY date(bill_date)";

                if (type == "month")
                    sql = @"SELECT strftime('%m-%Y',bill_date),
                   SUM(total_amount), SUM(total_tax),
                   SUM(total_amount-total_tax)
                   FROM sale_bills
                   WHERE is_deleted=0 AND fin_year_id=@fy
                   GROUP BY strftime('%Y-%m',bill_date)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@fy", fy);
                    cmd.Parameters.AddWithValue("@from", from);
                    cmd.Parameters.AddWithValue("@to", to);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        list.Add(new
                        {
                            bill_no = r[0],
                            total_amount = r[1],
                            gst_total = r[2],
                            rate_total = r[3],
                            date = r[0],
                            total_sales = r[1],
                            total_gst = r[2],
                            net_amount = r[3],
                            month = r[0]
                        });
                    }
                }
            }

            return list;
        }

        // ================= BILL WISE =================
        public static async Task BillWise(HttpListenerContext context)
        {
            string from = context.Request.QueryString["from"];
            string to = context.Request.QueryString["to"];
            int fy = int.Parse(context.Request.QueryString["fy_id"]);

            var list = new List<object>();

            using (var conn = DbConfig.GetConnection())
            using (var cmd = new SQLiteCommand($@"
        SELECT bill_no, strftime('%d-%m-%Y', bill_date) as billing_date,total_amount, total_tax,
        (total_amount - total_tax) AS rate_total
        FROM sale_bills
        {filter}
        ORDER BY bill_no
    ", conn))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                cmd.Parameters.AddWithValue("@fy", fy);

                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        bill_no = r["bill_no"],
                        billing_date = r["billing_date"],
                        total_amount = r["total_amount"],
                        gst_total = r["total_tax"],
                        rate_total = r["rate_total"]
                    }); ;
                }
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
        }

        // ================= DAY WISE =================
        public static async Task DayWise(HttpListenerContext context)
        {
            string from = context.Request.QueryString["from"];
            string to = context.Request.QueryString["to"];
            int fy = int.Parse(context.Request.QueryString["fy_id"]);

            var list = new List<object>();

            using (var conn = DbConfig.GetConnection())
            using (var cmd = new SQLiteCommand($@"
        SELECT date(bill_date) AS bill_date,
        SUM(total_amount), SUM(total_tax),
        SUM(total_amount - total_tax)
        FROM sale_bills
        {filter}
        GROUP BY date(bill_date)
        ORDER BY bill_date
    ", conn))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                cmd.Parameters.AddWithValue("@fy", fy);

                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        date = r[0],
                        total_sales = r[1],
                        total_gst = r[2],
                        net_amount = r[3]
                    });
                }
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
        }

        // ================= MONTH WISE =================
        public static async Task MonthWise(HttpListenerContext context)
        {
            string from = context.Request.QueryString["from"];
            string to = context.Request.QueryString["to"];
            int fy = int.Parse(context.Request.QueryString["fy_id"]);

            var list = new List<object>();

            using (var conn = DbConfig.GetConnection())
            using (var cmd = new SQLiteCommand($@"
        SELECT strftime('%m-%Y', bill_date),
        SUM(total_amount), SUM(total_tax),
        SUM(total_amount - total_tax)
        FROM sale_bills
        {filter}
        GROUP BY strftime('%Y-%m', bill_date)
        ORDER BY strftime('%Y-%m', bill_date)
    ", conn))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                cmd.Parameters.AddWithValue("@fy", fy);

                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new
                    {
                        month = r[0],
                        total_sales = r[1],
                        total_gst = r[2],
                        net_amount = r[3]
                    });
                }
            }

            await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok(list));
        }
        //printing
        public static async Task Print(HttpListenerContext context)
        {
            try
            {
                string type = context.Request.QueryString["type"];
                string from = context.Request.QueryString["from"];
                string to = context.Request.QueryString["to"];
                string paper = context.Request.QueryString["paper"] ?? "A4";
                int fy = int.Parse(context.Request.QueryString["fy_id"]);

                var rows = GetReportData(type, from, to, fy);

                string file = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    $"report_{DateTime.Now.Ticks}.html"
                );

                using (var sw = new StreamWriter(file))
                {
                    sw.WriteLine("<html><body>");
                    sw.WriteLine($"<h3>{type.ToUpper()} REPORT ({from} - {to})</h3>");
                    sw.WriteLine("<table border='1' cellspacing='0' cellpadding='5'>");

                    if (type == "bill")
                        sw.WriteLine("<tr><th>Bill</th><th>Total</th><th>GST</th><th>Net</th></tr>");

                    if (type == "day")
                        sw.WriteLine("<tr><th>Date</th><th>Total</th><th>GST</th><th>Net</th></tr>");

                    if (type == "month")
                        sw.WriteLine("<tr><th>Month</th><th>Total</th><th>GST</th><th>Net</th></tr>");

                    foreach (var r in rows)
                    {
                        if (type == "bill")
                            sw.WriteLine($"<tr><td>{r.bill_no}</td><td>{r.total_amount}</td><td>{r.gst_total}</td><td>{r.rate_total}</td></tr>");

                        if (type == "day")
                            sw.WriteLine($"<tr><td>{r.date}</td><td>{r.total_sales}</td><td>{r.total_gst}</td><td>{r.net_amount}</td></tr>");

                        if (type == "month")
                            sw.WriteLine($"<tr><td>{r.month}</td><td>{r.total_sales}</td><td>{r.total_gst}</td><td>{r.net_amount}</td></tr>");
                    }

                    sw.WriteLine("</table></body></html>");
                }

                // 🔥 open file in browser
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = file,
                    UseShellExecute = true
                });

                await HttpHelpers.WriteJsonAsync(context.Response, JsonResponse.Ok());
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("Print failed"), 500);
            }
        }
        //===================EXPORT CSV=============

        public static async Task ExportCSV(HttpListenerContext context)
        {
            try
            {
                string type = context.Request.QueryString["type"];
                string from = context.Request.QueryString["from"];
                string to = context.Request.QueryString["to"];
                int fy = int.Parse(context.Request.QueryString["fy_id"]);

                var rows = GetReportData(type, from, to, fy);

                string file = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    $"report_{DateTime.Now.Ticks}.csv"
                );

                using (var sw = new StreamWriter(file))
                {
                    if (type == "bill")
                        sw.WriteLine("BillNo,Total,GST,Net");

                    if (type == "day")
                        sw.WriteLine("Date,Total,GST,Net");

                    if (type == "month")
                        sw.WriteLine("Month,Total,GST,Net");

                    foreach (var r in rows)
                    {
                        if (type == "bill")
                            sw.WriteLine($"{r.bill_no},{r.total_amount},{r.gst_total},{r.rate_total}");

                        if (type == "day")
                            sw.WriteLine($"{r.date},{r.total_sales},{r.total_gst},{r.net_amount}");

                        if (type == "month")
                            sw.WriteLine($"{r.month},{r.total_sales},{r.total_gst},{r.net_amount}");
                    }
                }

                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Ok(new { path = file }));
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                await HttpHelpers.WriteJsonAsync(context.Response,
                    JsonResponse.Fail("CSV failed"), 500);
            }
        }

    }
}