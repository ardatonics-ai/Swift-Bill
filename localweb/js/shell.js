window.Shell = {

    init: async function () {

        await this.loadPartial(
            "partials/sidebar.html",
            "sidebar-container"
        );

        await this.loadPartial(
            "partials/topbar.html",
            "topbar-container"
        );

        if (
            !Core.currentUser ||
            !Core.currentUser.id
        ) {
            return;
        }

        await this.loadUserInfo();

        await this.loadFirmSelector();

        await Core.loadFirmSettings();

        await Core.loadPermissions();

        await this.loadFYSelector();

        this.applySecurity();
    },

    loadPartial:
        async function (
            url,
            target
        ) {

            const res =
                await fetch(url);

            const html =
                await res.text();

            document
                .getElementById(
                    target
                )
                .innerHTML =
                html;
        },

    loadUserInfo:
        async function () {

            const lbl =
                document.getElementById(
                    "topUser"
                );

            if (!lbl)
                return;

            lbl.innerText =
                Core.currentUser
                    ?.username || "";
        },

    loadFirmSelector:
        async function () {

            const ddl =
                document.getElementById(
                    "topFirm"
                );

            if (!ddl)
                return;

            const res =
                await api.get(

                    `/users/firms` +
                    `?userId=${Core.currentUser.id}`
                );

            if (!res.success)
                return;

            let html = "";

            res.data.forEach(
                f => {

                    html += `
                        <option value="${f.id}">
                            ${f.firm_name}
                        </option>`;
                });

            ddl.innerHTML =
                html;

            ddl.value =
                Core.activeFirmId;

            ddl.onchange =
                () => {

                    const selected =
                        parseInt(
                            ddl.value
                        );

                    if (
                        selected ===
                        Core.activeFirmId
                    ) {
                        return;
                    }

                    if (
                        !confirm(

                            "Changing firm requires logout.\n\nContinue?"
                        )
                    ) {

                        ddl.value =
                            Core.activeFirmId;

                        return;
                    }

                    Auth.logout();
                };
        },

    loadFYSelector:
        async function () {

            const ddl =
                document.getElementById(
                    "topFY"
                );

            if (!ddl)
                return;

            const res =
                await api.get(
                    "/financial-years/all"
                );

            if (!res.success)
                return;

            let html = "";

            res.data.forEach(
                fy => {

                    html += `
                        <option value="${fy.id}">
                            ${fy.description}
                        </option>`;
                });

            ddl.innerHTML =
                html;

            const active =
                res.data.find(
                    x => x.is_active
                );

            if (active) {

                ddl.value =
                    active.id;

                Core.activeFYId =
                    active.id;

                Core.activeFY =
                    active;
            }

            ddl.onchange =
                () => {

                    Core.activeFYId =
                        parseInt(
                            ddl.value
                        );

                    Core.activeFY =
                        res.data.find(
                            x =>
                                x.id ==
                                Core.activeFYId
                        );

                    Core.refreshActiveModule();
                };
        },

    applySecurity:
        function () {

            const toggle =
                (
                    id,
                    allowed
                ) => {

                    const el =
                        document
                            .getElementById(
                                id
                            );

                    if (!el)
                        return;

                    el.style.display =
                        allowed
                            ? ""
                            : "none";
                };

            // ================= SECURITY =================

            //toggle(
            //    "adminMenu",

            //    Core.hasPermission(
            //        "roles_view"
            //    )
            //    ||
            //    Core.hasPermission(
            //        "settings_view"
            //    )
            //);

            // ================= MASTERS =================

            toggle(
                "menuCategories",
                Core.hasPermission(
                    "categories_view"
                )
            );

            toggle(
                "menuBrands",
                Core.hasPermission(
                    "brands_view"
                )
            );

            toggle(
                "menuModels",
                Core.hasPermission(
                    "models_view"
                )
            );

            toggle(
                "menuProducts",
                Core.hasPermission(
                    "products_view"
                )
            );

            toggle(
                "menuTaxes",
                Core.hasPermission(
                    "gst_view"
                )
            );

            toggle(
                "menuUoms",
                Core.hasPermission(
                    "uoms_view"
                )
            );

            // ================= BILLING =================

            toggle(
                "menuBilling",
                Core.hasPermission(
                    "billing_view"
                )
            );

            toggle(
                "menuBillSearch",
                Core.hasPermission(
                    "billing_search"
                )
            );

            // ================= REPORTS =================

            toggle(
                "menuReports",
                Core.hasPermission(
                    "reports_view"
                )
            );

            // ================= USERS =================

            toggle(
                "menuUsers",
                Core.hasPermission(
                    "users_view"
                )
            );

            toggle(
                "menuSettings",
                Core.hasPermission(
                    "settings_view"
                )
            );

            toggle(
                "menuFirms",
                Core.hasPermission(
                    "firms_view"
                )
            );

            toggle(
                "menuFinancialYears",
                Core.hasPermission(
                    "financial_years_view"
                )
            );
        }
};