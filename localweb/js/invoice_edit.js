window.InvoiceEdit = {

    billId: null,
    items: [],

    init: function () {

        const params = new URLSearchParams(window.location.search);
        this.billId = params.get("id");

        this.load();
    },

    // ================= LOAD =================
    load: async function () {

        const res = await api.get(`/bills/get-full?id=${this.billId}`);
        if (!res.success) return;

        const data = res.data;

        billNo.value = data.bill_no;
        billDate.value = data.bill_date.split(" ")[0];
        customerName.value = data.customer_name || "";
        phoneNo.value = data.phone_no || "";

        this.items = data.items;

        this.render();
    },

    // ================= RENDER =================
    render: function () {

        let html = "";

        this.items.forEach((i, idx) => {

            html += `
            <tr>
                <td>${i.description}</td>

                <td>
                    <input value="${i.qty}" 
                        oninput="InvoiceEdit.update(${idx}, 'qty', this.value)"
                        class="form-control form-control-sm">
                </td>

                <td>
                    <input value="${i.rate}" 
                        oninput="InvoiceEdit.update(${idx}, 'rate', this.value)"
                        class="form-control form-control-sm">
                </td>

                <td>₹${this.f(i.total)}</td>

                <td>
                    <button class="btn btn-danger btn-sm"
                        onclick="InvoiceEdit.remove(${idx})">X</button>
                </td>
            </tr>`;
        });

        invoiceBody.innerHTML = html;

        this.recalculate();
    },

    // ================= UPDATE =================
    update: function (index, field, value) {

        value = parseFloat(value) || 0;

        this.items[index][field] = value;

        this.recalculate();
    },

    // ================= ADD =================
    addRow: function () {

        this.items.push({
            product_id: 1,
            description: "New Item",
            qty: 1,
            rate: 0,
            gst_percent: 0,
            total: 0
        });

        this.render();
    },

    // ================= REMOVE =================
    remove: function (index) {
        this.items.splice(index, 1);
        this.render();
    },

    // ================= RECALCULATE =================
    recalculate: function () {

        let total = 0;
        let taxMap = {};

        this.items.forEach(i => {

            const gst = i.gst_percent || 0;

            const base = i.rate / (1 + gst / 100);
            const gstAmt = i.rate - base;

            i.total = i.qty * i.rate;

            total += i.total;

            if (!taxMap[gst]) taxMap[gst] = 0;
            taxMap[gst] += i.qty * gstAmt;
        });

        grandTotal.innerText = this.f(total);

        // tax breakup
        let taxHtml = "<b>Tax Breakup:</b><br>";
        for (let k in taxMap) {
            taxHtml += `${k}% : ₹${this.f(taxMap[k])}<br>`;
        }

        taxBreakup.innerHTML = taxHtml;

        this.renderTotalsOnly();
    },

    // ================= UPDATE ONLY TOTAL COLUMN =================
    renderTotalsOnly: function () {

        const rows = invoiceBody.querySelectorAll("tr");

        rows.forEach((row, i) => {
            row.children[3].innerText = "₹" + this.f(this.items[i].total);
        });
    },

    // ================= SAVE =================
    save: async function () {

        const payload = {
            id: this.billId,
            bill_date: billDate.value,
            customer_name: customerName.value,
            phone_no: phoneNo.value,
            items: this.items
        };

        const res = await api.post("/bills/update-full", payload);

        if (res.success) {
            alert("Saved");
        } else {
            alert("Save failed");
        }
    },

    f: function (v) {
        return parseFloat(v || 0).toFixed(2);
    }
};