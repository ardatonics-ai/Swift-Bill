window.Security = {

    selectedId: 0,

    // =====================================
    // INIT
    // =====================================

    init: async function () {

        if (
            !Core.hasPermission(
                "roles_view"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }

        btnSecuritySave.onclick =
            () => this.save();

        ddlSecurityMode.onchange =
            () => this.load();

        await this.load();
    },
    // =====================================
    // LOAD
    // =====================================

    load: async function () {

        const mode =
            ddlSecurityMode.value;

        if (mode === "roles") {

            await this.loadRoles();
            return;
        }

        if (mode === "role_permissions") {

            await this.loadRolePermissions();
            return;
        }

        if (mode === "user_assignments") {

            await this.loadUserAssignments();
            return;
        }
    },

    // =====================================
    // ROLES
    // =====================================

    loadRoles: async function () {

        // Sections
        this.showRolesMode();

        rolesSection.style.display =
            "";

        rolePermissionsSection.style.display =
            "none";

        userAssignmentsSection.style.display =
            "none";

        // Controls

        lblSecurityText.innerText =
            "Role Description";

        txtSecurityDescription.style.display =
            "";

        permissionContainer.innerHTML =
            "";

        const res =
            await api.get(
                "/security/roles"
            );

        if (!res.success)
            return;

        // ================= GRID =================

        securityTableBody.innerHTML = "";

        // ================= COMBO =================

        //ddlSecurityValue.innerHTML =
        //    `<option value="">Select...</option>`;
        ddlSecurityValue.innerHTML =
                    `
        <option value="">
            -- New Role --
        </option>
        `;
        res.data.forEach(r => {

            // ---------- GRID ----------

            const tr =
                document.createElement("tr");

            tr.innerHTML = `
            <td>${r.id}</td>
            <td>${r.description}</td>
            <td>${r.is_system ? "Yes" : "No"}</td>
            <td>

                ${r.is_system
                    ? ""
                    :
                    `<button
                        class="btn btn-sm btn-danger"
                        onclick="Security.deleteRole(${r.id})">
                        X
                    </button>`
                }

            </td>
        `;

            tr.onclick =
                () => {

                    if (
                        ddlSecurityMode.value ===
                        "roles"
                    ) {
                        this.selectRole(r);
                    }
                };

            securityTableBody
                .appendChild(tr);

            // ---------- COMBO ----------

            ddlSecurityValue.innerHTML +=
                `
            <option value="${r.id}">
                ${r.description}
            </option>
            `;
        });

        ddlSecurityValue.onchange =
            () => {

                if (!ddlSecurityValue.value) {

                    this.clear();
                    return;
                }

                const roleId =
                    parseInt(
                        ddlSecurityValue.value
                    );

                const role =
                    res.data.find(
                        x => x.id === roleId
                    );

                if (role)
                    this.selectRole(role);
            };

        this.clear();
    },

    selectRole: function (r) {
        const isSystem =
            r.is_system === 1;

        txtSecurityDescription.disabled =
            isSystem;

        btnSecuritySave.disabled =
            isSystem;

        this.selectedId =
            r.id;

        ddlSecurityValue.value =
            r.id;

        txtSecurityDescription.value =
            r.description;
    },
    // =====================================
    // NEW
    // =====================================

    clear: function () {

        this.selectedId = 0;

        ddlSecurityValue.value = "";

        txtSecurityDescription.value = "";

        txtSecurityDescription.focus();
    },
    // =====================================
    // SAVE
    // =====================================

    save: async function () {

        if (
            ddlSecurityMode.value ===
            "roles"
        ) {

            if (
                !Core.hasPermission(
                    "roles_edit"
                )
            ) {
                alert(
                    "Access denied"
                );

                return;
            }
        }

    
        if (
            ddlSecurityMode.value ===
            "role_permissions"
        ) {
            await this.saveRolePermissions();
            return;
        }
        if (
            ddlSecurityMode.value ===
            "user_assignments"
        ) {
            await this.saveUserAssignment();
            return;
        }
        if (
            ddlSecurityMode.value !==
            "roles"
        )
            return;

        const description =
            txtSecurityDescription
                .value
                .trim();

        if (!description) {

            alert(
                "Enter role description"
            );

            return;
        }

        let url =
            "/security/roles/add";

        if (
            this.selectedId > 0
        ) {

            url =
                "/security/roles/update";
        }

        const payload = {

            id:
                this.selectedId,

            description:
                description
        };

        const res =
            await api.post(
                url,
                payload
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        await this.loadRoles();

        alert(
            "Saved"
        );
    },

    saveRolePermissions:
        async function () {
            if (
                !Core.hasPermission(
                    "roles_edit"
                )
            ) {
                alert(
                    "Access denied"
                );

                return;
            }
            const roleId =
                parseInt(
                    ddlSecurityValue.value
                );

            const permissions =
                [];

            document
                .querySelectorAll(
                    ".permission-check:checked"
                )
                .forEach(x => {

                    permissions.push(
                        x.value
                    );
                });

            const res =
                await api.post(
                    "/security/rolepermissions/save",
                    {
                        role_id: roleId,
                        permissions: permissions
                    }
                );

            if (!res.success) {
                alert(
                    res.message
                );
                return;
            }

            alert(
                "Permissions Saved"
            );
        },
    loadUserAssignments:
        async function () {
            this.showUserAssignmentsMode();

            lblSecurityText.innerText =
                "Assignment";

            const users =
                await api.get(
                    "/security/users"
                );

            const firms =
                await api.get(
                    "/firms"
                );

            const roles =
                await api.get(
                    "/security/roles"
                );

            ddlAssignUser.innerHTML = "";
            ddlAssignFirm.innerHTML = "";
            ddlAssignRole.innerHTML = "";

            users.data.forEach(x => {

                ddlAssignUser.innerHTML +=
                    `
            <option value="${x.id}">
                ${x.username}
            </option>
            `;
            });

            firms.data.forEach(x => {

                ddlAssignFirm.innerHTML +=
                    `
            <option value="${x.id}">
                ${x.firm_name}
            </option>
            `;
            });

            roles.data.forEach(x => {

                ddlAssignRole.innerHTML +=
                    `
            <option value="${x.id}">
                ${x.description}
            </option>
            `;
            });

            await this.loadAssignmentGrid();
        },
    loadAssignmentGrid:
        async function () {
            const res =
                await api.get(
                    "/security/userroles"
                );

            if (!res.success)
                return;

            assignmentTableBody.innerHTML =
                "";

            res.data.forEach(x => {

                const tr =
                    document.createElement("tr");

                tr.style.cursor =
                    "pointer";

                tr.innerHTML =
                    `
<td>${x.username}</td>
<td>${x.firm_name}</td>
<td>${x.role_name}</td>

<td>

    <button
        class="btn btn-sm btn-danger">

        X

    </button>

</td>
`;

                tr.onclick = () => {

                    ddlAssignUser.value =
                        x.user_id;

                    ddlAssignFirm.value =
                        x.firm_id;

                    ddlAssignRole.value =
                        x.role_id;
                };

                tr.querySelector("button")
                    .onclick = (e) => {

                        e.stopPropagation();

                        Security.deleteAssignment(
                            x.user_id,
                            x.firm_id
                        );
                    };

                assignmentTableBody
                    .appendChild(tr);
            });
        },

    saveUserAssignment:
        async function () {
            if (
                !Core.hasPermission(
                    "roles_edit"
                )
            ) {
                alert(
                    "Access denied"
                );

                return;
            }
            if (
                !ddlAssignUser.value ||
                !ddlAssignFirm.value ||
                !ddlAssignRole.value
            ) {
                alert(
                    "Select User, Firm and Role"
                );

                return;
            }
            const res =
                await api.post(
                    "/security/userroles/save",
                    {
                        user_id:
                            parseInt(
                                ddlAssignUser.value
                            ),

                        firm_id:
                            parseInt(
                                ddlAssignFirm.value
                            ),

                        role_id:
                            parseInt(
                                ddlAssignRole.value
                            )
                    }
                );

            if (!res.success) {
                alert(
                    res.message
                );
                return;
            }

            await this.loadAssignmentGrid();
            this.clearAssignment();
            alert(
                "Assignment Saved"
            );
        },
    deleteAssignment:
        async function (
            userId,
            firmId
        ) {
            if (
                !Core.hasPermission(
                    "roles_edit"
                )
            ) {
                alert(
                    "Access denied"
                );

                return;
            }
            if (
                !confirm(
                    "Delete Assignment?"
                )
            )
                return;

            const res =
                await api.delete(
                    `/security/userroles/delete?userId=${userId}&firmId=${firmId}`
                );

            if (!res.success) {
                alert(
                    res.message
                );
                return;
            }

            await this.loadAssignmentGrid();
            this.clearAssignment();
        },
    // =====================================
    // DELETE
    // =====================================

    remove: async function () {

        if (
            ddlSecurityMode.value !==
            "roles"
        )
            return;

        if (
            this.selectedId <= 0
        )
            return;

        if (
            !confirm(
                "Delete role?"
            )
        )
            return;

        const res =
            await api.delete(
                `/security/roles/delete?id=${this.selectedId}`
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        await this.loadRoles();

        alert(
            "Deleted"
        );
    },

    deleteRole: async function (id) {
        if (
            !Core.hasPermission(
                "roles_edit"
            )
        ) {
            alert(
                "Access denied"
            );

            return;
        }
        if (
            !confirm(
                "Delete role?"
            )
        )
            return;

        const res =
            await api.delete(
                `/security/roles/delete?id=${id}`
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        await this.loadRoles();
    },

    // =====================================
    // PLACEHOLDERS
    // =====================================

    loadRolePermissions: async function () {
        this.showRolePermissionsMode();
        rolesSection.style.display =
            "none";

        userAssignmentsSection.style.display =
            "none";

        rolePermissionsSection.style.display =
            "";

        lblSecurityText.innerText =
            "Selected Role";

        txtSecurityDescription.style.display =
            "none";

        ddlSecurityValue.innerHTML =
            "";

        const roles =
            await api.get(
                "/security/roles"
            );

        if (!roles.success)
            return;

        roles.data.forEach(r => {

            ddlSecurityValue.innerHTML +=
                `
            <option value="${r.id}">
                ${r.description}
            </option>
            `;
        });

        ddlSecurityValue.onchange =
            () => this.loadPermissionMatrix();

        await this.loadPermissionMatrix();
    },

    loadPermissionMatrix:
        async function () {

            const roleId =
                ddlSecurityValue.value;

            if (!roleId)
                return;

            const perms =
                await api.get(
                    "/security/permissions"
                );

            const assigned =
                await api.get(
                    `/security/rolepermissions?roleId=${roleId}`
                );

            if (
                !perms.success ||
                !assigned.success
            )
                return;

            permissionContainer.innerHTML =
                "";

            perms.data.forEach(p => {

                const checked =
                    assigned.data.includes(
                        p.permission_key
                    )
                        ? "checked"
                        : "";

                permissionContainer.innerHTML +=
                    `
            <div class="col-md-4">

                <div class="form-check">

                    <input
                        class="form-check-input permission-check"
                        type="checkbox"
                        value="${p.permission_key}"
                        ${checked}
                    >

                    <label
                        class="form-check-label">

                        ${p.permission_key}

                    </label>

                </div>

            </div>
            `;
            });
        },

    //loadUserAssignments: function () {
       
    //        securityTableBody.innerHTML =
    //            `
    //        <tr>
    //            <td colspan="3">
    //                User Assignments
    //                (Coming Next)
    //            </td>
    //        </tr>
    //        `;

    //        txtSecurityDescription.value =
    //            "";

    //        //btnSecurityDelete.disabled =
    //        //    true;
    //    },

    showRolesMode: function () {

        rolesSection.style.display = "";

        rolePermissionsSection.style.display =
            "none";

        userAssignmentsSection.style.display =
            "none";

        txtSecurityDescription.style.display =
            "";

        lblSecurityText.innerText =
            "Role Description";

        btnSecuritySave.style.display =
            "";

        permissionContainer.innerHTML =
            "";

        ddlSecurityValue.parentElement.style.display =
            "";

        txtSecurityDescription.parentElement.style.display =
            "";
    },

    showRolePermissionsMode:function () {

            rolesSection.style.display =
                "none";

            rolePermissionsSection.style.display =
                "";

            userAssignmentsSection.style.display =
                "none";

            txtSecurityDescription.style.display =
                "none";

            lblSecurityText.innerText =
                "Selected Role";

            btnSecuritySave.style.display =
                "";

            securityTableBody.innerHTML =
            "";

        ddlSecurityValue.parentElement.style.display =
            "";

        txtSecurityDescription.parentElement.style.display =
            "none";
        },

    showUserAssignmentsMode: function () {

            rolesSection.style.display =
                "none";

            rolePermissionsSection.style.display =
                "none";

            userAssignmentsSection.style.display =
                "";

            txtSecurityDescription.style.display =
                "none";

            lblSecurityText.innerText =
                "Assignment";

            btnSecuritySave.style.display =
                "";

            permissionContainer.innerHTML =
            "";

        ddlSecurityValue.parentElement.style.display =
            "none";

        txtSecurityDescription.parentElement.style.display =
            "none";
        },

    clearAssignment: function () {

        ddlAssignUser.selectedIndex = 0;

        ddlAssignFirm.selectedIndex = 0;

        ddlAssignRole.selectedIndex = 0;
    },


};