window.Auth = {

    init: async function () {

        console.log(
            "INIT: Auth"
        );

        await this.loadFirms();
    },

    loadFirms:
        async function () {

            const ddl =
                document.getElementById(
                    "loginFirm"
                );

            if (!ddl)
                return;

            const res =
                await api.get(
                    "/firms"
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

            const def =
                res.data.find(
                    x => x.is_default
                );

            if (def) {

                ddl.value =
                    def.id;
            }
        },

    login:
        async function () {

            const username =
                document
                    .getElementById(
                        "username"
                    )
                    .value
                    .trim();

            const password =
                document
                    .getElementById(
                        "password"
                    )
                    .value;

            const firmId =
                parseInt(
                    document
                        .getElementById(
                            "loginFirm"
                        )
                        .value
                );

            const loginRes =
                await api.post(
                    "/users/login",
                    {
                        username,
                        password
                    }
                );

            if (!loginRes.success) {

                alert(
                    loginRes.message
                );

                return;
            }

            // Validate user-firm assignment

            const firmsRes =
                await api.get(

                    `/users/firms?userId=${loginRes.data.id}`
                );

            if (
                !firmsRes.success
            ) {

                alert(
                    firmsRes.message
                );

                return;
            }

            const selectedFirm =
                firmsRes.data.find(
                    x =>
                        x.id ==
                        firmId
                );

            if (
                !selectedFirm
            ) {

                alert(
                    "You are not assigned to selected firm."
                );

                return;
            }

            const sessionRes =
                await api.get(

                    `/users/session` +
                    `?userId=${loginRes.data.id}` +
                    `&firmId=${firmId}`
                );

            if (
                !sessionRes.success
            ) {

                alert(
                    sessionRes.message
                );

                return;
            }

            const permRes =
                await api.get(

                    `/permissions/current` +
                    `?userId=${loginRes.data.id}` +
                    `&firmId=${firmId}`
                );

            if (
                !permRes.success
            ) {

                alert(
                    permRes.message
                );

                return;
            }

            Core.currentUser = {

                id:
                    loginRes.data.id,

                username:
                    loginRes.data.username
            };

            Core.activeFirmId =
                firmId;

            Core.activeFirm =
                selectedFirm;

            Core.permissions =
                permRes.data;

            await Core.loadFirmSettings();

            Core.saveSession();

            await Shell.init();

            loadPage(
                "auth/welcome.html"
            );
        },

    logout: function () {

        Core.clearSession();

        location.reload();
    }
};