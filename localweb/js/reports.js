window.Reports = {

    init: async function () {

        console.log(
            "INIT: Reports"
        );

        await this.load();

        ddlReportType.onchange =
            () => this.reportTypeChanged();

        btnPreviewReport.onclick =
            () => this.preview();
    },

    load: async function () {

        lblReportFirm.innerText =
            Core.activeFirm?.firm_name || "";

        lblReportFY.innerText =
            Core.activeFY?.description || "";

        this.reportTypeChanged();
    },

    reportTypeChanged: function () {

        const type =
            ddlReportType.value;

        ddlReportMode.innerHTML = "";

        if (type === "sales") {

            ddlReportMode.innerHTML =
                `
                <option value="bill">
                    Bill Wise
                </option>

                <option value="date">
                    Date Wise
                </option>

                <option value="month">
                    Month Wise
                </option>
                `;

            lblReportTitle.innerText =
                "Sales Register";
        }

        else if (type === "gst") {

            ddlReportMode.innerHTML =
                `
                <option value="summary">
                    Summary
                </option>
                `;

            lblReportTitle.innerText =
                "GST Summary";
        }

        else if (type === "payments") {

            ddlReportMode.innerHTML =
                `
                <option value="summary">
                    Summary
                </option>
                `;

            lblReportTitle.innerText =
                "Payment Summary";
        }

        else if (type === "deleted") {

            ddlReportMode.innerHTML =
                `
                <option value="audit">
                    Audit
                </option>
                `;

            lblReportTitle.innerText =
                "Deleted Bills";
        }

        else if (type === "activity") {

            ddlReportMode.innerHTML =
                `
                <option value="audit">
                    Audit
                </option>
                `;

            lblReportTitle.innerText =
                "User Activity";
        }

        this.updateCaption();
    },

    updateCaption: function () {

        lblReportSubTitle.innerText =
            `
            ${dtReportFrom.value || ""}
            ${dtReportTo.value
                ? " to " +
                dtReportTo.value
                : ""}
            `;
    },

    preview: async function () {

        const type =
            ddlReportType.value;

        if (type === "sales") {

            await this.previewSales();

            return;
        }

        alert(
            "Report not implemented yet"
        );
    },

    previewSales: async function () {

        const query =
            `?firmId=${Core.activeFirmId}` +
            `&financialYearId=${Core.activeFYId}` +
            `&mode=${ddlReportMode.value}` +
            `&from=${dtReportFrom.value}` +
            `&to=${dtReportTo.value}` +
            `&groupBy=${ddlGroupBy.value}` +
            `&orderBy=${ddlOrderBy.value}` +
            `&sort=${ddlSortDirection.value}`;

        const res =
            await api.get(
                "/reports/sales" +
                query
            );

        if (!res.success) {

            alert(
                res.message
            );

            return;
        }

        this.render(
            res.data
        );
    },

    render: function (data) {

        reportGridHead.innerHTML = "";
        reportGrid.innerHTML = "";

        reportSummaryPanel.innerHTML = "";

        if (!data)
            return;

        if (
            data.summary
        ) {

            reportSummaryPanel.innerHTML =
                `
                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">

                            <strong>
                                Count
                            </strong>

                            <div>
                                ${data.summary.count || 0}
                            </div>

                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">

                            <strong>
                                Taxable
                            </strong>

                            <div>
                                ${data.summary.taxable || 0}
                            </div>

                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">

                            <strong>
                                GST
                            </strong>

                            <div>
                                ${data.summary.gst || 0}
                            </div>

                        </div>
                    </div>
                </div>

                <div class="col-md-3">
                    <div class="card">
                        <div class="card-body">

                            <strong>
                                Net
                            </strong>

                            <div>
                                ${data.summary.net || 0}
                            </div>

                        </div>
                    </div>
                </div>
                `;
        }

        if (
            !data.rows ||
            data.rows.length === 0
        )
            return;

        const cols =
            Object.keys(
                data.rows[0]
            );

        reportGridHead.innerHTML =
            `
            <tr>
                ${cols.map(x =>
                `<th>${x}</th>`
            ).join("")}
            </tr>
            `;

        data.rows.forEach(r => {

            const tr =
                document.createElement(
                    "tr"
                );

            tr.innerHTML =
                cols.map(x =>
                    `<td>${r[x] ?? ""}</td>`
                ).join("");

            reportGrid.appendChild(
                tr
            );
        });
    }
};