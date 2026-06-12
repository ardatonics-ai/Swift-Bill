window.Billing = {

    // =====================================
    // STATE
    // =====================================

    settings: {},

    currentBillId: 0,

    mode: "NEW",

    billItems: [],

    quickSearchTimer: null,

    productSearchTimer: null,

    // =====================================
    // INIT
    // =====================================

    async init() {

        try {

            Billing.settings =
                Core.firmSettings || {};

            Billing.applyPermissions();

            Billing.applySettings();

            Billing.wireEvents();

            Billing.setToday();

            await Billing.loadNextBill();

            Billing.newBill(false);

            Billing.setStatus(
                "Ready");

        }
        catch (ex) {

            console.error(ex);

            Core.showError(
                ex.message || ex);
        }
    },

    // =====================================
    // SETTINGS
    // =====================================

    applySettings() {

        const s =
            Billing.settings;

        // -------------------------
        // Billing Enabled
        // -------------------------

        if (
            s.enable_billing === "0") {
            Core.showError(
                "Billing disabled for current firm");

            Billing.disableScreen();

            return;
        }

        // -------------------------
        // Category
        // -------------------------

        if (
            s.show_categories === "0") {
            const el =
                document
                    .getElementById(
                        "cmbCategoryFilter");

            if (el)
                el.closest(".col-md-2")
                    ?.classList.add(
                        "d-none");
        }

        // -------------------------
        // Brand
        // -------------------------

        if (
            s.show_brands === "0") {
            const el =
                document
                    .getElementById(
                        "cmbBrandFilter");

            if (el)
                el.closest(".col-md-2")
                    ?.classList.add(
                        "d-none");
        }

        // -------------------------
        // Model
        // -------------------------

        if (
            s.show_models === "0") {
            const el =
                document
                    .getElementById(
                        "cmbModelFilter");

            if (el)
                el.closest(".col-md-2")
                    ?.classList.add(
                        "d-none");
        }

        Billing.buildPaymentModes();

        Billing.applyDiscountMode();
    },

    // =====================================
    // PERMISSIONS
    // =====================================

    applyPermissions() {

        Billing.toggleButton(
            "btnNew",
            Core.hasPermission(
                "billing_create"));

        Billing.toggleButton(
            "btnSave",
            Core.hasPermission(
                "billing_create"));

        Billing.toggleButton(
            "btnUpdate",
            Core.hasPermission(
                "billing_edit"));

        Billing.toggleButton(
            "btnDelete",
            Core.hasPermission(
                "billing_delete"));

        Billing.toggleButton(
            "btnPrint",
            Core.hasPermission(
                "billing_print"));

        const quickSearch =
            document.getElementById(
                "quickBillSearch");

        if (
            quickSearch &&
            !Core.hasPermission(
                "billing_search")) {
            quickSearch.disabled =
                true;
        }
    },

    // =====================================
    // BUTTON VISIBILITY
    // =====================================

    toggleButton(
        id,
        visible) {
        const btn =
            document.getElementById(
                id);

        if (!btn)
            return;

        if (visible) {
            btn.classList.remove(
                "d-none");
        }
        else {
            btn.classList.add(
                "d-none");
        }
    },

    // =====================================
    // PAYMENT MODES
    // =====================================

    buildPaymentModes() {

        const cmb =
            document.getElementById(
                "cmbPaymentMode");

        if (!cmb)
            return;

        cmb.innerHTML = "";

        const add =
            (text, enabled) => {

                if (
                    enabled !== "1")
                    return;

                const option =
                    document.createElement(
                        "option");

                option.value =
                    text;

                option.textContent =
                    text;

                cmb.appendChild(
                    option);
            };

        add(
            "Cash",
            Billing.settings.enable_cash);

        add(
            "UPI",
            Billing.settings.enable_upi);

        add(
            "Card",
            Billing.settings.enable_card);

        add(
            "Bank Transfer",
            Billing.settings.enable_bank_transfer);

        add(
            "Credit",
            Billing.settings.enable_credit);

        const defaultMode =
            Billing.settings
                .default_payment_mode;

        if (defaultMode) {
            cmb.value =
                defaultMode;
        }
    },

    // =====================================
    // DISCOUNT MODE
    // =====================================

    applyDiscountMode() {

        const cmb =
            document.getElementById(
                "cmbDiscountType");

        if (!cmb)
            return;

        const mode =
            Billing.settings
                .discount_value_type
            || "both";

        if (
            mode === "amount") {
            cmb.innerHTML = `
                <option value="amount">
                    Amount
                </option>
            `;
        }
        else if (
            mode === "percentage") {
            cmb.innerHTML = `
                <option value="percent">
                    Percentage
                </option>
            `;
        }
        else {
            cmb.innerHTML = `
                <option value="amount">
                    Amount
                </option>

                <option value="percent">
                    Percentage
                </option>
            `;
        }
    },

    // =====================================
    // NEW BILL
    // =====================================

    async newBill(
        loadNext = true) {
        Billing.mode =
            "NEW";

        Billing.currentBillId =
            0;

        Billing.billItems =
            [];

        document.getElementById(
            "hdnBillId").value =
            "0";

        if (loadNext) {
            await Billing.loadNextBill();
        }

        document.getElementById(
            "txtCustomerName").value =
            "";

        document.getElementById(
            "txtPhone").value =
            "";

        document.getElementById(
            "txtDiscount").value =
            "0";

        document.getElementById(
            "txtDiscountAmount").value =
            "0.00";

        document.getElementById(
            "txtRemarks").value =
            "";

        document.getElementById(
            "txtExternalReference").value =
            "";

        document.getElementById(
            "txtPaymentReference").value =
            "";

        document.getElementById(
            "txtPaymentLink").value =
            "";

        document.getElementById(
            "txtPaymentStatus").value =
            "Pending";

        document.getElementById(
            "tblItemsBody").innerHTML =
            "";

        Billing.clearProductEntry();

        Billing.calculateTotals();

        Billing.setMode(
            "New Bill");

        Billing.focusProductSearch();
    },

    // =====================================
    // LOAD NEXT BILL
    // =====================================

    async loadNextBill() {

        const result =
            await api.get(
                `/billing/next-bill?fy_id=${Core.activeFYId}&firm_id=${Core.activeFirmId}`);

        if (
            result &&
            result.success) {
            document.getElementById(
                "txtBillNo").value =
                result.data.bill_no;
        }
    },

    // =====================================
    // DATE
    // =====================================

    setToday() {

        const today =
            new Date()
                .toISOString()
                .split("T")[0];

        const txt =
            document.getElementById(
                "txtBillDate");

        if (txt) {
            txt.value =
                today;
        }
    }
};
Object.assign(Billing, {

    // =====================================
    // EVENTS
    // =====================================

    wireEvents() {

        // Toolbar

        document
            .getElementById("btnNew")
            ?.addEventListener(
                "click",
                () => Billing.newBill());

        document
            .getElementById("btnSave")
            ?.addEventListener(
                "click",
                () => Billing.saveBill());

        document
            .getElementById("btnUpdate")
            ?.addEventListener(
                "click",
                () => Billing.updateBill());

        document
            .getElementById("btnDelete")
            ?.addEventListener(
                "click",
                () => Billing.deleteBill());

        document
            .getElementById("btnPrint")
            ?.addEventListener(
                "click",
                () => Billing.printBill());

        // Bill Search

        document
            .getElementById("quickBillSearch")
            ?.addEventListener(
                "keyup",
                Billing.quickBillSearch);

        // Product Search

        document
            .getElementById("txtProductSearch")
            ?.addEventListener(
                "keyup",
                Billing.productSearch);

        // Product Filters

        document
            .getElementById("cmbCategoryFilter")
            ?.addEventListener(
                "change",
                Billing.refreshProductSearch);

        document
            .getElementById("cmbBrandFilter")
            ?.addEventListener(
                "change",
                Billing.refreshProductSearch);

        document
            .getElementById("cmbModelFilter")
            ?.addEventListener(
                "change",
                Billing.refreshProductSearch);

        // Product Entry

        document
            .getElementById("txtQty")
            ?.addEventListener(
                "input",
                Billing.calculateLineTotal);

        document
            .getElementById("txtRate")
            ?.addEventListener(
                "input",
                Billing.calculateLineTotal);

        document
            .getElementById("btnAddItem")
            ?.addEventListener(
                "click",
                Billing.addItem);

        // Discount

        document
            .getElementById("txtDiscount")
            ?.addEventListener(
                "input",
                Billing.calculateTotals);

        document
            .getElementById("cmbDiscountType")
            ?.addEventListener(
                "change",
                Billing.calculateTotals);

        Billing.wireKeyboardShortcuts();
    },

    // =====================================
    // KEYBOARD SHORTCUTS
    // =====================================

    wireKeyboardShortcuts() {

        document.addEventListener(
            "keydown",
            async function (e) {

                if (e.key === "F2") {

                    e.preventDefault();

                    await Billing.newBill();
                }

                if (e.key === "F3") {

                    e.preventDefault();

                    Billing.saveBill();
                }

                if (e.key === "F8") {

                    e.preventDefault();

                    Billing.printBill();
                }

                if (e.key === "Escape") {

                    e.preventDefault();

                    Billing.clearProductEntry();
                }
            });
    },

    // =====================================
    // QUICK BILL SEARCH
    // =====================================

    quickBillSearch() {

        clearTimeout(
            Billing.quickSearchTimer);

        const q =
            document
                .getElementById(
                    "quickBillSearch")
                .value
                .trim();

        if (q.length < 2) {

            document
                .getElementById(
                    "quickBillResults")
                .style.display =
                "none";

            return;
        }

        const delay =
            parseInt(
                Billing.settings
                    .quick_search_delay_ms
                || "300");

        Billing.quickSearchTimer =
            setTimeout(
                async () => {

                    try {

                        const result =
                            await api.get(
                                `/billing/search?q=${encodeURIComponent(q)}&firm=${Core.activeFirmId}`);

                        if (
                            result &&
                            result.success) {
                            Billing.renderQuickBills(
                                result.data || []);
                        }
                    }
                    catch (ex) {

                        console.error(ex);

                    }

                },
                delay);
    },

    // =====================================
    // QUICK SEARCH RESULTS
    // =====================================

    renderQuickBills(rows) {

        const container =
            document.getElementById(
                "quickBillResults");

        container.innerHTML = "";

        if (!rows.length) {

            container.style.display =
                "none";

            return;
        }

        rows.forEach(row => {

            const btn =
                document.createElement(
                    "button");

            btn.type = "button";

            btn.className =
                "list-group-item list-group-item-action";

            btn.innerHTML = `
                <strong>
                    Bill #${row.bill_no}
                </strong>
                <br>
                <small>
                    ${row.customer_name || ""}
                    | ₹${parseFloat(row.total_amount || 0).toFixed(2)}
                </small>
            `;

            btn.addEventListener(
                "click",
                async () => {

                    container.style.display =
                        "none";

                    await Billing.loadBill(
                        row.id);
                });

            container.appendChild(
                btn);
        });

        container.style.display =
            "block";
    },

    // =====================================
    // LOAD BILL
    // =====================================

    async loadBill(
        billId) {
        try {

            Billing.showLoading(
                true);

            const result =
                await api.get(
                    `/billing/get?id=${billId}&firmId=${Core.activeFirmId}`);

            if (
                !result ||
                !result.success) {
                throw new Error(
                    "Unable to load bill");
            }

            const bill =
                result.data.header;

            Billing.mode =
                "EDIT";

            Billing.currentBillId =
                bill.id;

            document.getElementById(
                "hdnBillId").value =
                bill.id;

            document.getElementById(
                "txtBillNo").value =
                bill.bill_no;

            document.getElementById(
                "txtBillDate").value =
                bill.bill_date;

            document.getElementById(
                "txtCustomerName").value =
                bill.customer_name || "";

            document.getElementById(
                "txtPhone").value =
                bill.phone_no || "";

            document.getElementById(
                "cmbPaymentMode").value =
                bill.payment_mode || "Cash";

            document.getElementById(
                "txtDiscount").value =
                bill.discount || 0;

            document.getElementById(
                "cmbDiscountType").value =
                bill.discount_type || "amount";

            document.getElementById(
                "txtRemarks").value =
                bill.remarks || "";

            document.getElementById(
                "txtExternalReference").value =
                bill.external_reference || "";

            document.getElementById(
                "txtPaymentReference").value =
                bill.payment_reference || "";

            document.getElementById(
                "txtPaymentLink").value =
                bill.payment_link || "";

            document.getElementById(
                "txtPaymentStatus").value =
                bill.payment_status || "";

            Billing.billItems =
                result.data.items || [];

            Billing.renderItems();

            Billing.calculateTotals();

            Billing.setMode(
                "Edit Bill");

            Billing.setStatus(
                `Bill #${bill.bill_no} loaded`);
        }
        catch (ex) {

            console.error(ex);

            Core.showError(
                ex.message || ex);
        }
        finally {

            Billing.showLoading(
                false);
        }
    },

    // =====================================
    // PRODUCT SEARCH
    // =====================================

    productSearch() {

        clearTimeout(
            Billing.productSearchTimer);

        const q =
            document
                .getElementById(
                    "txtProductSearch")
                .value
                .trim();

        if (q.length < 2) {

            document
                .getElementById(
                    "productSearchResults")
                .style.display =
                "none";

            return;
        }

        const delay =
            parseInt(
                Billing.settings
                    .quick_search_delay_ms
                || "300");

        Billing.productSearchTimer =
            setTimeout(
                async () => {

                    try {

                        const result =
                            await api.get(
                                `/products/search?firmId=${Core.activeFirmId}&q=${encodeURIComponent(q)}`);

                        if (
                            result &&
                            result.success) {
                            Billing.renderProducts(
                                result.data || []);
                        }
                    }
                    catch (ex) {

                        console.error(ex);

                    }

                },
                delay);
    },

    // =====================================
    // FILTER REFRESH
    // =====================================

    refreshProductSearch() {

        const q =
            document
                .getElementById(
                    "txtProductSearch")
                .value
                .trim();

        if (q.length >= 2) {

            Billing.productSearch();
        }
    },

    // =====================================
    // FOCUS
    // =====================================

    focusProductSearch() {

        const txt =
            document.getElementById(
                "txtProductSearch");

        if (!txt)
            return;

        setTimeout(
            () => txt.focus(),
            100);
    }

});
Object.assign(Billing, {

    // =====================================
    // PRODUCT SEARCH RESULTS
    // =====================================

    renderProducts(products) {

        const container =
            document.getElementById(
                "productSearchResults");

        container.innerHTML = "";

        if (!products || !products.length) {

            container.style.display =
                "none";

            return;
        }

        products.forEach(product => {

            const btn =
                document.createElement(
                    "button");

            btn.type = "button";

            btn.className =
                "list-group-item list-group-item-action";

            btn.innerHTML = `
                <div class="fw-bold">
                    ${product.description}
                </div>

                <small class="text-muted">

                    GST:
                    ${product.gst_percent || 0}%

                    |

                    Rate:
                    ₹${parseFloat(product.rate || 0).toFixed(2)}

                </small>
            `;

            btn.addEventListener(
                "click",
                () => Billing.selectProduct(
                    product));

            container.appendChild(
                btn);
        });

        container.style.display =
            "block";
    },

    // =====================================
    // SELECT PRODUCT
    // =====================================

    selectProduct(product) {

        document.getElementById(
            "hdnProductId").value =
            product.id;

        document.getElementById(
            "txtSelectedProduct").value =
            product.description;

        document.getElementById(
            "txtRate").value =
            parseFloat(
                product.rate || 0);

        document.getElementById(
            "txtQty").value = 1;

        document.getElementById(
            "txtGstPercent").value =
            product.gst_percent || 0;

        document.getElementById(
            "hdnGstPercent").value =
            product.gst_percent || 0;

        document.getElementById(
            "productSearchResults")
            .style.display =
            "none";

        document.getElementById(
            "txtProductSearch")
            .value = "";

        Billing.calculateLineTotal();

        document.getElementById(
            "txtQty")
            ?.focus();
    },

    // =====================================
    // LINE TOTAL
    // =====================================

    calculateLineTotal() {

        const qty =
            parseFloat(
                document.getElementById(
                    "txtQty").value || 0);

        const rate =
            parseFloat(
                document.getElementById(
                    "txtRate").value || 0);

        const total =
            qty * rate;

        document.getElementById(
            "txtLineTotal").value =
            total.toFixed(2);
    },

    // =====================================
    // ADD ITEM
    // =====================================

    addItem() {

        const productId =
            parseInt(
                document.getElementById(
                    "hdnProductId").value || 0);

        if (!productId) {

            Core.showError(
                "Select a product");

            return;
        }

        const qty =
            parseFloat(
                document.getElementById(
                    "txtQty").value || 0);

        const rate =
            parseFloat(
                document.getElementById(
                    "txtRate").value || 0);

        if (qty <= 0) {

            Core.showError(
                "Quantity must be greater than zero");

            return;
        }

        if (
            rate <= 0 &&
            Billing.settings
                .allow_zero_rate !== "1") {
            Core.showError(
                "Rate must be greater than zero");

            return;
        }

        const description =
            document.getElementById(
                "txtSelectedProduct")
                .value;

        const gstPercent =
            parseFloat(
                document.getElementById(
                    "hdnGstPercent")
                    .value || 0);

        // -------------------------
        // DUPLICATE MERGE
        // -------------------------

        const existing =
            Billing.billItems.find(
                x =>
                    x.product_id ===
                    productId);

        if (existing) {

            existing.quantity += qty;

            existing.total =
                existing.quantity *
                existing.price;
        }
        else {

            Billing.billItems.push({

                product_id:
                    productId,

                description:
                    description,

                quantity:
                    qty,

                price:
                    rate,

                gst_percent:
                    gstPercent,

                tax_amount:
                    0,

                total:
                    qty * rate
            });
        }

        Billing.renderItems();

        Billing.calculateTotals();

        Billing.clearProductEntry();

        Billing.focusProductSearch();
    },

    // =====================================
    // EDIT ITEM
    // =====================================

    editItem(index) {

        const item =
            Billing.billItems[index];

        if (!item)
            return;

        document.getElementById(
            "hdnProductId").value =
            item.product_id;

        document.getElementById(
            "txtSelectedProduct").value =
            item.description;

        document.getElementById(
            "txtQty").value =
            item.quantity;

        document.getElementById(
            "txtRate").value =
            item.price;

        document.getElementById(
            "txtGstPercent").value =
            item.gst_percent;

        document.getElementById(
            "hdnGstPercent").value =
            item.gst_percent;

        Billing.billItems.splice(
            index,
            1);

        Billing.renderItems();

        Billing.calculateTotals();

        document.getElementById(
            "txtQty")
            ?.focus();
    },

    // =====================================
    // REMOVE ITEM
    // =====================================

    removeItem(index) {

        if (
            !confirm(
                "Remove selected item?")) {
            return;
        }

        Billing.billItems.splice(
            index,
            1);

        Billing.renderItems();

        Billing.calculateTotals();
    },

    // =====================================
    // CLEAR PRODUCT ENTRY
    // =====================================

    clearProductEntry() {

        document.getElementById(
            "hdnProductId").value = "";

        document.getElementById(
            "hdnGstPercent").value = "";

        document.getElementById(
            "txtSelectedProduct").value = "";

        document.getElementById(
            "txtProductSearch").value = "";

        document.getElementById(
            "txtQty").value = "1";

        document.getElementById(
            "txtRate").value = "0";

        document.getElementById(
            "txtGstPercent").value = "";

        document.getElementById(
            "txtLineTotal").value = "";
    },

    // =====================================
    // GRID
    // =====================================

    renderItems() {

        const body =
            document.getElementById(
                "tblItemsBody");

        body.innerHTML = "";

        Billing.billItems.forEach(
            (item, index) => {

                const row =
                    document.createElement(
                        "tr");

                const lineTotal =
                    item.quantity *
                    item.price;

                let taxAmount = 0;

                if (
                    Billing.settings
                        .pricing_mode ===
                    "exclusive") {
                    taxAmount =
                        lineTotal *
                        item.gst_percent /
                        100;
                }
                else {
                    taxAmount =
                        lineTotal *
                        item.gst_percent /
                        (100 +
                            item.gst_percent);
                }

                row.innerHTML = `

                    <td>
                        ${index + 1}
                    </td>

                    <td>
                        ${item.description}
                    </td>

                    <td class="text-end">
                        ${item.quantity}
                    </td>

                    <td class="text-end">
                        ${item.price.toFixed(2)}
                    </td>

                    <td class="text-end">
                        ${item.gst_percent}
                    </td>

                    <td class="text-end">
                        ${taxAmount.toFixed(2)}
                    </td>

                    <td class="text-end">
                        ${lineTotal.toFixed(2)}
                    </td>

                    <td class="text-center">

                        <button
                            class="btn btn-sm btn-primary me-1 edit-item">

                            Edit

                        </button>

                        <button
                            class="btn btn-sm btn-danger remove-item">

                            ×

                        </button>

                    </td>
                `;

                row.querySelector(
                    ".edit-item")
                    .addEventListener(
                        "click",
                        () =>
                            Billing.editItem(
                                index));

                row.querySelector(
                    ".remove-item")
                    .addEventListener(
                        "click",
                        () =>
                            Billing.removeItem(
                                index));

                body.appendChild(
                    row);
            });
    }

});
Object.assign(Billing, {

    // =====================================
    // TOTALS
    // =====================================

    calculateTotals() {

        let grossAmount = 0;
        let totalTax = 0;

        Billing.billItems.forEach(item => {

            const lineTotal =
                item.quantity *
                item.price;

            grossAmount +=
                lineTotal;

            let taxAmount = 0;

            if (
                Billing.settings
                    .pricing_mode ===
                "exclusive") {
                taxAmount =
                    lineTotal *
                    item.gst_percent /
                    100;
            }
            else {
                taxAmount =
                    lineTotal *
                    item.gst_percent /
                    (100 +
                        item.gst_percent);
            }

            totalTax +=
                taxAmount;
        });

        const discountValue =
            parseFloat(
                document.getElementById(
                    "txtDiscount")
                    .value || 0);

        const discountType =
            document.getElementById(
                "cmbDiscountType")
                .value;

        let discountAmount = 0;

        if (
            discountType ===
            "percent") {
            discountAmount =
                grossAmount *
                discountValue /
                100;
        }
        else {
            discountAmount =
                discountValue;
        }

        let netAmount =
            grossAmount -
            discountAmount;

        if (netAmount < 0)
            netAmount = 0;

        document.getElementById(
            "lblGrossAmount")
            .textContent =
            grossAmount.toFixed(2);

        document.getElementById(
            "lblTotalTax")
            .textContent =
            totalTax.toFixed(2);

        document.getElementById(
            "lblDiscountTotal")
            .textContent =
            discountAmount.toFixed(2);

        document.getElementById(
            "lblNetAmount")
            .textContent =
            netAmount.toFixed(2);

        document.getElementById(
            "txtDiscountAmount")
            .value =
            discountAmount.toFixed(2);
    },

    // =====================================
    // VALIDATION
    // =====================================

    validateBill() {

        if (
            Billing.billItems.length === 0) {
            Core.showError(
                "Add at least one product");

            return false;
        }

        if (
            Billing.settings
                .require_customer_name === "1") {
            const customer =
                document
                    .getElementById(
                        "txtCustomerName")
                    .value
                    .trim();

            if (!customer) {

                Core.showError(
                    "Customer name required");

                return false;
            }
        }

        if (
            Billing.settings
                .require_phone === "1") {
            const phone =
                document
                    .getElementById(
                        "txtPhone")
                    .value
                    .trim();

            if (!phone) {

                Core.showError(
                    "Phone number required");

                return false;
            }
        }

        return true;
    },

    // =====================================
    // REQUEST MODEL
    // =====================================

    buildRequest() {

        return {

            bill_id:
                Billing.currentBillId,

            financial_year_id:
                Core.activeFYId,

            bill_no:
                parseInt(
                    document.getElementById(
                        "txtBillNo")
                        .value || 0),

            bill_date:
                document.getElementById(
                    "txtBillDate")
                    .value,

            customer_name:
                document.getElementById(
                    "txtCustomerName")
                    .value
                    .trim(),

            phone_no:
                document.getElementById(
                    "txtPhone")
                    .value
                    .trim(),

            payment_mode:
                document.getElementById(
                    "cmbPaymentMode")
                    .value,

            discount:
                parseFloat(
                    document.getElementById(
                        "txtDiscount")
                        .value || 0),

            discount_type:
                document.getElementById(
                    "cmbDiscountType")
                    .value,

            remarks:
                document.getElementById(
                    "txtRemarks")
                    .value,

            external_reference:
                document.getElementById(
                    "txtExternalReference")
                    .value,

            user_id:
                Core.currentUser.id,

            firm_id:
                Core.activeFirmId,

            items:
                Billing.billItems
        };
    },

    // =====================================
    // SAVE
    // =====================================

    async saveBill() {

        if (
            !Core.hasPermission(
                "billing_create")) {
            Core.showError(
                "Permission denied");

            return;
        }

        if (
            !Billing.validateBill())
            return;

        try {

            Billing.showLoading(
                true);

            const result =
                await api.post(
                    "/billing/save",
                    Billing.buildRequest());

            if (
                !result ||
                !result.success) {
                throw new Error(
                    result?.message ||
                    "Unable to save bill");
            }

            Billing.currentBillId =
                result.data.bill_id;

            Billing.mode =
                "EDIT";

            document.getElementById(
                "hdnBillId")
                .value =
                Billing.currentBillId;

            Billing.setMode(
                "Saved");

            Billing.setStatus(
                `Bill #${document.getElementById("txtBillNo").value} saved`);

            Core.showSuccess?.(
                "Bill saved successfully");

        }
        catch (ex) {

            console.error(ex);

            Core.showError(
                ex.message || ex);
        }
        finally {

            Billing.showLoading(
                false);
        }
    },

    // =====================================
    // UPDATE
    // =====================================

    async updateBill() {

        if (
            !Core.hasPermission(
                "billing_edit")) {
            Core.showError(
                "Permission denied");

            return;
        }

        if (
            Billing.currentBillId <= 0) {
            Core.showError(
                "Load a bill first");

            return;
        }

        if (
            !Billing.validateBill())
            return;

        try {

            Billing.showLoading(
                true);

            const result =
                await api.post(
                    "/billing/update",
                    Billing.buildRequest());

            if (
                !result ||
                !result.success) {
                throw new Error(
                    result?.message ||
                    "Unable to update bill");
            }

            Billing.setStatus(
                "Bill updated");

            Core.showSuccess?.(
                "Bill updated successfully");
        }
        catch (ex) {

            console.error(ex);

            Core.showError(
                ex.message || ex);
        }
        finally {

            Billing.showLoading(
                false);
        }
    },

    // =====================================
    // DELETE
    // =====================================

    async deleteBill() {

        if (
            !Core.hasPermission(
                "billing_delete")) {
            Core.showError(
                "Permission denied");

            return;
        }

        if (
            Billing.currentBillId <= 0) {
            Core.showError(
                "No bill selected");

            return;
        }

        if (
            !confirm(
                "Delete selected bill?"))
            return;

        try {

            Billing.showLoading(
                true);

            const result =
                await api.post(
                    "/billing/delete",
                    {
                        bill_id:
                            Billing.currentBillId,

                        user_id:
                            Core.currentUser.id,

                        firm_id:
                            Core.activeFirmId
                    });

            if (
                !result ||
                !result.success) {
                throw new Error(
                    result?.message ||
                    "Unable to delete bill");
            }

            Core.showSuccess?.(
                "Bill deleted");

            await Billing.newBill();

        }
        catch (ex) {

            console.error(ex);

            Core.showError(
                ex.message || ex);
        }
        finally {

            Billing.showLoading(
                false);
        }
    },

    // =====================================
    // PRINT
    // =====================================

    printBill() {

        if (
            !Core.hasPermission(
                "billing_print")) {
            Core.showError(
                "Permission denied");

            return;
        }

        if (
            Billing.currentBillId <= 0) {
            Core.showError(
                "Save bill before printing");

            return;
        }

        window.print();
    },

    // =====================================
    // UI HELPERS
    // =====================================

    showLoading(show) {

        const overlay =
            document.getElementById(
                "billingLoadingOverlay");

        if (!overlay)
            return;

        overlay.classList.toggle(
            "d-none",
            !show);
    },

    setStatus(text) {

        const lbl =
            document.getElementById(
                "lblStatus");

        if (lbl)
            lbl.textContent =
                text;
    },

    setMode(text) {

        const lbl =
            document.getElementById(
                "lblMode");

        if (lbl)
            lbl.textContent =
                text;
    },

    disableScreen() {

        document
            .querySelectorAll(
                "input,select,textarea,button")
            .forEach(x => {

                x.disabled = true;

            });
    }
});

// =====================================
// STARTUP
// =====================================

document.addEventListener(
    "DOMContentLoaded",
    async () => {

        try {

            await Billing.init();

        }
        catch (ex) {

            console.error(ex);

        }
    });