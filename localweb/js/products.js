window.Products = {

    products: [],

    currentId: 0,

    settings: {},

    ui: {},

    // =====================================
    // INIT
    // =====================================

    init: async function () {
        if (
            !Core.hasPermission(
                "products_view"
            )
        ) {
            document.getElementById(
                "content"
            ).innerHTML =
                `
                <div class="alert alert-danger">
                    Access Denied
                </div>
                `;

            return;
        }

        this.cacheUi();

        this.settings =
            Core.firmSettings || {};

        this.applySettings();

        await this.loadDropdowns();

        await this.loadProducts();

        this.bindEvents();

        this.clearForm();
    },

    // =====================================
    // UI CACHE
    // =====================================

    cacheUi: function () {
        this.ui.productId =
            document.getElementById(
                "productId");

        this.ui.description =
            document.getElementById(
                "txtDescription");

        this.ui.hsnCode =
            document.getElementById(
                "txtHsnCode");

        this.ui.rate =
            document.getElementById(
                "txtRate");

        this.ui.gst =
            document.getElementById(
                "ddlGst");

        this.ui.uom =
            document.getElementById(
                "ddlUom");

        this.ui.category =
            document.getElementById(
                "ddlCategory");

        this.ui.brand =
            document.getElementById(
                "ddlBrand");

        this.ui.model =
            document.getElementById(
                "ddlModel");

        this.ui.isActive =
            document.getElementById(
                "chkIsActive");

        this.ui.search =
            document.getElementById(
                "txtSearch");

        this.ui.searchStatus =
            document.getElementById(
                "ddlSearchStatus");

        this.ui.grid =
            document.getElementById(
                "tblProducts");

        this.ui.btnNew =
            document.getElementById(
                "btnNewProduct");

        this.ui.btnSave =
            document.getElementById(
                "btnSaveProduct");

        this.ui.btnUpdate =
            document.getElementById(
                "btnUpdateProduct");

        this.ui.btnDeactivate =
            document.getElementById(
                "btnDeactivateProduct");

        this.ui.btnSearch =
            document.getElementById(
                "btnSearch");
    },

    // =====================================
    // SETTINGS
    // =====================================

    applySettings: function () {
        const s =
            this.settings;

        const toggle =
            (
                id,
                enabled
            ) => {
                const el =
                    document.getElementById(
                        id);

                if (!el)
                    return;

                el.style.display =
                    enabled
                        ? ""
                        : "none";
            };

        toggle(
            "categoryContainer",
            s.show_categories === "1"
        );

        toggle(
            "brandContainer",
            s.show_brands === "1"
        );

        toggle(
            "modelContainer",
            s.show_models === "1"
        );
        toggle(
            "txtHsnCode",
            s.require_hsn ==="1"
        );
    },

    // =====================================
    // DROPDOWNS
    // =====================================

    loadDropdowns:
        async function () {
            await Promise.all([
                this.loadCategories(),
                this.loadBrands(),
                this.loadModels(),
                this.loadUoms(),
                this.loadGst()
            ]);
        },

    fillDropdown:
        function (
            ddl,
            rows,
            includeBlank = true
        ) {
            if (!ddl)
                return;

            let html = "";

            if (includeBlank) {
                html +=
                    `<option value="0">
                    Select
                </option>`;
            }

            rows.forEach(
                x => {
                    html += `
                <option value="${x.id}">
                    ${x.description}
                </option>
                `;
                });

            ddl.innerHTML =
                html;
        },

    loadCategories:
        async function () {
            const res =
                await api.get(
                    `/categories?firmId=${Core.activeFirmId}`
                );

            if (res.success) {
                this.fillDropdown(
                    this.ui.category,
                    res.data
                );
            }
        },

    loadBrands:
        async function () {
            const res =
                await api.get(
                    `/brands?firmId=${Core.activeFirmId}`
                );

            if (res.success) {
                this.fillDropdown(
                    this.ui.brand,
                    res.data
                );
            }
        },

    loadModels:
        async function () {
            const res =
                await api.get(
                    `/product-models?firmId=${Core.activeFirmId}`
                );

            if (res.success) {
                this.fillDropdown(
                    this.ui.model,
                    res.data
                );
            }
        },
    loadUoms:
        async function () {
            const res =
                await api.get(
                    `/uoms?firmId=${Core.activeFirmId}`
                );

            if (res.success) {
                this.fillDropdown(
                    this.ui.uom,
                    res.data,
                    false
                );
            }
        },

    loadGst:
        async function () {
            const res =
                await api.get(
                    `/taxes?firmId=${Core.activeFirmId}`
                );

            if (res.success) {
                this.fillDropdown(
                    this.ui.gst,
                    res.data,
                    false
                );
            }
        },

    // =====================================
    // EVENTS
    // =====================================

    bindEvents: function () {
        this.ui.btnNew
            ?.addEventListener(
                "click",
                () => this.clearForm()
            );

        this.ui.btnSave
            ?.addEventListener(
                "click",
                () => this.save()
            );

        this.ui.btnUpdate
            ?.addEventListener(
                "click",
                () => this.update()
            );

        this.ui.btnDeactivate
            ?.addEventListener(
                "click",
                () => this.deactivate()
            );

        this.ui.btnSearch
            ?.addEventListener(
                "click",
                () => this.loadProducts()
            );

        this.ui.search
            ?.addEventListener(
                "keyup",
                e => {
                    if (e.key === "Enter") {
                        this.loadProducts();
                    }
                });

        this.ui.searchStatus
            ?.addEventListener(
                "change",
                () => this.loadProducts()
            );
    },

    // =====================================
    // FORM
    // =====================================

    clearForm: function () {
        this.currentId = 0;

        if (this.ui.productId)
            this.ui.productId.value = "";

        if (this.ui.description)
            this.ui.description.value = "";

        if (this.ui.hsnCode)
            this.ui.hsnCode.value = "";

        if (this.ui.rate)
            this.ui.rate.value = "";

        if (this.ui.category)
            this.ui.category.value = 0;

        if (this.ui.brand)
            this.ui.brand.value = 0;

        if (this.ui.model)
            this.ui.model.value = 0;

        if (this.ui.isActive)
            this.ui.isActive.checked = true;

        if (
            this.ui.gst &&
            this.ui.gst.options.length > 0
        ) {
            this.ui.gst.selectedIndex = 0;
        }

        if (
            this.ui.uom &&
            this.ui.uom.options.length > 0
        ) {
            this.ui.uom.selectedIndex = 0;
        }

        if (this.ui.description)
            this.ui.description.focus();
    },

    // =====================================
    // DTO
    // =====================================

    buildObject: function () {
        return {

            id:
                this.currentId,

            firm_id:
                Core.activeFirmId,

            description:
                this.ui.description
                    ?.value
                    ?.trim(),

            hsn_code:
                this.ui.hsnCode
                    ?.value
                    ?.trim(),

            rate:
                parseFloat(
                    this.ui.rate
                        ?.value || 0
                ),

            category_id:
                parseInt(
                    this.ui.category
                        ?.value || 0
                ),

            brand_id:
                parseInt(
                    this.ui.brand
                        ?.value || 0
                ),

            model_id:
                parseInt(
                    this.ui.model
                        ?.value || 0
                ),

            gst_id:
                parseInt(
                    this.ui.gst
                        ?.value || 0
                ),

            uom_id:
                parseInt(
                    this.ui.uom
                        ?.value || 0
                ),

            is_active:
                this.ui.isActive
                    ?.checked
        };
    },

    // =====================================
    // VALIDATION
    // =====================================

    validate: function () {
        const s =
            this.settings;

        const description =
            this.ui.description
                ?.value
                ?.trim();

        if (!description) {
            alert(
                "Description required"
            );

            return false;
        }

        if (
            s.require_hsn === "1"
        ) {
            const hsn =
                this.ui.hsnCode
                    ?.value
                    ?.trim();

            if (!hsn) {
                alert(
                    "HSN Code required"
                );

                return false;
            }
        }

        if (
            s.require_gst === "1"
        ) {
            const gst =
                parseInt(
                    this.ui.gst
                        ?.value || 0
                );

            if (gst <= 0) {
                alert(
                    "GST Slab required"
                );

                return false;
            }
        }

        const rate =
            parseFloat(
                this.ui.rate
                    ?.value || 0
            );

        if (
            s.allow_zero_rate === "0"
            &&
            rate <= 0
        ) {
            alert(
                "Rate must be greater than zero"
            );

            return false;
        }

        const uom =
            parseInt(
                this.ui.uom
                    ?.value || 0
            );

        if (uom <= 0) {
            alert(
                "UOM required"
            );

            return false;
        }

        return true;
    },
    // =====================================
    // LOAD PRODUCTS
    // =====================================

    loadProducts:
        async function () {
            const res =
                await api.get(
                    `/products?firmId=${Core.activeFirmId}`
                );

            if (!res.success) {
                this.products = [];

                this.renderGrid();

                return;
            }

            let rows =
                res.data || [];

            const q =
                (
                    this.ui.search
                        ?.value || ""
                )
                    .toLowerCase()
                    .trim();

            const status =
                this.ui.searchStatus
                    ?.value || "active";

            // Search

            if (q.length > 0) {
                rows =
                    rows.filter(
                        x => {
                            return (
                                (
                                    x.description || ""
                                )
                                    .toLowerCase()
                                    .includes(q)

                                ||

                                (
                                    x.hsn_code || ""
                                )
                                    .toLowerCase()
                                    .includes(q)
                            );
                        });
            }

            // Status Filter

            if (status === "active") {
                rows =
                    rows.filter(
                        x =>
                            x.is_active === true
                            ||
                            x.is_active === 1
                    );
            }

            if (status === "inactive") {
                rows =
                    rows.filter(
                        x =>
                            x.is_active === false
                            ||
                            x.is_active === 0
                    );
            }

            this.products =
                rows;

            this.renderGrid();
        },

    // =====================================
    // GRID
    // =====================================

    renderGrid:
        function () {
            if (!this.ui.grid)
                return;

            let html = "";

            this.products.forEach(
                p => {
                    const active =
                        p.is_active === true
                        ||
                        p.is_active === 1;

                    html += `
<tr>

    <td>
        ${p.id}
    </td>

    <td>
        ${p.description || ""}
    </td>

    <td class="text-end">
        ${parseFloat(
                        p.rate || 0
                    ).toFixed(2)}
    </td>

    <td>
        ${p.gst || ""}
    </td>

    <td>
        ${p.uom || ""}
    </td>

    <td>
        ${active
                            ?
                            `<span class="badge bg-success">
                Active
            </span>`
                            :
                            `<span class="badge bg-secondary">
                Inactive
            </span>`
                        }
    </td>

    <td>

        <button
            class="btn btn-sm btn-primary"

            onclick="
                Products.edit(
                    ${p.id}
                );
            ">

            Edit

        </button>

        ${active
                            ?
                            `
            <button
                class="btn btn-sm btn-warning"

                onclick="
                    Products.deactivate(
                        ${p.id}
                    );
                ">

                Deactivate

            </button>
            `
                            :
                            `
            <button
                class="btn btn-sm btn-success"

                onclick="
                    Products.restore(
                        ${p.id}
                    );
                ">

                Restore

            </button>

            <button
                class="btn btn-sm btn-danger"

                onclick="
                    Products.deletePermanent(
                        ${p.id}
                    );
                ">

                Delete

            </button>
            `
                        }

    </td>

</tr>
`;
                });

            this.ui.grid.innerHTML =
                html;
        },

    // =====================================
    // EDIT
    // =====================================

    edit:
        function (id) {
            const p =
                this.products.find(
                    x => x.id === id
                );

            if (!p)
                return;

            this.currentId =
                p.id;

            this.ui.productId.value =
                p.id;

            this.ui.description.value =
                p.description || "";

            this.ui.hsnCode.value =
                p.hsn_code || "";

            this.ui.rate.value =
                p.rate || 0;

            this.ui.category.value =
                p.category_id || 0;

            this.ui.brand.value =
                p.brand_id || 0;

            this.ui.model.value =
                p.model_id || 0;

            this.ui.uom.value =
                p.uom_id || 0;

            this.ui.gst.value =
                p.gst_id || 0;

            this.ui.isActive.checked =
                p.is_active === true
                ||
                p.is_active === 1;
        },

    // =====================================
    // SAVE
    // =====================================

    save:
        async function () {
            if (
                !Core.hasPermission(
                    "products_create"
                )
            ) {
                alert(
                    "Permission denied"
                );

                return;
            }

            if (
                !this.validate()
            ) {
                return;
            }

            const obj =
                this.buildObject();

            const res =
                await api.post(
                    "/products/add",
                    obj
                );

            if (!res.success) {
                alert(
                    res.message
                );

                return;
            }

            alert(
                "Product saved"
            );

            this.clearForm();

            await this.loadProducts();
        },

    // =====================================
    // UPDATE
    // =====================================

    update:
        async function () {
            if (
                !Core.hasPermission(
                    "products_edit"
                )
            ) {
                alert(
                    "Permission denied"
                );

                return;
            }

            if (
                this.currentId <= 0
            ) {
                alert(
                    "Select a product"
                );

                return;
            }

            if (
                !this.validate()
            ) {
                return;
            }

            const obj =
                this.buildObject();

            const res =
                await api.post(
                    "/products/update",
                    obj
                );

            if (!res.success) {
                alert(
                    res.message
                );

                return;
            }

            alert(
                "Product updated"
            );

            await this.loadProducts();
        },
    // =====================================
    // SOFT DELETE
    // =====================================

    deactivate:
        async function (id = null) {
            if (
                !Core.hasPermission(
                    "products_delete"
                )
            ) {
                alert(
                    "Permission denied"
                );

                return;
            }

            const productId =
                id || this.currentId;

            if (
                productId <= 0
            ) {
                alert(
                    "Select a product"
                );

                return;
            }

            if (
                !confirm(
                    "Deactivate this product?"
                )
            ) {
                return;
            }

            const res = await api.post(
                "/products/deactivate",
                {
                    id: productId
                }
            );
                //await api.post(
                //    "/products/update",
                //    {
                //        id: productId,

                //        firm_id:
                //            Core.activeFirmId,

                //        description:
                //            this.ui.description
                //                ?.value || "",

                //        hsn_code:
                //            this.ui.hsnCode
                //                ?.value || "",

                //        rate:
                //            parseFloat(
                //                this.ui.rate
                //                    ?.value || 0
                //            ),

                //        category_id:
                //            parseInt(
                //                this.ui.category
                //                    ?.value || 0
                //            ),

                //        brand_id:
                //            parseInt(
                //                this.ui.brand
                //                    ?.value || 0
                //            ),

                //        model_id:
                //            parseInt(
                //                this.ui.model
                //                    ?.value || 0
                //            ),

                //        gst_id:
                //            parseInt(
                //                this.ui.gst
                //                    ?.value || 0
                //            ),

                //        uom_id:
                //            parseInt(
                //                this.ui.uom
                //                    ?.value || 0
                //            ),

                //        is_active: false
                //    }
                //);

            if (!res.success) {
                alert(
                    res.message
                );

                return;
            }

            alert(
                "Product deactivated"
            );

            this.clearForm();

            await this.loadProducts();
        },

    // =====================================
    // RESTORE
    // =====================================

    restore:
        async function (id) {
            if (
                !Core.hasPermission(
                    "products_edit"
                )
            ) {
                alert(
                    "Permission denied"
                );

                return;
            }

            const p =
                this.products.find(
                    x => x.id === id
                );

            if (!p)
                return;
            const res =
                await api.post(
                    "/products/restore",
                    {
                        id: id
                    }
                );
            //const res =
            //    await api.post(
            //        "/products/update",
            //        {
            //            id: p.id,

            //            firm_id:
            //                Core.activeFirmId,

            //            description:
            //                p.description,

            //            hsn_code:
            //                p.hsn_code,

            //            rate:
            //                p.rate,

            //            category_id:
            //                p.category_id,

            //            brand_id:
            //                p.brand_id,

            //            model_id:
            //                p.model_id,

            //            gst_id:
            //                p.gst_id,

            //            uom_id:
            //                p.uom_id,

            //            is_active: true
            //        }
            //    );

            if (!res.success) {
                alert(
                    res.message
                );

                return;
            }

            alert(
                "Product restored"
            );

            await this.loadProducts();
        },

    // =====================================
    // PERMANENT DELETE
    // =====================================

    deletePermanent:
        async function (id) {
            if (
                !Core.hasPermission(
                    "products_delete"
                )
            ) {
                alert(
                    "Permission denied"
                );

                return;
            }

            if (
                !Core.hasPermission(
                    "maintenance"
                )
            ) {
                alert(
                    "Maintenance permission required"
                );

                return;
            }

            if (
                !confirm(
                    "Permanently delete this product?\n\nThis cannot be undone."
                )
            ) {
                return;
            }

            const res =
                await api.delete(
                    `/products/delete?id=${id}`
                );

            if (!res.success) {
                alert(
                    res.message
                );

                return;
            }

            alert(
                "Product deleted"
            );

            await this.loadProducts();
        },

    // =====================================
    // REFRESH
    // =====================================

    refresh:
        async function () {
            await this.loadProducts();
        }

};