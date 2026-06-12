// ===============================
// INIT
// ===============================

async function initUoms() {
    await loadUoms();
}


// ===============================
// LOAD
// ===============================

async function loadUoms() {
    try {
        const res = await api.get("/uoms");
        const list = res.data || [];

        let html = "";

        list.forEach(u => {
            html += `
            <tr>
                <td>${u.id}</td>

                <td>
                    <span id="text-${u.id}">${u.description}</span>
                    <input id="edit-${u.id}" class="form-control"
                           value="${u.description}" style="display:none;">
                </td>

                <td>
                    <button class="btn btn-primary btn-sm"
                        onclick="editUom(${u.id})">
                        Edit
                    </button>

                    <button class="btn btn-success btn-sm"
                        onclick="saveUom(${u.id})"
                        id="save-${u.id}"
                        style="display:none;">
                        Save
                    </button>

                    <button class="btn btn-danger btn-sm"
                        onclick="deleteUom(${u.id})">
                        Delete
                    </button>
                </td>
            </tr>
            `;
        });

        const el = $("uomList");
        if (el) el.innerHTML = html;

    } catch (err) {
        console.error(err);
        showError("Failed to load UOMs");
    }
}


// ===============================
// ADD
// ===============================

async function addUom() {
    const desc = $("uomDesc").value.trim();

    if (!desc) return showError("Enter UOM");

    try {
        await api.post("/uoms/add", {
            description: desc
        });

        $("uomDesc").value = "";

        loadUoms();

    } catch (err) {
        console.error(err);
        showError("Failed to add UOM");
    }
}


// ===============================
// EDIT MODE
// ===============================

function editUom(id) {
    $(`text-${id}`).style.display = "none";
    $(`edit-${id}`).style.display = "block";
    $(`save-${id}`).style.display = "inline";
}


// ===============================
// SAVE UPDATE
// ===============================

async function saveUom(id) {
    const desc = $(`edit-${id}`).value.trim();

    if (!desc) return showError("Enter value");

    try {
        await api.post(`/uoms/update?id=${id}`, {
            description: desc
        });

        loadUoms();

    } catch (err) {
        console.error(err);
        showError("Update failed");
    }
}


// ===============================
// DELETE
// ===============================

async function deleteUom(id) {
    if (!confirm("Delete this UOM?")) return;

    try {
        await api.delete(`/uoms/delete?id=${id}`);
        loadUoms();

    } catch (err) {
        console.error(err);
        showError("Delete failed");
    }
}