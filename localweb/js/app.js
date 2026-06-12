// ================= SHORTCUT =================
function $(id) {
    return document.getElementById(id);
}

// ================= SESSION =================
function isLoggedIn() {

    return !!(
        Core.currentUser &&
        Core.currentUser.id &&
        Core.activeFirmId
    );
}


// ================= LOAD PAGE =================
async function loadPage(page) {
    
    window.currentModule = page;
    console.log("Loading:", page);

    const p = page.toLowerCase();

    // ================= LOGIN GUARD =================
    if (!isLoggedIn() && !p.includes("auth")) {
        console.warn("Blocked (not logged in):", page);
        page = "auth/login.html";
    }

    try {
        const res = await fetch(page);
        const html = await res.text();

        $("app").innerHTML = html;

        requestAnimationFrame(() => {
            routeInit(page);
        });

    } catch (e) {
        console.error("Page load error:", e);
    }
}

// ================= ROUTE INIT =================
function routeInit(page) {

    console.log("Route init:", page);

    const p = page.toLowerCase();

    console.log("Available modules:", {
        Billing: !!window.Billing,
        Categories: !!window.Categories,
        Uoms: !!window.Uoms,
        Taxes: !!window.Taxes,
        Products: !!window.Products,
        FinancialYears: !!window.FinancialYears,
        Reports: !!window.Reports,
        BillSearch: !!window.BillSearch,
        Users: !!window.Users,
        Auth: !!window.Auth,
        Settings: true,
        Security: !!window.Security,
    });

    // ================= SECURITY =================
    if (p.includes("security")) {

        if (!Core.hasPermission("roles_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            [
                "ddlSecurityMode",
                "securityTableBody",
                "txtSecurityDescription"
            ],
            () => {

                if (window.Security)
                    Security.init();
            });

        return;
    }

    // ================= AUTH =================
    if (p.includes("auth")) {

        console.log("Auth page loaded");

        if (
            window.Auth &&
            typeof Auth.init === "function"
        ) {
            Auth.init();
        }

        return;
    }

    // ================= FINANCIAL YEARS =================
    if (p.includes("financial_years")) {

        if (!Core.hasPermission("financial_years_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (window.FinancialYears)
                FinancialYears.init();

        });

        return;
    }

    // ================= BILLING =================
    if (p.includes("billing_form")) {

        if (!Core.hasPermission("billing_view")) {
            alert("Access denied");
            return;
        }

        if (window.Billing)
            Billing.init();

        return;
    }

    // ================= PRODUCTS =================
    if (p.includes("products")) {

        if (!Core.hasPermission("products_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (window.Products)
                Products.init();

        });

        return;
    }

    // ================= CATEGORIES =================
    if (p.includes("categories")) {

        if (!Core.hasPermission("categories_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (
                window.Categories &&
                typeof Categories.init === "function"
            ) {
                Categories.init();
            }
            else if (
                typeof initCategories === "function"
            ) {
                initCategories();
            }
            else {
                console.warn(
                    "Categories module not found"
                );
            }

        });

        return;
    }

    // ================= LOGIN =================
    //if (p.includes("login.html")) {

    //    console.log("Login page loaded");

    //    window.Auth?.init?.();

    //    return;
    //}

    // ================= UOMS =================
    if (p.includes("uoms")) {

        if (!Core.hasPermission("uoms_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (
                window.Uoms &&
                typeof Uoms.init === "function"
            ) {
                Uoms.init();
            }
            else if (
                typeof initUoms === "function"
            ) {
                initUoms();
            }
            else {
                console.warn(
                    "UOM module not found"
                );
            }

        });

        return;
    }

    // ================= TAXES =================
    if (p.includes("taxes")) {

        if (!Core.hasPermission("gst_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (window.Taxes)
                Taxes.init();

        });

        return;
    }

    // ================= SETTINGS =================
    if (p.includes("settings")) {

        if (!Core.hasPermission("settings_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit([], () => {

            if (window.Settings)
                Settings.init();

        });

        return;
    }

    // ================= REPORTS =================
    if (p.includes("reports")) {

        if (!Core.hasPermission("reports_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["ddlReportType"],
            () => {

                if (window.Reports)
                    Reports.init();

            });

        return;
    }

    // ================= USERS =================
    if (p.includes("users")) {

        if (!Core.hasPermission("users_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["userList"],
            () => {

                if (window.Users)
                    Users.init();

            });

        return;
    }

    // ================= FIRMS =================
    if (p.includes("firms")) {

        if (!Core.hasPermission("firms_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["firmList"],
            () => {

                if (window.Firms)
                    Firms.init();

            });

        return;
    }

    // ================= BILL SEARCH =================
    if (p.includes("bill_search.html")) {

        if (!Core.hasPermission("billing_search")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["billList"],
            () => {

                if (window.BillSearch)
                    BillSearch.init();

            });

        return;
    }

    // ================= BRANDS =================
    if (p.includes("brands")) {

        if (!Core.hasPermission("brands_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["brandList"],
            () => {

                if (window.Brands)
                    Brands.init();

            });

        return;
    }

    // ================= PRODUCT MODELS =================
    if (p.includes("product_models")) {

        if (!Core.hasPermission("models_view")) {
            alert("Access denied");
            return;
        }

        Core.safeInit(
            ["modelList"],
            () => {

                if (window.ProductModels)
                    ProductModels.init();

            });

        return;
    }

    console.warn(
        "No route matched for:",
        page
    );
}
// ================= COMMON =================
function fillSelect(id, data, textField) {
    const el = $(id);
    if (!el) return;

    let html = `<option value="">Select...</option>`;

    data.forEach(d => {
        html += `<option value="${d.id}">${d[textField]}</option>`;
    });

    el.innerHTML = html;
}

function showError(msg) {
    console.error(msg);
    alert(msg);
}

function showSuccess(msg) {
    console.log(msg);
    alert(msg);
}

// ================= ADMIN UI CONTROL =================
//window.disableAdminControls = function () {

//    const ids = ["btnUsers", "btnReports"];

//    ids.forEach(id => {
//        const el = document.getElementById(id);
//        if (el) el.style.display = "none";
//    });
//};