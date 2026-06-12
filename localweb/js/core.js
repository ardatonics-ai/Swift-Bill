window.Core = {

    activeFirmId: null,
    activeFirm: null,
   

    activeFYId: null,
    activeFY: null,

    currentUser: null,

    firmSettings: {},

    permissions: {},

    waitFor: function (id, timeout = 1200) {
        return new Promise((resolve) => {

            const start = Date.now();

            const check = () => {

                const el = document.getElementById(id);

                if (el)
                    return resolve(el);

                if (Date.now() - start > timeout) {
                    console.warn("Core.waitFor timeout:", id);
                    return resolve(null);
                }

                requestAnimationFrame(check);
            };

            check();
        });
    },
    refreshActiveModule: function () {

        if (!window.currentModule)
            return;

        loadPage(window.currentModule);
    },
    safeInit: async function (requiredIds, initFn) {

        if (!requiredIds || requiredIds.length === 0) {
            initFn();
            return;
        }

        for (let id of requiredIds) {

            const el = await this.waitFor(id);

            if (!el) {
                console.warn("Skipping init, missing:", id);
                return;
            }
        }

        initFn();
    },
    loadFirmSettings: async function () {

        if (!this.activeFirmId)
            return;

        const res =
            await api.get(
                `/settings/firm?firmId=${this.activeFirmId}`
            );

        if (!res.success)
            return;

        const s = {};

        res.data.forEach(x => {

            s[x.setting_key] =
                x.setting_value;
        });

        this.firmSettings = s;
    },
    loadPermissions: async function () {

        if (!this.activeFirmId)
            return;

        if (!this.currentUser)
            return;

        const res =
            await api.get(
                `/permissions/current?userId=${this.currentUser.id}&firmId=${this.activeFirmId}`
            );

        if (!res.success)
            return;

        this.permissions =
            res.data || {};
    },
    hasPermission: function (key) {

        return this.permissions[key] === true;
    },
    restoreSession: async function () {

        const raw =
            sessionStorage.getItem(
                "session"
            );

        if (!raw)
            return false;

        try {

            const session =
                JSON.parse(raw);

            window.session =
                session;

            this.currentUser = {

                id: session.userId,

                username:
                    session.username
            };

            this.activeFirmId =
                session.firmId;

            this.activeFirm = {

                id:
                    session.firmId,

                firm_name:
                    session.firmName
            };

            this.permissions =
                session.permissions || {};

            await this.loadFirmSettings();

            return true;
        }
        catch {

            sessionStorage.clear();

            return false;
        }
    },

    saveSession: function () {

        const session = {

            userId:
                this.currentUser.id,

            username:
                this.currentUser.username,

            firmId:
                this.activeFirmId,

            firmName:
                this.activeFirm?.firm_name,

            permissions:
                this.permissions
        };

        window.session =
            session;

        sessionStorage.setItem(
            "session",
            JSON.stringify(session)
        );
    },

    clearSession: function () {

        window.session = null;

        this.currentUser = null;

        this.activeFirmId = null;

        this.activeFirm = null;

        this.permissions = {};

        this.firmSettings = {};

        sessionStorage.clear();
    },

};