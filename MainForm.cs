using CefSharp;
using System.Net;
using Swift_Bill.BrowserHandlers;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;

using System.IO;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Swift_Bill.Services;

namespace Swift_Bill
{
    public partial class MainForm : Telerik.WinControls.UI.RadForm
    {
        private Swift_Bill.Api.ApiServer _apiServer;

        public MainForm()
        {
            InitializeComponent();

           
            InitializeCef();
            InitializeBrowser();
            StartApiServer();
            
        }
        private void StartApiServer()
        {
            _apiServer = new Swift_Bill.Api.ApiServer("http://localhost:5000/");
            _apiServer.Start();
        }
        private void InitializeCef()
        {
            var settings = new CefSettings();

            settings.CachePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SwiftBillCache"
            );

            settings.CefCommandLineArgs.Add("disable-gpu", "1"); // stability
            settings.CefCommandLineArgs.Add("disable-web-security", "1"); // allow local fetch

            Cef.Initialize(settings);
        }
        private void InitializeBrowser()
        {
            string indexPath = Path.Combine(
                Application.StartupPath,
                "localweb",
                "html",
                "index.html"
            );


            browser = new ChromiumWebBrowser(indexPath)
            {
                Dock = DockStyle.Fill,
                
            };

            //this.Controls.Add(browser);

            radPanel5.Controls.Add(browser);
            
            browser.RequestHandler = new CustomRequestHandler();
            
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadFinancialYears();
        }
        private async Task LoadFinancialYears()
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    // ================= API CALL =================
                    var response = await client.GetAsync(
                        "http://localhost:5000/financial-years/recent"
                    );

                    var json =
                        await response.Content.ReadAsStringAsync();

                    // ================= DEBUG BACKEND ERRORS =================
                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            $"API Error:\n\n{json}",
                            "Financial Years",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        return;
                    }

                    // ================= PARSE =================
                    dynamic result =
                        Newtonsoft.Json.JsonConvert.DeserializeObject(json);

                    if (result?.data == null)
                        return;

                    // ================= CLEAR OLD FY ITEMS =================
                    for (int i = btnSelectFinancialYear.Items.Count - 1; i >= 0; i--)
                    {
                        var item = btnSelectFinancialYear.Items[i];

                        if (!(item is Telerik.WinControls.UI.RadMenuSeparatorItem)
                            && item != dmnuFinYearsMore)
                        {
                            btnSelectFinancialYear.Items.RemoveAt(i);
                        }
                    }

                    int index = 0;

                    // ================= BUILD MENU =================
                    foreach (var fy in result.data)
                    {
                        string description =
                            fy.description?.ToString() ?? "";

                        bool isActive = false;

                        try
                        {
                            isActive =
                                Convert.ToBoolean(fy.is_active);
                        }
                        catch
                        {
                            // safe fallback
                            isActive =
                                fy.is_active == 1;
                        }

                        int id =
                            Convert.ToInt32(fy.id);

                        var item =
                            new Telerik.WinControls.UI.RadMenuItem(description);

                        // ================= ACTIVE COLOR =================
                        if (isActive)
                        {
                            item.ForeColor =
                                System.Drawing.Color.LimeGreen;
                        }

                        // ================= CLICK =================
                        item.Click += async (s, e) =>
                        {
                            try
                            {
                                using (var http =
                                    new System.Net.Http.HttpClient())
                                {
                                    var setResponse =
                                        await http.PostAsync(
                                            $"http://localhost:5000/financial-years/set-active?id={id}",
                                            null
                                        );

                                    var setJson =
                                        await setResponse.Content.ReadAsStringAsync();

                                    if (!setResponse.IsSuccessStatusCode)
                                    {
                                        MessageBox.Show(
                                            setJson,
                                            "Set Active FY Failed",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error
                                        );

                                        return;
                                    }
                                }

                                // refresh menu
                                await LoadFinancialYears();
                            }
                            catch (Exception ex2)
                            {
                                MessageBox.Show(
                                    ex2.ToString(),
                                    "Set Active Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                        };

                        btnSelectFinancialYear.Items.Insert(index, item);

                        index++;
                    }

                    // ================= SEPARATOR =================
                    if (!btnSelectFinancialYear.Items.Contains(sepFinYear))
                    {
                        btnSelectFinancialYear.Items.Insert(index, sepFinYear);
                    }

                    // ================= MORE OPTION =================
                    if (!btnSelectFinancialYear.Items.Contains(dmnuFinYearsMore))
                    {
                        btnSelectFinancialYear.Items.Add(dmnuFinYearsMore);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Load Financial Years Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnCategories_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('masters/categories.html')");


        }

       

        protected override  void OnFormClosing( FormClosingEventArgs e)
        {
            _apiServer?.Stop();

            if (browser != null)
            {
                browser.Dispose();
            }

            Cef.Shutdown();
            base.OnFormClosing(e);
        }

        private void dmnuFinYearsMore_Click(object sender, EventArgs e)
        {
            //browser.ExecuteScriptAsync("loadPage('html/settings/financial_years.html')");
            browser.ExecuteScriptAsync("loadPage('settings/financial_years.html')");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('masters/products.html')");
        }

        private void btnTaxSlabs_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('masters/taxes.html')");
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('billing/billing_form.html')");
        }

        private void tnDevTools_Click(object sender, EventArgs e)
        {
            browser.ShowDevTools();
        }

        private void btnSearchBillsFromHistory_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('billing/bill_search.html')");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('settings/settings.html')");

        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('reports/reports.html')");
        }

        private void btnUOMs_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('masters/uoms.html')");
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            browser.ExecuteScriptAsync("loadPage('users/users.html')");
        }

        private void radToggleSwitch1_ValueChanged(object sender, EventArgs e)
        {
      
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            if (radPanel2.Visible == true) radPanel2.Visible = false; else radPanel2.Visible = true;
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            if (radPanel3.Visible == true) radPanel3.Visible = false; else radPanel3.Visible = true;
        }

       
    }
}
