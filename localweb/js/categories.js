window.Categories = {

    init: async function () {

        document
            .getElementById("btnAddCategory")
            .onclick = () => this.add();

        await this.load();
    },

    load: async function () {

        const res =
            await api.get(
                `/categories?firmId=${Core.activeFirmId}`
            );

        if (!res.success)
            return;

        let html = "";

        res.data.forEach(x => {

            html += `
            <tr id="row-${x.id}">

                <td>${x.id}</td>

                <td>
                    ${x.description}
                </td>

                <td>
                    ${x.is_active ? "Yes" : "No"}
                </td>

                <td>

                    <button
                        class="btn btn-warning btn-sm"
                        onclick="Categories.edit(
                            ${x.id},
                            '${x.description.replace(/'/g, "\\'")}',
                            ${x.is_active}
                        )">
                        Edit
                    </button>

                    <button
                        class="btn btn-danger btn-sm"
                        onclick="Categories.delete(${x.id})">
                        Delete
                    </button>

                </td>

            </tr>`;
        });

        document
            .getElementById("categoryList")
            .innerHTML = html;
    },

    add: async function () {

        const desc =
            document
                .getElementById("txtCategory")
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
                "/categories/add",
                payload
            );

        if (!res.success) {

            alert(res.message);
            return;
        }

        document
            .getElementById("txtCategory")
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
                    onclick="Categories.update(${id})">
                    Save
                </button>

                <button
                    class="btn btn-secondary btn-sm"
                    onclick="Categories.load()">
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
                "/categories/update",
                payload
            );

        if (!res.success) {

            alert(res.message);
            return;
        }

        await this.load();
    },

    delete: async function (id) {

        if (!confirm("Delete Category ?"))
            return;

        await api.delete(
            `/categories/delete?id=${id}`
        );

        await this.load();
    }
};