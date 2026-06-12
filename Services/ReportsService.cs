using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using Swift_Bill.Data;
using Swift_Bill.Printing;
namespace Swift_Bill.Services
{
    public static class ReportsService
    {
        public static string Generate(string type, string from, string to, string paper)
        {
            var rows = new List<string[]>();
            string title = "";

            using (var conn = DbConfig.GetConnection())
            {
                SQLiteCommand cmd = null;

                if (type == "bill")
                {
                    title = $"Bill-wise Report {from} to {to}";
                    rows.Add(new[] { "Bill No", "Date", "Total", "GST", "Rate Total" });

                    cmd = new SQLiteCommand(@"
                        SELECT bill_no, strftime('%d-%m-%Y', bill_date) as bill_date, round(total_amount,2), round(total_tax,2),
                        round((total_amount - total_tax),2)
                        FROM sale_bills
                        WHERE date(bill_date) BETWEEN date(@f) AND date(@t)
                    ", conn);
                    cmd.Parameters.AddWithValue("@f", from);
                    cmd.Parameters.AddWithValue("@t", to);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        rows.Add(new[]
                        {
                        r[0].ToString(),
                        r[1].ToString(),
                        r[2].ToString(),
                        r[3].ToString(),
                        r[4].ToString(),
                    });
                    }
                }

                if (type == "day")
                {
                    title = $"Day-wise Report {from} to {to}";
                    rows.Add(new[] { "Date", "Total", "GST", "Net" });

                    cmd = new SQLiteCommand(@"
                        SELECT date(bill_date), ROUND(SUM(total_amount),2),
                        ROUND(SUM(total_tax),2), round(SUM(total_amount - total_tax),2)
                        FROM sale_bills
                        WHERE date(bill_date) BETWEEN date(@f) AND date(@t)
                        GROUP BY date(bill_date)
                    ", conn);
                    cmd.Parameters.AddWithValue("@f", from);
                    cmd.Parameters.AddWithValue("@t", to);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        rows.Add(new[]
                        {
                        r[0].ToString(),
                        r[1].ToString(),
                        r[2].ToString(),
                        r[3].ToString(),
                        
                    });
                    }
                }

                if (type == "month")
                {
                    title = $"Month-wise Report {from} to {to}";
                    rows.Add(new[] { "Month", "Total", "GST", "Net" });

                    cmd = new SQLiteCommand(@"
                        SELECT strftime('%m-%Y', bill_date),
                        round(SUM(total_amount),2), round(SUM(total_tax),2),
                        SUM(total_amount - total_tax)
                        FROM sale_bills
                        WHERE date(bill_date) BETWEEN date(@f) AND date(@t)
                        GROUP BY strftime('%m-%Y', bill_date)
                    ", conn);
                    cmd.Parameters.AddWithValue("@f", from);
                    cmd.Parameters.AddWithValue("@t", to);

                    var r = cmd.ExecuteReader();

                    while (r.Read())
                    {
                        rows.Add(new[]
                        {
                        r[0].ToString(),
                        r[1].ToString(),
                        r[2].ToString(),
                        r[3].ToString(),
                        
                    });
                    }
                }

                
            }

            return ReportsPrinter.Generate(title, rows, paper);
        }
    }
}