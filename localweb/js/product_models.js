window.ProductModels = {

    init: async function () {

        document
            .getElementById("btnAddModel")
            .onclick = () => this.add();

        await this.load();
    },

    load: async function () {

        const res =
            await api.get(
                `/product-models?firmId=${Core.activeFirmId}`
            );

        if (!res.success)
            return;

        let html = "";

        res.data.forEach(x => {

            html += `
            <tr id="row-${x.id}">

                <td>${x.id}</td>

                <td>${x.description}</td>

                <td>
                    ${x.is_active ? "Yes" : "No"}
                </td>

                <td>

                    <button
                        class="btn btn-warning btn-sm"
                        onclick="ProductModels.edit(
                            ${x.id},
                            '${x.description.replace(/'/g, "\\'")}',
                            ${x.is_active}
                        )">
                        Edit
                    </button>

                    <button
                        class="btn btn-danger btn-sm"
                        onclick="ProductModels.delete(${x.id})">
                        Delete
                    </button>

                </td>

            </tr>`;
        });

        document
            .getElementById("modelList")
            .innerHTML = html;
    },

    add: async function () {

        const desc =
            document
                .getElementById("txtModel")
                .value
                .trim();

        if (!desc)
            return;

        const payload = {

            firm_id:
                Core.activeFirmId,

            description:
                desc
        };

        const res =
            await api.post(
                "/product-models/add",
                payload
            );

        if (!res.success) {

            alert(res.message);
            return;
        }

        document
            .getElementById("txtModel")
            .value = "";

        await this.load();
    },

    edit: function (
        id,
        description,
        active
    ) {

        const row =
            document.getElementById(
                `row-${id}`
            );

        row.innerHTML = `

            <td>${id}</td>

            <td>

                <input
                    id="editDesc-${id}"
                    class="form-control"
                    value="${description}">

            </td>

            <td>

                <input
                    type="checkbox"
                    id="editActive-${id}"
                    ${active ? "checked" : ""}>

            </td>

            <td>

                <button
                    class="btn btn-success btn-sm"
                    onclick="ProductModels.update(${id})">
                    Save
                </button>

                <button
                    class="btn btn-secondary btn-sm"
                    onclick="ProductModels.load()">
                    Cancel
                </button>

            </td>
        `;
    },

    update: async function (id) {

        const payload = {

            id: id,

            firm_id:
                Core.activeFirmId,

            description:
                document.getElementById(
                    `editDesc-${id}`
                ).value,

            is_active:
                document.getElementById(
                    `editActive-${id}`
                ).checked
        };

        const res =
            await api.post(
                "/product-models/update",
                payload
            );

        if (!res.success) {

            alert(res.message);
            return;
        }

        await this.load();
    },

    delete: async function (id) {

        if (!confirm("Delete Model ?"))
            return;

        await api.delete(
            `/product-models/delete?id=${id}`
        );

        await this.load();
    }
};