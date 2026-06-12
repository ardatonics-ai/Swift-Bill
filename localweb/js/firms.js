window.Firms = {

    init: function () {

        console.log("INIT: Firms");

        this.load();
    },

    load: async function () {

        const res = await api.get("/firms");

        if (!res.success) return;

        let html = "";

        res.data.forEach(x => {

            html += `
            <tr>

                <td>${x.firm_name}</td>
                <td>${x.gst_no || ""}</td>
                <td>${x.phone || ""}</td>

                <td>${x.is_default ? "Yes" : ""}</td>

                <td>${x.is_active ? "Yes" : ""}</td>

                <td>

                    <button
                        class="btn btn-warning btn-sm"
                        onclick="Firms.edit(${x.id})">
                        Edit
                    </button>

                    <button
                        class="btn btn-danger btn-sm"
                        onclick="Firms.delete(${x.id})">
                        Delete
                    </button>

                </td>

            </tr>`;
        });

        document.getElementById("firmList").innerHTML = html;
    },

    edit: async function (id) {

        const res = await api.get(`/firms/get?id=${id}`);

        if (!res.success) return;

        const x = res.data;

        firmId.value = x.id;
        txtFirmName.value = x.firm_name;
        txtGSTNo.value = x.gst_no || "";
        txtPhone.value = x.phone || "";
        txtEmail.value = x.email || "";
        txtAddress.value = x.address || "";

        chkDefault.checked = x.is_default;
        chkActive.checked = x.is_active;
    },

    save: async function () {

        const payload = {

            id: parseInt(firmId.value || 0),

            firm_name: txtFirmName.value,

            gst_no: txtGSTNo.value,

            phone: txtPhone.value,

            email: txtEmail.value,

            address: txtAddress.value,

            is_default: chkDefault.checked,

            is_active: chkActive.checked
        };

        const url =
            payload.id > 0
                ? "/firms/update"
                : "/firms/add";

        const res = await api.post(url, payload);

        if (!res.success) {
            alert(res.message);
            return;
        }

        this.clear();
        this.load();
    },

    delete: async function (id) {

        if (!confirm("Delete firm ?"))
            return;

        await api.delete(`/firms/delete?id=${id}`);

        this.load();
    },

    clear: function () {

        firmId.value = "";

        txtFirmName.value = "";
        txtGSTNo.value = "";
        txtPhone.value = "";
        txtEmail.value = "";
        txtAddress.value = "";

        chkDefault.checked = false;
        chkActive.checked = true;
    }
};