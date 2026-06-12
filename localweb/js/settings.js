window.Settings = {

    init: async function () {

        console.log(
            "INIT: Settings"
        );

        this.applyPermissions();

        await this.loadGlobalSettings();

        await this.loadFirmSettings();

        btnSaveSettings.onclick =
            () => this.saveGlobalSettings();

        btnSaveFirmSettings.onclick =
            () => this.saveFirmSettings();
    },

    // =====================================================
    // PERMISSIONS
    // =====================================================

    applyPermissions: function () {

        const canGlobal =
            Core.hasPermission(
                "settings_edit"
            );

        const canFirm =
            Core.hasPermission(
                "firm_settings_edit"
            );

        const canProduct =
            Core.hasPermission(
                "product_settings_edit"
            );

        // ---------- Global ----------

        [
            txtAppName,
            ddlPrintType,
            chkAutoBackup,
            txtBackupPath,

            ddlReportPaper,
            ddlReportGrouping,
            chkReportLogo,
            chkReportFooter,
            chkExportExcel,
            chkExportPdf,

            chkReports,
            chkBillPdf,
            chkGst,
            chkLogs,
            txtRetentionDays,
            ddlStorePdf
        ]
            .forEach(x => {
                if (x)
                    x.disabled =
                        !canGlobal;
            });

        btnSaveSettings.disabled =
            !canGlobal;

        // ---------- Firm ----------

        [
            chkEnableBilling,
            chkEnableGst,
            chkEnableGstReports,

            ddlPricingMode,
            ddlCustomerMode,
            ddlInvoiceType,
            ddlDefaultPayment,

            chkRequireCustomer,
            chkRequirePhone,

            chkCash,
            chkUpi,
            chkCard,
            chkBankTransfer,
            chkCredit,

            chkInventory,
            chkAccounts,
            chkUserManagement,

            ddlBillingEditPolicy,
            ddlBillingDeletePolicy,
            ddlItemEditPolicy,
            ddlItemDeletePolicy,
            ddlMachineBinding,

            txtInvoicePrefix,
            txtInvoiceFooter,

            chkAllowNegativeStock
        ]
            .forEach(x => {
                if (x)
                    x.disabled =
                        !canFirm;
            });

        // ---------- Product ----------

        [
            chkShowCategories,
            chkShowBrands,
            chkShowModels,

            chkRequireHsn,
            chkRequireProductGst,
            chkAllowZeroRate,

            txtProductSearchLimit,

            ddlDiscountMethod,
            ddlPrintDiscountMode
        ]
            .forEach(x => {
                if (x)
                    x.disabled =
                        !canProduct;
            });

        btnSaveFirmSettings.disabled =
            !(
                canFirm ||
                canProduct
            );
    },

    // =====================================================
    // GLOBAL SETTINGS
    // =====================================================

    loadGlobalSettings: async function () {

        const res =
            await api.get(
                "/settings"
            );

        if (!res.success)
            return;

        const s = {};

        res.data.forEach(x => {

            s[
                x.setting_key
            ] =
                x.setting_value;
        });

        txtAppName.value =
            s.app_name || "";

        ddlPrintType.value =
            s.default_print_type || "POS";

        chkAutoBackup.checked =
            s.auto_backup_enabled === "1";

        txtBackupPath.value =
            s.backup_path || "";

        chkReports.checked =
            s.cleanup_reports_enabled === "1";

        chkBillPdf.checked =
            s.cleanup_billpdf_enabled === "1";

        chkGst.checked =
            s.cleanup_gst_exports_enabled === "1";

        chkLogs.checked =
            s.cleanup_logs_enabled === "1";

        txtRetentionDays.value =
            s.cleanup_days || 30;

        ddlStorePdf.value =
            s.store_bill_pdfs || 30;

        ddlReportPaper.value =
            s.report_default_paper || "POS";

        ddlReportGrouping.value =
            s.report_default_grouping || "date";

        chkReportLogo.checked =
            s.report_show_logo === "1";

        chkReportFooter.checked =
            s.report_show_footer === "1";

        chkExportExcel.checked =
            s.report_export_excel === "1";

        chkExportPdf.checked =
            s.report_export_pdf === "1";
    },

    saveGlobalSettings: async function () {

        const settings = [

            {
                setting_key: "app_name",
                setting_value:
                    txtAppName.value
            },

            {
                setting_key: "default_print_type",
                setting_value:
                    ddlPrintType.value
            },

            {
                setting_key: "auto_backup_enabled",
                setting_value:
                    chkAutoBackup.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "backup_path",
                setting_value:
                    txtBackupPath.value
            },

            {
                setting_key: "cleanup_reports_enabled",
                setting_value:
                    chkReports.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "cleanup_billpdf_enabled",
                setting_value:
                    chkBillPdf.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "cleanup_gst_exports_enabled",
                setting_value:
                    chkGst.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "cleanup_logs_enabled",
                setting_value:
                    chkLogs.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "cleanup_days",
                setting_value:
                    txtRetentionDays.value
            },

            {
                setting_key: "store_bill_pdfs",
                setting_value:
                    ddlStorePdf.value
            },

            {
                setting_key: "report_default_paper",
                setting_value:
                    ddlReportPaper.value
            },

            {
                setting_key: "report_default_grouping",
                setting_value:
                    ddlReportGrouping.value
            },

            {
                setting_key: "report_show_logo",
                setting_value:
                    chkReportLogo.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "report_show_footer",
                setting_value:
                    chkReportFooter.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "report_export_excel",
                setting_value:
                    chkExportExcel.checked
                        ? "1"
                        : "0"
            },

            {
                setting_key: "report_export_pdf",
                setting_value:
                    chkExportPdf.checked
                        ? "1"
                        : "0"
            }
        ];

        await api.post(
            "/settings/save",
            settings
        );

        alert(
            "Settings saved"
        );
    },

    // =====================================================
    // FIRM SETTINGS
    // =====================================================

    loadFirmSettings: async function () {

        const res =
            await api.get(
                `/settings/firm?firmId=${Core.activeFirmId}`
            );

        if (!res.success)
            return;

        const s = {};

        res.data.forEach(x => {

            s[
                x.setting_key
            ] =
                x.setting_value;
        });

        chkEnableBilling.checked =
            s.enable_billing === "1";

        chkEnableGst.checked =
            s.enable_gst === "1";

        chkEnableGstReports.checked =
            s.enable_gst_reports === "1";

        ddlPricingMode.value =
            s.pricing_mode || "inclusive";

        ddlCustomerMode.value =
            s.customer_mode || "gst";

        ddlInvoiceType.value =
            s.default_invoice_type || "retail";

        ddlDefaultPayment.value =
            s.default_payment_mode || "cash";

        ddlDiscountMethod.value =
            s.discount_method || "after_tax";

        ddlPrintDiscountMode.value =
            s.print_discount_mode || "show_when_available";

        chkRequireCustomer.checked =
            s.require_customer_name === "1";

        chkRequirePhone.checked =
            s.require_phone === "1";

        chkShowCategories.checked =
            s.show_categories === "1";

        chkShowBrands.checked =
            s.show_brands === "1";

        chkShowModels.checked =
            s.show_models === "1";

        chkRequireHsn.checked =
            s.require_hsn === "1";

        chkRequireProductGst.checked =
            s.require_gst === "1";

        chkAllowZeroRate.checked =
            s.allow_zero_rate === "1";

        txtProductSearchLimit.value =
            s.product_search_limit || 20;

        chkCash.checked =
            s.enable_cash === "1";

        chkUpi.checked =
            s.enable_upi === "1";

        chkCard.checked =
            s.enable_card === "1";

        chkBankTransfer.checked =
            s.enable_bank_transfer === "1";

        chkCredit.checked =
            s.enable_credit === "1";

        chkInventory.checked =
            s.enable_inventory === "1";

        chkAccounts.checked =
            s.enable_accounts === "1";

        chkUserManagement.checked =
            s.enable_user_management === "1";

        ddlBillingEditPolicy.value =
            s.billing_edit_policy || "admin";

        ddlBillingDeletePolicy.value =
            s.billing_delete_policy || "never";

        ddlItemEditPolicy.value =
            s.item_edit_policy || "admin";

        ddlItemDeletePolicy.value =
            s.item_delete_policy || "admin";

        ddlMachineBinding.value =
            s.machine_binding_mode || "none";

        txtInvoicePrefix.value =
            s.invoice_prefix || "";

        txtInvoiceFooter.value =
            s.invoice_footer || "";

        chkAllowNegativeStock.checked =
            s.allow_negative_stock === "1";
    },

    saveFirmSettings: async function () {

        const settings = [

            ["enable_billing", chkEnableBilling.checked],
            ["enable_gst", chkEnableGst.checked],
            ["enable_gst_reports", chkEnableGstReports.checked],

            ["pricing_mode", ddlPricingMode.value],
            ["customer_mode", ddlCustomerMode.value],
            ["default_invoice_type", ddlInvoiceType.value],
            ["default_payment_mode", ddlDefaultPayment.value],

            ["discount_method", ddlDiscountMethod.value],
            ["print_discount_mode", ddlPrintDiscountMode.value],

            ["require_customer_name", chkRequireCustomer.checked],
            ["require_phone", chkRequirePhone.checked],

            ["show_categories", chkShowCategories.checked],
            ["show_brands", chkShowBrands.checked],
            ["show_models", chkShowModels.checked],

            ["require_hsn", chkRequireHsn.checked],
            ["require_gst", chkRequireProductGst.checked],
            ["allow_zero_rate", chkAllowZeroRate.checked],

            ["product_search_limit", txtProductSearchLimit.value],

            ["enable_cash", chkCash.checked],
            ["enable_upi", chkUpi.checked],
            ["enable_card", chkCard.checked],
            ["enable_bank_transfer", chkBankTransfer.checked],
            ["enable_credit", chkCredit.checked],

            ["enable_inventory", chkInventory.checked],
            ["enable_accounts", chkAccounts.checked],
            ["enable_user_management", chkUserManagement.checked],

            ["billing_edit_policy", ddlBillingEditPolicy.value],
            ["billing_delete_policy", ddlBillingDeletePolicy.value],

            ["item_edit_policy", ddlItemEditPolicy.value],
            ["item_delete_policy", ddlItemDeletePolicy.value],

            ["machine_binding_mode", ddlMachineBinding.value],

            ["invoice_prefix", txtInvoicePrefix.value],
            ["invoice_footer", txtInvoiceFooter.value],

            ["allow_negative_stock", chkAllowNegativeStock.checked]
        ]
            .map(x => ({
                setting_key: x[0],
                setting_value:
                    typeof x[1] === "boolean"
                        ? (x[1] ? "1" : "0")
                        : x[1]
            }));
        const res = await api.post(
            `/settings/firm/save?firmId=${Core.activeFirmId}`,
            settings
        );

        if (!res.success) {
            alert(res.message);
            return;
        }

        await Core.loadFirmSettings();

        alert("Firm settings saved");
    }
};