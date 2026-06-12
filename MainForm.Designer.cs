
namespace Swift_Bill
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.radPanel1 = new Telerik.WinControls.UI.RadPanel();
            this.tnDevTools = new Telerik.WinControls.UI.RadButton();
            this.btnSelectFinancialYear = new Telerik.WinControls.UI.RadDropDownButton();
            this.sepFinYear = new Telerik.WinControls.UI.RadMenuSeparatorItem();
            this.dmnuFinYearsMore = new Telerik.WinControls.UI.RadMenuItem();
            this.radPanel2 = new Telerik.WinControls.UI.RadPanel();
            this.btnProducts = new Telerik.WinControls.UI.RadButton();
            this.btnReports = new Telerik.WinControls.UI.RadButton();
            this.btnUOMs = new Telerik.WinControls.UI.RadButton();
            this.btnCategories = new Telerik.WinControls.UI.RadButton();
            this.btnSettings = new Telerik.WinControls.UI.RadButton();
            this.btnTaxSlabs = new Telerik.WinControls.UI.RadButton();
            this.btnUsers = new Telerik.WinControls.UI.RadButton();
            this.btnSearchBillsFromHistory = new Telerik.WinControls.UI.RadButton();
            this.btnBilling = new Telerik.WinControls.UI.RadButton();
            this.radPanel3 = new Telerik.WinControls.UI.RadPanel();
            this.fluentDarkTheme1 = new Telerik.WinControls.Themes.FluentDarkTheme();
            this.crystalTheme1 = new Telerik.WinControls.Themes.CrystalTheme();
            this.radPanel5 = new Telerik.WinControls.UI.RadPanel();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).BeginInit();
            this.radPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tnDevTools)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSelectFinancialYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel2)).BeginInit();
            this.radPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUOMs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnTaxSlabs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearchBillsFromHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnBilling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radPanel1
            // 
            this.radPanel1.Controls.Add(this.tnDevTools);
            this.radPanel1.Controls.Add(this.btnSelectFinancialYear);
            this.radPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel1.Location = new System.Drawing.Point(0, 0);
            this.radPanel1.Name = "radPanel1";
            this.radPanel1.Size = new System.Drawing.Size(1036, 38);
            this.radPanel1.TabIndex = 0;
            this.radPanel1.ThemeName = "FluentDark";
            // 
            // tnDevTools
            // 
            this.tnDevTools.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tnDevTools.Location = new System.Drawing.Point(940, 8);
            this.tnDevTools.Name = "tnDevTools";
            this.tnDevTools.Size = new System.Drawing.Size(84, 24);
            this.tnDevTools.TabIndex = 1;
            this.tnDevTools.Text = "Dev Tools";
            this.tnDevTools.Click += new System.EventHandler(this.tnDevTools_Click);
            // 
            // btnSelectFinancialYear
            // 
            this.btnSelectFinancialYear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSelectFinancialYear.Items.AddRange(new Telerik.WinControls.RadItem[] {
            this.sepFinYear,
            this.dmnuFinYearsMore});
            this.btnSelectFinancialYear.Location = new System.Drawing.Point(410, 4);
            this.btnSelectFinancialYear.Name = "btnSelectFinancialYear";
            this.btnSelectFinancialYear.Size = new System.Drawing.Size(179, 31);
            this.btnSelectFinancialYear.TabIndex = 0;
            this.btnSelectFinancialYear.Text = "Financial Year ";
            this.btnSelectFinancialYear.ThemeName = "FluentDark";
            ((Telerik.WinControls.UI.RadDropDownButtonElement)(this.btnSelectFinancialYear.GetChildAt(0))).Text = "Financial Year ";
            ((Telerik.WinControls.UI.RadDropDownButtonElement)(this.btnSelectFinancialYear.GetChildAt(0))).BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            ((Telerik.WinControls.UI.RadDropDownButtonElement)(this.btnSelectFinancialYear.GetChildAt(0))).CanFocus = true;
            // 
            // sepFinYear
            // 
            this.sepFinYear.Name = "sepFinYear";
            this.sepFinYear.Text = "Financial Year Separate";
            this.sepFinYear.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dmnuFinYearsMore
            // 
            this.dmnuFinYearsMore.Name = "dmnuFinYearsMore";
            this.dmnuFinYearsMore.Text = "More...";
            this.dmnuFinYearsMore.Click += new System.EventHandler(this.dmnuFinYearsMore_Click);
            // 
            // radPanel2
            // 
            this.radPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.radPanel2.AutoScroll = true;
            this.radPanel2.Controls.Add(this.btnProducts);
            this.radPanel2.Controls.Add(this.btnReports);
            this.radPanel2.Controls.Add(this.btnUOMs);
            this.radPanel2.Controls.Add(this.btnCategories);
            this.radPanel2.Controls.Add(this.btnSettings);
            this.radPanel2.Controls.Add(this.btnTaxSlabs);
            this.radPanel2.Controls.Add(this.btnUsers);
            this.radPanel2.Controls.Add(this.btnSearchBillsFromHistory);
            this.radPanel2.Controls.Add(this.btnBilling);
            this.radPanel2.Location = new System.Drawing.Point(0, 38);
            this.radPanel2.Name = "radPanel2";
            this.radPanel2.Size = new System.Drawing.Size(177, 758);
            this.radPanel2.TabIndex = 1;
            this.radPanel2.ThemeName = "FluentDark";
            this.radPanel2.Visible = false;
            // 
            // btnProducts
            // 
            this.btnProducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProducts.Location = new System.Drawing.Point(12, 423);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(145, 67);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "Productz";
            this.btnProducts.ThemeName = "FluentDark";
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnReports
            // 
            this.btnReports.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReports.Location = new System.Drawing.Point(12, 245);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(145, 67);
            this.btnReports.TabIndex = 2;
            this.btnReports.Text = "Reports";
            this.btnReports.ThemeName = "FluentDark";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnUOMs
            // 
            this.btnUOMs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUOMs.Location = new System.Drawing.Point(88, 507);
            this.btnUOMs.Name = "btnUOMs";
            this.btnUOMs.Size = new System.Drawing.Size(69, 55);
            this.btnUOMs.TabIndex = 4;
            this.btnUOMs.Text = "UOMs";
            this.btnUOMs.ThemeName = "FluentDark";
            this.btnUOMs.Click += new System.EventHandler(this.btnUOMs_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCategories.Location = new System.Drawing.Point(12, 334);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(145, 67);
            this.btnCategories.TabIndex = 1;
            this.btnCategories.Text = "Categories";
            this.btnCategories.ThemeName = "FluentDark";
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.Location = new System.Drawing.Point(88, 568);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(69, 55);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "Settings";
            this.btnSettings.ThemeName = "FluentDark";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnTaxSlabs
            // 
            this.btnTaxSlabs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTaxSlabs.Location = new System.Drawing.Point(12, 507);
            this.btnTaxSlabs.Name = "btnTaxSlabs";
            this.btnTaxSlabs.Size = new System.Drawing.Size(69, 55);
            this.btnTaxSlabs.TabIndex = 3;
            this.btnTaxSlabs.Text = "Tax Slabs";
            this.btnTaxSlabs.ThemeName = "FluentDark";
            this.btnTaxSlabs.Click += new System.EventHandler(this.btnTaxSlabs_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUsers.Location = new System.Drawing.Point(12, 568);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(69, 55);
            this.btnUsers.TabIndex = 5;
            this.btnUsers.Text = "Users";
            this.btnUsers.ThemeName = "FluentDark";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnSearchBillsFromHistory
            // 
            this.btnSearchBillsFromHistory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchBillsFromHistory.Location = new System.Drawing.Point(12, 156);
            this.btnSearchBillsFromHistory.Name = "btnSearchBillsFromHistory";
            this.btnSearchBillsFromHistory.Size = new System.Drawing.Size(145, 67);
            this.btnSearchBillsFromHistory.TabIndex = 1;
            this.btnSearchBillsFromHistory.Text = "Search Bills";
            this.btnSearchBillsFromHistory.ThemeName = "FluentDark";
            this.btnSearchBillsFromHistory.Click += new System.EventHandler(this.btnSearchBillsFromHistory_Click);
            // 
            // btnBilling
            // 
            this.btnBilling.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBilling.Location = new System.Drawing.Point(12, 20);
            this.btnBilling.Name = "btnBilling";
            this.btnBilling.Size = new System.Drawing.Size(145, 114);
            this.btnBilling.TabIndex = 0;
            this.btnBilling.Text = "Billing";
            this.btnBilling.ThemeName = "FluentDark";
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);
            // 
            // radPanel3
            // 
            this.radPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radPanel3.AutoScroll = true;
            this.radPanel3.Location = new System.Drawing.Point(1011, 38);
            this.radPanel3.Name = "radPanel3";
            this.radPanel3.Size = new System.Drawing.Size(0, 701);
            this.radPanel3.TabIndex = 2;
            this.radPanel3.ThemeName = "FluentDark";
            // 
            // radPanel5
            // 
            this.radPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radPanel5.Location = new System.Drawing.Point(0, 38);
            this.radPanel5.Name = "radPanel5";
            this.radPanel5.Size = new System.Drawing.Size(1051, 701);
            this.radPanel5.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1036, 739);
            this.Controls.Add(this.radPanel5);
            this.Controls.Add(this.radPanel3);
            this.Controls.Add(this.radPanel2);
            this.Controls.Add(this.radPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IconScaling = Telerik.WinControls.Enumerations.ImageScaling.None;
            this.Name = "MainForm";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Swift Bill";
            this.ThemeName = "FluentDark";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).EndInit();
            this.radPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tnDevTools)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSelectFinancialYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel2)).EndInit();
            this.radPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUOMs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSettings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnTaxSlabs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearchBillsFromHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnBilling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Telerik.WinControls.UI.RadDropDownButton btnSelectFinancialYear;
        private Telerik.WinControls.UI.RadMenuSeparatorItem sepFinYear;
        private Telerik.WinControls.UI.RadMenuItem dmnuFinYearsMore;
        private Telerik.WinControls.UI.RadPanel radPanel2;
        private Telerik.WinControls.UI.RadButton btnSearchBillsFromHistory;
        private Telerik.WinControls.UI.RadButton btnBilling;
        private Telerik.WinControls.UI.RadPanel radPanel3;
        private Telerik.WinControls.Themes.FluentDarkTheme fluentDarkTheme1;
        private Telerik.WinControls.Themes.CrystalTheme crystalTheme1;
        private CefSharp.WinForms.ChromiumWebBrowser browser;
        private Telerik.WinControls.UI.RadButton btnReports;
        private Telerik.WinControls.UI.RadButton btnTaxSlabs;
        private Telerik.WinControls.UI.RadButton btnProducts;
        private Telerik.WinControls.UI.RadButton btnCategories;
        private Telerik.WinControls.UI.RadPanel radPanel5;
        private Telerik.WinControls.UI.RadButton btnSettings;
        private Telerik.WinControls.UI.RadButton btnUsers;
        private Telerik.WinControls.UI.RadButton btnUOMs;
        private Telerik.WinControls.UI.RadButton tnDevTools;
    }
}