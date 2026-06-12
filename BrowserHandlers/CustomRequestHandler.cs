using CefSharp;
using Swift_Bill.Services;
using System;
using System.Diagnostics;
using System.Web;

namespace Swift_Bill.BrowserHandlers
{
    public class CustomRequestHandler : CefSharp.Handler.RequestHandler
    {
        protected override bool OnBeforeBrowse(
            IWebBrowser chromiumWebBrowser,
            IBrowser browser,
            IFrame frame,
            IRequest request,
            bool userGesture,
            bool isRedirect)
        {
            var url = request.Url;

            try
            {
                // ================= BILL PRINT =================
                if (url.StartsWith("print://bill/"))
                {
                    var parts = url.Replace("print://bill/", "").Split('/');

                    int billId = int.Parse(parts[0]);
                    string mode = parts.Length > 1 ? parts[1] : "preview";

                    var file = ReceiptPrinter.Generate(billId, "POS");

                    if (mode == "print")
                        ReceiptPrinter.Print(file);
                    else
                        ReceiptPrinter.Preview(file);

                    return true;
                }

                // ================= REPORT PRINT =================
                if (url.StartsWith("print://reports"))
                {
                    var uri = new Uri(url.Replace("print://", "http://"));
                    var query = HttpUtility.ParseQueryString(uri.Query);

                    string type = query["type"];
                    string from = query["from"];
                    string to = query["to"];
                    string paper = query["paper"] ?? "POS";

                    var file = ReportsService.Generate(type, from, to, paper);

                    ReceiptPrinter.Preview(file);

                    return true;
                }

                // ================= OPEN FILE =================
                if (url.StartsWith("open://file"))
                {
                    var uri = new Uri(url.Replace("open://", "http://"));
                    var query = HttpUtility.ParseQueryString(uri.Query);

                    string path = query["path"];

                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = path,
                            UseShellExecute = true
                        });
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
                return true;
            }

            return base.OnBeforeBrowse(
                chromiumWebBrowser, browser, frame, request, userGesture, isRedirect);
        }
    }
}