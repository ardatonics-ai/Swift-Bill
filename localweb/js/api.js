// ================= BASE CONFIG =================
(function () {

    const BASE_URL = "http://localhost:5000";

    // Ensure single global namespace
    window.api = {
        // ================= GET =================
        get: async function (url) {
            try {
                const fullUrl = BASE_URL + url;

                console.log("API GET →", fullUrl);

                const res = await fetch(fullUrl);

                console.log("STATUS:", res.status);

                const text = await res.text();

                console.log("RAW RESPONSE:", text);

                if (!text) {
                    console.warn("Empty response");
                    return null;
                }

                try {
                    return JSON.parse(text);
                } catch (jsonErr) {
                    console.error("JSON PARSE ERROR:", jsonErr);
                    return {
                        success: false,
                        message: "Invalid JSON response",
                        raw: text
                    };
                }

            } catch (err) {
                console.error("API GET ERROR:", err);
                throw err;
            }
        },

        // ================= POST =================
        post: async function (url, data) {
            try {
                const fullUrl = BASE_URL + url;

                console.log("API POST →", fullUrl, data);

                const res = await fetch(fullUrl, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(data)
                });

                console.log("STATUS:", res.status);

                const text = await res.text();

                console.log("RAW RESPONSE:", text);

                if (!text) return null;

                return JSON.parse(text);

            } catch (err) {
                console.error("API POST ERROR:", err);
                throw err;
            }
        },

        // ================= DELETE =================
        delete: async function (url) {
            try {
                const fullUrl = BASE_URL + url;

                console.log("API DELETE →", fullUrl);

                const res = await fetch(fullUrl, {
                    method: "DELETE"
                });

                console.log("STATUS:", res.status);

                const text = await res.text();

                console.log("RAW RESPONSE:", text);

                if (!text) return null;

                return JSON.parse(text);

            } catch (err) {
                console.error("API DELETE ERROR:", err);
                throw err;
            }
        }
    };

    // ================= LOAD CONFIRM =================
    console.log("✅ API MODULE LOADED");

})();