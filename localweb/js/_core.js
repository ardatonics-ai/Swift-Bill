window.Core = {

    waitFor: function (id, timeout = 1000) {
        return new Promise((resolve) => {
            const start = Date.now();

            const check = () => {
                const el = document.getElementById(id);
                if (el) return resolve(el);

                if (Date.now() - start > timeout) {
                    console.warn("Element not found:", id);
                    return resolve(null);
                }

                requestAnimationFrame(check);
            };

            check();
        });
    },

    safeInit: async function (requiredIds, initFn) {
        for (let id of requiredIds) {
            const el = await this.waitFor(id);
            if (!el) return;
        }
        initFn();
    }
};
// ======================================
// ACTIVE FIRM CONTEXT
// ======================================

window.Core.activeFirmId = null;
window.Core.activeFirm = null;

window.Core.loadDefaultFirm = async function () {

    try {

        const res = await api.get("/firms/default");

        if (!res.success)
            return false;

        Core.activeFirmId = res.data.id;
        Core.activeFirm = res.data;

        console.log("Default Firm:", res.data);

        return true;

    } catch (e) {

        console.error(e);

        return false;
    }
};

window.Core.setFirm = async function (firmId) {

    try {

        const res = await api.get(`/firms/get?id=${firmId}`);

        if (!res.success)
            return false;

        Core.activeFirmId = res.data.id;
        Core.activeFirm = res.data;

        window.dispatchEvent(
            new CustomEvent("firmChanged", {
                detail: res.data
            })
        );

        return true;

    } catch (e) {

        console.error(e);

        return false;
    }
};