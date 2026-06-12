window.Users = {

    selectedId: 0,

    init: async function () {

        if (
            !Core.hasPermission(
                "users_view"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        btnUserSave.onclick =
            () => this.save();

        await this.load();
    },

    load: async function () {

        const res =
            await api.get(
                "/users"
            );

        if (!res.success)
            return;

        let html = "";

        res.data.forEach(u => {

            html += `
            <tr>

                <td>${u.id}</td>

                <td>${u.username}</td>

                <td>

                    <button
                        class="btn btn-sm btn-primary"
                        onclick="Users.edit(
                            ${u.id},
                            '${u.username}'
                        )">

                        Edit

                    </button>

                    ${Core.hasPermission(
                "users_delete"
            )
                    ?
                    `
                        <button
                            class="btn btn-sm btn-danger"
                            onclick="Users.delete(
                                ${u.id}
                            )">

                            Delete

                        </button>
                        `
                    :
                    ""
                }

                </td>

            </tr>
            `;
        });

        userList.innerHTML =
            html;
    },

    edit: function (
        id,
        username
    ) {

        if (
            !Core.hasPermission(
                "users_edit"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        this.selectedId =
            id;

        uName.value =
            username;

        uPass.value =
            "";
    },

    save: async function () {

        const isNew =
            this.selectedId === 0;

        if (
            isNew &&
            !Core.hasPermission(
                "users_create"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        if (
            !isNew &&
            !Core.hasPermission(
                "users_edit"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        const data = {

            id:
                this.selectedId,

            username:
                uName.value.trim(),

            password:
                uPass.value.trim()
        };

        if (
            !data.username
        ) {
            alert(
                "Enter username"
            );

            return;
        }

        if (
            isNew &&
            !data.password
        ) {
            alert(
                "Enter password"
            );

            return;
        }

        const url =
            isNew
                ?
                "/users/add"
                :
                "/users/update";

        const res =
            await api.post(
                url,
                data
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        this.clear();

        await this.load();

        alert(
            "Saved"
        );
    },

    delete: async function (
        id
    ) {

        if (
            !Core.hasPermission(
                "users_delete"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        if (
            !confirm(
                "Delete user?"
            )
        )
            return;

        const res =
            await api.delete(
                `/users/delete?id=${id}`
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        await this.load();
    },

    clear: function () {

        this.selectedId = 0;

        uName.value = "";

        uPass.value = "";
    }
};