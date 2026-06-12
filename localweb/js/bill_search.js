window.BillSearch = {

    page: 1,
    currentFY: null,
    showDeleted: false,

    init: async function () {
        this.setDefaultDates();
        await this.loadActiveFY();   // 🔥 WAIT
        this.search();
    },

    setDefaultDates: function () {
        const today = new Date();
        const start = new Date(today.getFullYear(), today.getMonth(), 1);

        fromDate.value = start.toISOString().split("T")[0];
        toDate.value = today.toISOString().split("T")[0];
    },

    loadActiveFY: async function () {
        const res = await api.get("/financial-years/all");
        if (!res.success) return;

        const active = res.data.find(x => x.is_active);
        if (active) this.currentFY = active.id;
    },

    toggleTrash: function () {
        this.showDeleted = !this.showDeleted;
        this.search();
    },

    search: async function () {

        let url = `/bills/search?page=${this.page}&fy_id=${this.currentFY}`;

        url += `&deleted=${this.showDeleted ? 1 : 0}`;

        const q = searchInput.value || "";
        const from = fromDate.value;
        const to = toDate.value;
        const ignore = ignoreDate.checked;

        if (q) url += `&q=${q}`;
        if (!ignore) url += `&from=${from}&to=${to}`;

        const res = await api.get(url);
        if (!res.success) return;

        let html = "";

        res.data.forEach(b => {

            const isDeleted = b.is_deleted == 1;

            html += `
            <div class="card mb-2 shadow-sm ${isDeleted ? 'border-danger' : ''}">

                <div class="card-body d-flex justify-content-between align-items-center"
                     onclick="BillSearch.toggle(${b.id})">

                    <div>
                        <b>#${b.bill_no}</b><br>
                        <small>${b.customer_name || '-'} | ₹${this.f(b.total_amount)}</small>
                    </div>

                    <div class="btn-group">

                        <button class="btn btn-sm btn-outline-primary"
                            onclick="event.stopPropagation(); BillSearch.print(${b.id})">
                            🖨
                        </button>

                        <button class="btn btn-sm btn-outline-secondary"
                            onclick="event.stopPropagation(); BillSearch.preview(${b.id})">
                            👁
                        </button>

                        ${isDeleted ? `
                            <button class="btn btn-sm btn-success"
                                onclick="event.stopPropagation(); BillSearch.restore(${b.id})">
                                ♻
                            </button>

                            <button class="btn btn-sm btn-danger"
                                onclick="event.stopPropagation(); BillSearch.deletePermanent(${b.id})">
                                ❌
                            </button>
                        ` : `
                            <button class="btn btn-sm btn-danger"
                                onclick="event.stopPropagation(); BillSearch.deleteBill(${b.id})">
                                🗑
                            </button>
                        `}

                    </div>
                </div>

                <div id="items-${b.id}" style="display:none"></div>
            </div>`;
        });

        billList.innerHTML = html;
    },
    // ================= TOGGLE ITEMS =================
    toggle: async function (billId) {

        const el = document.getElementById(`items-${billId}`);

        // collapse
        if (el.style.display === "block") {
            el.style.display = "none";
            return;
        }

        // already loaded
        if (el.dataset.loaded === "1") {
            el.style.display = "block";
            return;
        }

        const res = await api.get(`/bills/items?id=${billId}`);

        if (!res.success) {
            el.innerHTML = `
            <div class="alert alert-danger">
                Failed to load bill items
            </div>`;
            el.style.display = "block";
            return;
        }

        let html = `
    <div class="table-responsive">
        <table class="table table-dark table-striped table-bordered table-sm mb-0">

            <thead>
                <tr>
                    <th>Item</th>
                    <th width="90">Qty</th>
                    <th width="120">Rate</th>
                    <th width="100">GST</th>
                    <th width="120">Total</th>
                    <th width="150">Actions</th>
                </tr>
            </thead>

            <tbody>
    `;

        res.data.forEach(i => {

            html += `
        <tr>

            <td>${i.description}</td>

            <td>
                <input type="number"
                       step="0.01"
                       class="form-control form-control-sm"
                       value="${i.qty}"
                       id="qty-${i.id}">
            </td>

            <td>
                <input type="number"
                       step="0.01"
                       class="form-control form-control-sm"
                       value="${i.rate}"
                       id="rate-${i.id}">
            </td>

            <td>
                ₹${this.f(i.gst)}
            </td>

            <td>
                ₹${this.f(i.total)}
            </td>

            <td>

                <div class="btn-group btn-group-sm">

                    <button class="btn btn-success"
                        onclick="BillSearch.update(${i.id})">
                        Save
                    </button>

                    <button class="btn btn-danger"
                        onclick="BillSearch.deleteItem(${i.id})">
                        Delete
                    </button>

                </div>

            </td>

        </tr>`;
        });

        html += `
            </tbody>
        </table>
    </div>`;

        el.innerHTML = html;
        el.dataset.loaded = "1";
        el.style.display = "block";
    },
    // ================= UPDATE ITEM =================
    update: async function (id) {

        const qty = parseFloat(
            document.getElementById(`qty-${id}`).value || 0
        );

        const rate = parseFloat(
            document.getElementById(`rate-${id}`).value || 0
        );

        const res = await api.post("/bills/update-item", {
            id,
            qty,
            rate
        });

        if (!res.success) {
            alert("Update failed");
            return;
        }

        this.search();
    },

    // ================= DELETE ITEM =================
    deleteItem: async function (id) {

        if (!confirm("Delete this item?")) return;

        const res = await api.delete(`/bills/delete-item?id=${id}`);

        if (!res.success) {
            alert("Delete failed");
            return;
        }

        this.search();
    },
    deleteBill: async function (id) {
        if (!confirm("Move to trash?")) return;
        await api.delete(`/bills/delete-bill?id=${id}`);
        this.search();
    },

    restore: async function (id) {
        await api.post(`/bills/restore?id=${id}`);
        this.search();
    },

    deletePermanent: async function (id) {
        if (!confirm("PERMANENT DELETE?")) return;
        await api.delete(`/bills/delete-permanent?id=${id}`);
        this.search();
    },

    print: id => window.location.href = `print://bill/${id}/print`,
    preview: id => window.location.href = `print://bill/${id}/preview`,

    f: v => parseFloat(v || 0).toFixed(2)
};