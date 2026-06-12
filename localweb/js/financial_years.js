window.FinancialYears = {

    init: async function () {
        console.log("INIT: FinancialYears");
        await this.load();
        this.setDefaultFinancialYear();
        document.getElementById("btnAddFY").onclick = () => this.add();
    },
    setDefaultFinancialYear: function () {

        const today = new Date();

        let year = today.getFullYear();

        // ================= APRIL LOGIC =================
        // Jan-Mar belongs to previous FY
        if (today.getMonth() < 3) {
            year--;
        }

        // ================= FY DATES =================
        const start = `${year}-04-01`;

        const end =
            `${year + 1}-03-31`;

        // ================= DESCRIPTION =================
        const desc =
            `${year}-${String(year + 1).slice(2)}`;

        // ================= SET VALUES =================
        fyDesc.value = desc;

        fyStart.value = start;

        fyEnd.value = end;
    },
    load: async function () {

        const res = await window.api.get("/financial-years/all");

        if (!res.success) return;

        let html = "";

        res.data.forEach(fy => {
            html += `
            <tr>
                <td>${fy.id}</td>
                <td>${fy.description}</td>
                <td>${fy.start_date}</td>
                <td>${fy.end_date}</td>
                <td>${fy.is_active ? "✔" : ""}</td>
                <td>
                    <button class="btn btn-info" onclick="FinancialYears.setActive(${fy.id})">Active</button>
                    <button class="btn btn-warning" onclick="FinancialYears.deleteBills(${fy.id})">Delete Data</button>
                    <button class="btn btn-danger" onclick="FinancialYears.deleteFull(${fy.id})">Delete All</button>
                </td>
            </tr>`;
        });

        document.getElementById("fyList").innerHTML = html;
    },

    add: async function () {

        const data = {
            description: fyDesc.value,
            start_date: fyStart.value,
            end_date: fyEnd.value,
            set_active: fyActive.checked
        };

        await window.api.post("/financial-years/add", data);
        this.load();
    },

    setActive: async function (id) {
        await window.api.post(`/financial-years/set-active?id=${id}`);
        this.load();
    },

    deleteBills: async function (id) {
        await window.api.delete(`/financial-years/delete-bills?id=${id}`);
        this.load();
    },
    deleteFull: async function (id) {
        await window.api.delete(`/financial-years/delete-full?id=${id}`);
        this.load();
    }
};