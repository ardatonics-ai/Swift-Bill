using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Swift_Bill.Api.Handlers;

namespace Swift_Bill.Api
{
    public class ApiServer
    {
        private readonly HttpListener _listener;
        private readonly Dictionary<string, RouteHandler> _routes;
        private CancellationTokenSource _cts;

        public ApiServer(string url = "http://localhost:5000/")
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add(url);

            _routes = new Dictionary<string, RouteHandler>(StringComparer.OrdinalIgnoreCase)
            {
                // ================= CATEGORIES =================
                { "GET:/categories", CategoryHandler.GetAll },
                { "POST:/categories/add", CategoryHandler.Add },
                { "POST:/categories/update", CategoryHandler.Update },
                { "DELETE:/categories/delete", CategoryHandler.Delete },

                // ================= PRODUCTS =================
                { "GET:/products", ProductHandler.GetAll },
                { "GET:/products/search", ProductHandler.Search },
                { "POST:/products/add", ProductHandler.Add },
                { "POST:/products/update", ProductHandler.Update },
                { "DELETE:/products/delete", ProductHandler.Delete },
                { "POST:/products/deactivate", ProductHandler.Deactivate },

                { "POST:/products/restore", ProductHandler.Restore },

                // ================= TAXES =================
                { "GET:/taxes", TaxHandler.GetAll },
                { "POST:/taxes/add", TaxHandler.Add },
                { "POST:/taxes/update", TaxHandler.Update },
                { "DELETE:/taxes/delete", TaxHandler.Delete },

                // ================= UOMS =================
                { "GET:/uoms", UomHandler.GetAll },
                { "POST:/uoms/add", UomHandler.Add },
                { "POST:/uoms/update", UomHandler.Update },
                { "DELETE:/uoms/delete", UomHandler.Delete },

                // ================= FINANCIAL YEARS =================
                { "GET:/financial-years/recent", FinancialYearHandler.GetRecent },
                { "GET:/financial-years/active", FinancialYearHandler.GetActive },
                { "GET:/financial-years/all", FinancialYearHandler.GetAll },

                { "POST:/financial-years/add", FinancialYearHandler.Add },
                { "POST:/financial-years/set-active", FinancialYearHandler.SetActive },

                { "DELETE:/financial-years/delete-bills", FinancialYearHandler.DeleteBills },
                { "DELETE:/financial-years/delete-full", FinancialYearHandler.DeleteFull },

                // ================= SETTINGS =================
                { "GET:/settings", SettingsHandler.GetAll },
                { "POST:/settings/save", SettingsHandler.Save },
                { "GET:/settings/firm", SettingsHandler.GetFirmSettings },
                { "POST:/settings/firm/save", SettingsHandler.SaveFirmSettings },
                { "GET:/settings/grouped", SettingsHandler.GetGrouped },
                // ================= REPORTS =================
                { "GET:/reports/bill" , ReportsHandler.BillWise },
                { "GET:/reports/day" , ReportsHandler.DayWise },
                { "GET:/reports/month" , ReportsHandler.MonthWise },

                { "GET:/reports/print", ReportsHandler.Print },
                { "GET:/reports/csv", ReportsHandler.ExportCSV },

            //{ "GET:/products/debug", ProductHandler.DebugQuery },

            //================== BILILNG ==================
           
                { "GET:/billing/next-bill", BillingHandler.GetNextBill },

                { "POST:/billing/save", BillingHandler.Save },

                { "POST:/billing/update", BillingHandler.Update },

                { "POST:/billing/delete", BillingHandler.Delete },

                { "GET:/billing/get", BillingHandler.GetBill },

                { "GET:/billing/find", BillingHandler.FindBill },
                // ================= BILL SEARCH =================

                { "GET:/bills/search", BillSearchHandler.Search },

                { "GET:/billing/search", BillingHandler.QuickSearchBills }, //for quicksearch

                { "GET:/bills/items", BillSearchHandler.GetItems },

                { "POST:/bills/update-item", BillSearchHandler.UpdateItem },

                { "DELETE:/bills/delete-item", BillSearchHandler.DeleteItem },

                { "DELETE:/bills/delete-bill", BillSearchHandler.DeleteBill },

                { "POST:/bills/restore", BillSearchHandler.RestoreBill },

                { "GET:/bills/tax-breakup", BillSearchHandler.GetTaxBreakup },

                { "GET:/bills/get-full", BillSearchHandler.GetFull },

                { "POST:/bills/update-full", BillSearchHandler.UpdateFull },

                { "DELETE:/bills/delete-permanent", BillSearchHandler.DeleteBillPermanent },
                //=============== user mgmt ==================
                { "POST:/users/login", UserHandler.Login },
                { "POST:/users/change-password", UserHandler.ChangePassword },
                { "GET:/users", UserHandler.GetAll },
                { "POST:/users/add", UserHandler.Add },
                { "POST:/users/update", UserHandler.Update },
                { "DELETE:/users/delete", UserHandler.Delete },
                { "GET:/users/firms", UserHandler.GetUserFirms },
                { "GET:/users/session", UserHandler.GetSession },

                //===========firms routes ======================
                { "GET:/firms", FirmHandler.GetAll },
                { "GET:/firms/get", FirmHandler.Get },

                { "POST:/firms/add", FirmHandler.Add },
                { "POST:/firms/update", FirmHandler.Update },

                { "DELETE:/firms/delete", FirmHandler.Delete },
                { "GET:/firms/active", FirmHandler.GetActive },

                //============brands=============================
                { "GET:/brands", BrandHandler.GetAll },
                { "POST:/brands/add", BrandHandler.Add },
                { "DELETE:/brands/delete", BrandHandler.Delete },
                { "POST:/brands/update", BrandHandler.Update },

                //==========product models=======================
                { "GET:/product-models", ProductModelHandler.GetAll },
                { "POST:/product-models/add", ProductModelHandler.Add },
                { "POST:/product-models/update", ProductModelHandler.Update },
                { "DELETE:/product-models/delete", ProductModelHandler.Delete },

                //============PERMISSIONS========================
                { "GET:/permissions/current", PermissionHandler.GetCurrentUserPermissions },

                //===========Security============================
                { "GET:/security/roles", SecurityHandler.GetRoles },
                { "POST:/security/roles/add", SecurityHandler.AddRole },
                { "POST:/security/roles/update", SecurityHandler.UpdateRole },
                { "DELETE:/security/roles/delete", SecurityHandler.DeleteRole },

                { "GET:/security/permissions",SecurityHandler.GetPermissions },
                { "GET:/security/rolepermissions",SecurityHandler.GetRolePermissions },
                { "POST:/security/rolepermissions/save",SecurityHandler.SaveRolePermissions },

                { "GET:/security/users", SecurityHandler.GetUsers },
                { "GET:/security/userroles", SecurityHandler.GetUserRoles },
                { "POST:/security/userroles/save", SecurityHandler.SaveUserRole },
                { "DELETE:/security/userroles/delete", SecurityHandler.DeleteUserRole },

                //===========================REPORTS=============
                //{ "GET:/reports/sales", ReportsHandler.GetSalesRegister },
                //{ "GET:/reports/gst", ReportsHandler.GetGstSummary },
                //{ "GET:/reports/payments", ReportsHandler.GetPaymentSummary },
                //{ "GET:/reports/deleted", ReportsHandler.GetDeletedBills },
                //{ "GET:/reports/activity", ReportsHandler.GetUserActivity },

                //{ "GET:/security/userroles", SecurityHandler.GetUserRoles },
                //{ "POST:/security/userroles/save", SecurityHandler.SaveUserRoleAssignments },
        };
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            _listener.Start();

            Task.Run(() => Listen(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
            _listener.Stop();
        }

        private async Task Listen(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => Process(context));
                }
                catch { }
            }
        }

        private async Task Process(HttpListenerContext context)
        {
            try
            {
                HttpHelpers.AddCorsHeaders(context.Response);

                // Handle preflight (CORS)
                if (context.Request.HttpMethod == "OPTIONS")
                {
                    context.Response.StatusCode = 204;
                    context.Response.Close();
                    return;
                }

                string path = context.Request.Url.AbsolutePath
     .TrimEnd('/')
     .ToLowerInvariant();

                string key = $"{context.Request.HttpMethod}:{path}";

                if (_routes.TryGetValue(key, out var handler))
                {
                    await handler(context);
                }
                else
                {
                    await HttpHelpers.WriteJsonAsync(
                        context.Response,
                        JsonResponse.Fail("Route not found"),
                        404
                    );
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);

                await HttpHelpers.WriteJsonAsync(
                    context.Response,
                    JsonResponse.Fail("Server error"),
                    500
                );
            }
        }
    }
}