window.Taxes = {

    // ================= INIT =================
    init: async function () {
        console.log("INIT: Taxes");

        await this.loadTaxList();

        // bind add button
        const btn = document.getElementById("btnAddTax");
        if (btn) {
            btn.onclick = () => this.addTax();
        }
    },

    // ================= LOAD =================
    loadTaxList: async function () {
        try {
            const res = await window.api.get("/taxes");

            console.log("TAX RAW:", res);

            const list = (res && res.success && Array.isArray(res.data))
                ? res.data
                : [];

            let html = "";

            list.forEach(t => {
                html += `
                <tr>
                    <td>${t.id}</td>

                    <td>
                        <span id="text-${t.id}">${t.description}</span>
                        <input id="edit-${t.id}" class="form-control"
                               value="${t.description}" style="display:none;">
                    </td>

                    <td>
                        <span id="ptext-${t.id}">${t.percentage}</span>
                        <input id="pedit-${t.id}" class="form-control"
                               value="${t.percentage}" style="display:none;">
                    </td>

                    <td>
                        <button class="btn btn-primary btn-sm"
                            onclick="Taxes.editTax(${t.id})">
                            Edit
                        </button>

                        <button class="btn btn-success btn-sm"
                            onclick="Taxes.saveTax(${t.id})"
                            id="save-${t.id}"
                            style="display:none;">
                            Save
                        </button>

                        <button class="btn btn-danger btn-sm"
                            onclick="Taxes.deleteTax(${t.id})">
                            Delete
                        </button>
                    </td>
                </tr>`;
            });

            const el = document.getElementById("taxList");
            if (el) el.innerHTML = html;

        } catch (err) {
            console.error(err);
            showError("Failed to load taxes");
        }
    },

    // ================= ADD =================
    addTax: async function () {
        const desc = document.getElementById("taxDesc").value.trim();
        const percent = parseFloat(document.getElementById("taxPercent").value);
       
        if (!desc) return showError("Enter description");
        if (isNaN(percent)) return showError("Enter valid percentage");

        try {
            console.log("in tax add");
            await window.api.post("/taxes/add", {
                description: desc,
                gst_percent: percent
            });

            document.getElementById("taxDesc").value = "";
            document.getElementById("taxPercent").value = "";

            await this.loadTaxList();

        } catch (err) {
            console.error(err);
            showError("Failed to add tax");
        }
    },

    // ================= EDIT =================
    editTax: function (id) {
        document.getElementById(`text-${id}`).style.display = "none";
        document.getElementById(`edit-${id}`).style.display = "block";

        document.getElementById(`ptext-${id}`).style.display = "none";
        document.getElementById(`pedit-${id}`).style.display = "block";

        document.getElementById(`save-${id}`).style.display = "inline";
    },

    // ================= SAVE =================
    saveTax: async function (id) {
        const desc = document.getElementById(`edit-${id}`).value.trim();
        const percent = parseFloat(document.getElementById(`pedit-${id}`).value);

        if (!desc) return showError("Enter description");
        if (isNaN(percent)) return showError("Invalid percentage");

        try {
            await window.api.post(`/taxes/update?id=${id}`, {
                description: desc,
                gst_percent: percent
            });

            await this.loadTaxList();

        } catch (err) {
            console.error(err);
            showError("Update failed");
        }
    },

    // ================= DELETE =================
    deleteTax: async function (id) {
        if (!confirm("Delete this tax?")) return;

        try {
            await window.api.delete(`/taxes/delete?id=${id}`);
            await this.loadTaxList();

        } catch (err) {
            console.error(err);
            showError("Delete failed");
        }
    }
};