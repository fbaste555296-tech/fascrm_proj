using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ReportingAnalyticsForm : Form
    {
        private readonly string moduleKey;
        private readonly DatabaseService dbService = new DatabaseService();

        public ReportingAnalyticsForm() : this("View Analytics Dashboard")
        {
        }

        public ReportingAnalyticsForm(string moduleKey)
        {
            this.moduleKey = string.IsNullOrWhiteSpace(moduleKey) ? "View Analytics Dashboard" : moduleKey;
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvDetails);
            ConfigureModuleTitles();
        }

        private void ConfigureModuleTitles()
        {
            string tenantName = SessionContext.CurrentAccount?.TenantName ?? "TenantC";
            string displayTenant = tenantName == "All tenants" ? "All Tenants" : tenantName;

            lblDbBadge.Text = string.Format("\u25CF Connected: {0}", displayTenant);

            switch (moduleKey)
            {
                case "Generate Revenue Trend Report":
                    lblTitle.Text = "Revenue Trends Report";
                    lblSubtitle.Text = "Monthly billing and cash collection trends from customer service invoices.";
                    lblGridHeader.Text = "Underlying Invoices & Payment Ledger";
                    break;
                case "View Service Demand Reports":
                    lblTitle.Text = "Service Demand Reports";
                    lblSubtitle.Text = "Breakdown of customer service requests across Installation, Maintenance, and Repair.";
                    lblGridHeader.Text = "Service Job Demand Records";
                    break;
                case "Analyze Technician Performance":
                    lblTitle.Text = "Technician Performance Analytics";
                    lblSubtitle.Text = "Technician work order completion rates, specialties, and operational throughput.";
                    lblGridHeader.Text = "Technician Output & Completed Work Orders";
                    break;
                case "Track Customer Retention Metrics":
                    lblTitle.Text = "Customer Retention Metrics";
                    lblSubtitle.Text = "Customer loyalty standing, account retention ratios, and customer active base.";
                    lblGridHeader.Text = "Customer Roster & Loyalty Accounts";
                    break;
                default:
                    lblTitle.Text = "Executive Analytics Dashboard";
                    lblSubtitle.Text = "Real-time enterprise telemetry across revenue, service demand, and technician performance.";
                    lblGridHeader.Text = "Live Operational Service Activity Log";
                    break;
            }
        }

        private async void ReportingAnalyticsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadAnalyticsAsync();
        }

        private async void btnExportCsv_Click(object sender, EventArgs e)
        {
            string safeName = (lblTitle.Text ?? "Analytics_Report").Replace(" ", "_").Replace("&", "and");
            string fileName = string.Format("FAS_CRM_{0}_{1:yyyyMMdd_HHmm}.csv", safeName, DateTime.Now);
            if (UiTheme.ExportDataGridViewToCsv(dgvDetails, fileName))
            {
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "user",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Export Report CSV",
                    "Exported report: " + lblTitle.Text);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            try
            {
                await LoadAnalyticsAsync();
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        public async Task LoadAnalyticsAsync()
        {
            try
            {
                // Reset Chart
                chartAnalytics.Series.Clear();
                chartAnalytics.ChartAreas.Clear();
                chartAnalytics.Legends.Clear();
                chartAnalytics.Titles.Clear();

                var area = new ChartArea("MainArea")
                {
                    BackColor = Color.White
                };
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(241, 245, 249);
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(241, 245, 249);
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                area.AxisX.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                area.AxisY.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                chartAnalytics.ChartAreas.Add(area);

                var legend = new Legend("MainLegend")
                {
                    Docking = Docking.Top,
                    Alignment = StringAlignment.Far,
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular)
                };
                chartAnalytics.Legends.Add(legend);

                switch (moduleKey)
                {
                    case "Generate Revenue Trend Report":
                        await LoadRevenueTrendsAsync(area);
                        break;
                    case "View Service Demand Reports":
                        await LoadServiceDemandAsync(area);
                        break;
                    case "Analyze Technician Performance":
                        await LoadTechnicianStatsAsync(area);
                        break;
                    case "Track Customer Retention Metrics":
                        await LoadCustomerRetentionAsync(area);
                        break;
                    default:
                        await LoadExecutiveDashboardAsync(area);
                        break;
                }
            }
            catch (Exception ex)
            {
                lblSubtitle.Text = "Telemetry error: " + ex.Message;
                lblDbBadge.Text = "\u25CF Connection Warning";
                lblDbBadge.BackColor = Color.FromArgb(254, 226, 226);
                lblDbBadge.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private async Task LoadRevenueTrendsAsync(ChartArea area)
        {
            // 1. Load KPIs
            var kpiTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    ISNULL(SUM(CASE WHEN PaymentStatus = 'Paid' THEN TotalAmount ELSE 0 END), 0) AS PaidRevenue,
                    COUNT(*) AS TotalInvoices,
                    ISNULL(AVG(TotalAmount), 0) AS AvgInvoice,
                    ISNULL(CAST(ROUND(100.0 * SUM(CASE WHEN PaymentStatus = 'Paid' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0), 1) AS DECIMAL(5,1)), 0.0) AS PaidRate
                FROM Invoices");

            if (kpiTable.Rows.Count > 0)
            {
                var r = kpiTable.Rows[0];
                lblKpiTitle1.Text = "TOTAL PAID REVENUE";
                lblKpiVal1.Text = string.Format(CultureInfo.CreateSpecificCulture("en-PH"), "\u20B1{0:N2}", r["PaidRevenue"]);

                lblKpiTitle2.Text = "TOTAL INVOICES";
                lblKpiVal2.Text = string.Format("{0} Invoices", r["TotalInvoices"]);

                lblKpiTitle3.Text = "PAID SETTLEMENT RATE";
                lblKpiVal3.Text = string.Format("{0}%", r["PaidRate"]);

                lblKpiTitle4.Text = "AVG INVOICE AMOUNT";
                lblKpiVal4.Text = string.Format(CultureInfo.CreateSpecificCulture("en-PH"), "\u20B1{0:N2}", r["AvgInvoice"]);
            }

            // 2. Query monthly trend
            var trendTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    FORMAT(IssuedDate, 'yyyy-MM') AS [BillingMonth],
                    SUM(CASE WHEN PaymentStatus = 'Paid' THEN TotalAmount ELSE 0 END) AS PaidRevenue,
                    COUNT(*) AS InvoiceCount
                FROM Invoices
                GROUP BY FORMAT(IssuedDate, 'yyyy-MM')
                ORDER BY [BillingMonth] ASC");

            area.AxisX.Title = "Billing Month";
            area.AxisY.Title = "Paid Revenue (\u20B1)";
            area.AxisY2.Title = "Invoice Count";
            area.AxisY2.MajorGrid.Enabled = false;

            var seriesRevenue = new Series("Paid Revenue (\u20B1)")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(37, 99, 235), // Royal Blue
                IsValueShownAsLabel = true
            };
            seriesRevenue["PointWidth"] = "0.5";

            var seriesCount = new Series("Invoice Count")
            {
                ChartType = SeriesChartType.Spline,
                YAxisType = AxisType.Secondary,
                Color = Color.FromArgb(245, 158, 11), // Amber
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Color.FromArgb(180, 83, 9)
            };

            foreach (DataRow row in trendTable.Rows)
            {
                string month = Convert.ToString(row["BillingMonth"]);
                decimal rev = Convert.ToDecimal(row["PaidRevenue"]);
                int count = Convert.ToInt32(row["InvoiceCount"]);

                int pRev = seriesRevenue.Points.AddXY(month, rev);
                seriesRevenue.Points[pRev].Label = string.Format("\u20B1{0:N0}", rev);

                seriesCount.Points.AddXY(month, count);
            }

            chartAnalytics.Series.Add(seriesRevenue);
            chartAnalytics.Series.Add(seriesCount);

            // 3. Grid
            var gridTable = await dbService.ExecuteQueryAsync(@"
                SELECT TOP 50 
                    i.InvoiceId,
                    c.CustomerName,
                    a.ServiceType,
                    i.TotalAmount,
                    i.PaymentMethod,
                    i.PaymentStatus,
                    i.IssuedDate
                FROM Invoices i
                LEFT JOIN Customers c ON i.CustomerId = c.CustomerId
                LEFT JOIN ServiceAppointments a ON i.AppointmentId = a.AppointmentId
                ORDER BY i.IssuedDate DESC, i.InvoiceId DESC");

            dgvDetails.DataSource = gridTable;
            UiTheme.EnsureReadableColumnWidths(dgvDetails);
        }

        private async Task LoadServiceDemandAsync(ChartArea area)
        {
            // 1. Load KPIs
            var kpiTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    COUNT(*) AS TotalJobs,
                    ISNULL(SUM(CASE WHEN ServiceType = 'Installation' THEN 1 ELSE 0 END), 0) AS InstallationJobs,
                    ISNULL(SUM(CASE WHEN ServiceType = 'Maintenance' THEN 1 ELSE 0 END), 0) AS MaintenanceJobs,
                    ISNULL(SUM(CASE WHEN ServiceType = 'Repair' THEN 1 ELSE 0 END), 0) AS RepairJobs
                FROM ServiceAppointments");

            if (kpiTable.Rows.Count > 0)
            {
                var r = kpiTable.Rows[0];
                lblKpiTitle1.Text = "TOTAL SERVICE JOBS";
                lblKpiVal1.Text = string.Format("{0} Total", r["TotalJobs"]);

                lblKpiTitle2.Text = "INSTALLATION JOBS";
                lblKpiVal2.Text = string.Format("{0} Jobs", r["InstallationJobs"]);

                lblKpiTitle3.Text = "MAINTENANCE JOBS";
                lblKpiVal3.Text = string.Format("{0} Jobs", r["MaintenanceJobs"]);

                lblKpiTitle4.Text = "REPAIR JOBS";
                lblKpiVal4.Text = string.Format("{0} Jobs", r["RepairJobs"]);
            }

            // 2. Query demand breakdown
            var demandTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    ServiceType,
                    COUNT(*) AS TotalJobs,
                    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedJobs,
                    SUM(CASE WHEN Status IN ('Pending', 'Confirmed', 'InProgress') THEN 1 ELSE 0 END) AS ActiveJobs
                FROM ServiceAppointments
                GROUP BY ServiceType
                ORDER BY TotalJobs DESC");

            area.AxisX.Title = "Service Category";
            area.AxisY.Title = "Total Service Jobs";

            var seriesJobs = new Series("Service Jobs Count")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            seriesJobs["PointWidth"] = "0.5";

            var seriesCompleted = new Series("Completed Work Orders")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 149, 93),
                IsValueShownAsLabel = true
            };
            seriesCompleted["PointWidth"] = "0.5";

            foreach (DataRow row in demandTable.Rows)
            {
                string type = Convert.ToString(row["ServiceType"]);
                int total = Convert.ToInt32(row["TotalJobs"]);
                int completed = Convert.ToInt32(row["CompletedJobs"]);

                int pTotal = seriesJobs.Points.AddXY(type, total);
                if (string.Equals(type, "Installation", StringComparison.OrdinalIgnoreCase))
                    seriesJobs.Points[pTotal].Color = Color.FromArgb(37, 99, 235);
                else if (string.Equals(type, "Maintenance", StringComparison.OrdinalIgnoreCase))
                    seriesJobs.Points[pTotal].Color = Color.FromArgb(16, 185, 129);
                else
                    seriesJobs.Points[pTotal].Color = Color.FromArgb(245, 158, 11);

                seriesCompleted.Points.AddXY(type, completed);
            }

            chartAnalytics.Series.Add(seriesJobs);
            chartAnalytics.Series.Add(seriesCompleted);

            // 3. Grid
            var gridTable = await dbService.ExecuteQueryAsync(@"
                SELECT TOP 50 
                    a.AppointmentId,
                    a.AppointmentCode,
                    c.CustomerName,
                    t.FullName AS AssignedTechnician,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    a.Status
                FROM ServiceAppointments a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                ORDER BY a.AppointmentId DESC");

            dgvDetails.DataSource = gridTable;
            UiTheme.EnsureReadableColumnWidths(dgvDetails);
        }

        private async Task LoadTechnicianStatsAsync(ChartArea area)
        {
            int? branchId = DatabaseService.GetEffectiveBranchFilter();
            bool hasBranch = branchId.HasValue;

            // 1. Load KPIs
            string kpiSql = @"
                SELECT 
                    COUNT(DISTINCT t.TechnicianId) AS TotalTechs,
                    SUM(CASE WHEN a.Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedJobs,
                    COUNT(a.AppointmentId) AS TotalJobs
                FROM Technicians t
                LEFT JOIN ServiceAppointments a ON t.TechnicianId = a.TechnicianId"
                + (hasBranch ? " WHERE t.BranchId = @BId" : "");

            var kpiTable = hasBranch
                ? await dbService.ExecuteQueryAsync(kpiSql, new SqlParameter("@BId", branchId.Value))
                : await dbService.ExecuteQueryAsync(kpiSql);

            if (kpiTable.Rows.Count > 0)
            {
                var r = kpiTable.Rows[0];
                int totalTechs = r["TotalTechs"] != DBNull.Value ? Convert.ToInt32(r["TotalTechs"]) : 0;
                int completed = r["CompletedJobs"] != DBNull.Value ? Convert.ToInt32(r["CompletedJobs"]) : 0;
                int totalJobs = r["TotalJobs"] != DBNull.Value ? Convert.ToInt32(r["TotalJobs"]) : 0;

                lblKpiTitle1.Text = "TOTAL TECHNICIANS";
                lblKpiVal1.Text = string.Format("{0} Specialists", totalTechs);

                lblKpiTitle2.Text = "TOTAL COMPLETED JOBS";
                lblKpiVal2.Text = string.Format("{0} Jobs", completed);

                lblKpiTitle3.Text = "AVG COMPLETED / TECH";
                lblKpiVal3.Text = totalTechs > 0 ? string.Format("{0:F1} Jobs", (double)completed / totalTechs) : "0 Jobs";

                lblKpiTitle4.Text = "FLEET COMPLETION RATE";
                lblKpiVal4.Text = totalJobs > 0 ? string.Format("{0:F1}%", (100.0 * completed) / totalJobs) : "0.0%";
            }

            // 2. Query technician performance (Top 10 Technicians)
            string techSql = @"
                SELECT * FROM (
                    SELECT TOP 10
                        t.FullName,
                        t.Specialization,
                        COUNT(a.AppointmentId) AS AssignedJobs,
                        SUM(CASE WHEN a.Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedJobs
                    FROM Technicians t
                    LEFT JOIN ServiceAppointments a ON t.TechnicianId = a.TechnicianId"
                + (hasBranch ? " WHERE t.BranchId = @BId" : "")
                + @" GROUP BY t.FullName, t.Specialization
                    ORDER BY CompletedJobs DESC, AssignedJobs DESC
                ) sub
                ORDER BY sub.CompletedJobs ASC, sub.AssignedJobs ASC";

            var techTable = hasBranch
                ? await dbService.ExecuteQueryAsync(techSql, new SqlParameter("@BId", branchId.Value))
                : await dbService.ExecuteQueryAsync(techSql);

            area.AxisX.Title = "Top Performing Technicians";
            area.AxisY.Title = "Completed Jobs Count";
            area.AxisX.Interval = 1;
            area.AxisX.IsLabelAutoFit = true;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            area.AxisX.MajorGrid.LineColor = Color.Transparent;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(241, 245, 249);
            area.AxisY.Interval = double.NaN;

            var seriesCompleted = new Series("Completed Jobs")
            {
                ChartType = SeriesChartType.Bar, // Horizontal Bar Chart
                Color = Color.FromArgb(16, 149, 93), // Emerald Green
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            seriesCompleted["PointWidth"] = "0.55";

            var seriesAssigned = new Series("Total Assigned")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.FromArgb(148, 163, 184), // Slate Gray
                IsValueShownAsLabel = false
            };
            seriesAssigned["PointWidth"] = "0.55";

            foreach (DataRow row in techTable.Rows)
            {
                string techName = Convert.ToString(row["FullName"]);
                int comp = row["CompletedJobs"] != DBNull.Value ? Convert.ToInt32(row["CompletedJobs"]) : 0;
                int assigned = row["AssignedJobs"] != DBNull.Value ? Convert.ToInt32(row["AssignedJobs"]) : 0;

                seriesCompleted.Points.AddXY(techName, comp);
                seriesAssigned.Points.AddXY(techName, assigned);
            }

            chartAnalytics.Series.Add(seriesAssigned);
            chartAnalytics.Series.Add(seriesCompleted);

            // 3. Grid
            string gridSql = @"
                SELECT 
                    t.TechnicianId,
                    t.FullName,
                    t.Specialization,
                    t.ContactNumber,
                    t.Status,
                    COUNT(a.AppointmentId) AS AssignedWorkOrders,
                    SUM(CASE WHEN a.Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedOrders
                FROM Technicians t
                LEFT JOIN ServiceAppointments a ON t.TechnicianId = a.TechnicianId"
                + (hasBranch ? " WHERE t.BranchId = @BId" : "")
                + @" GROUP BY t.TechnicianId, t.FullName, t.Specialization, t.ContactNumber, t.Status
                ORDER BY CompletedOrders DESC";

            var gridTable = hasBranch
                ? await dbService.ExecuteQueryAsync(gridSql, new SqlParameter("@BId", branchId.Value))
                : await dbService.ExecuteQueryAsync(gridSql);

            dgvDetails.DataSource = gridTable;
            UiTheme.EnsureReadableColumnWidths(dgvDetails);
        }

        private async Task LoadCustomerRetentionAsync(ChartArea area)
        {
            // 1. Load KPIs
            var kpiTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    COUNT(*) AS TotalCustomers,
                    ISNULL(SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveCustomers,
                    ISNULL(SUM(LoyaltyPoints), 0) AS TotalLoyaltyPoints,
                    ISNULL(CAST(ROUND(100.0 * SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0), 1) AS DECIMAL(5,1)), 0.0) AS RetentionRate
                FROM Customers");

            if (kpiTable.Rows.Count > 0)
            {
                var r = kpiTable.Rows[0];
                lblKpiTitle1.Text = "TOTAL REGISTERED CLIENTS";
                lblKpiVal1.Text = string.Format("{0} Clients", r["TotalCustomers"]);

                lblKpiTitle2.Text = "ACTIVE CLIENT ACCOUNTS";
                lblKpiVal2.Text = string.Format("{0} Active", r["ActiveCustomers"]);

                lblKpiTitle3.Text = "RETENTION RATIO";
                lblKpiVal3.Text = string.Format("{0}%", r["RetentionRate"]);

                lblKpiTitle4.Text = "TOTAL LOYALTY POINTS";
                lblKpiVal4.Text = string.Format("{0:N0} Pts", r["TotalLoyaltyPoints"]);
            }

            // 2. Query Segmentation
            var segmentTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    CASE WHEN IsActive = 1 THEN 'Active Clients' ELSE 'Inactive Clients' END AS Category,
                    COUNT(*) AS CustomerCount
                FROM Customers
                GROUP BY IsActive");

            area.AxisX.Enabled = AxisEnabled.False;
            area.AxisY.Enabled = AxisEnabled.False;

            var seriesDonut = new Series("Customer Segmentation")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true
            };
            seriesDonut["DoughnutRadius"] = "55";
            seriesDonut["PieLabelStyle"] = "Outside";

            foreach (DataRow row in segmentTable.Rows)
            {
                string cat = Convert.ToString(row["Category"]);
                int cnt = Convert.ToInt32(row["CustomerCount"]);

                int p = seriesDonut.Points.AddXY(cat, cnt);
                seriesDonut.Points[p].Label = cat + ": " + cnt + " (#PERCENT{P1})";
                seriesDonut.Points[p].LegendText = string.Format("{0} ({1})", cat, cnt);

                if (cat.StartsWith("Active"))
                    seriesDonut.Points[p].Color = Color.FromArgb(16, 149, 93);
                else
                    seriesDonut.Points[p].Color = Color.FromArgb(220, 38, 38);
            }

            chartAnalytics.Series.Add(seriesDonut);

            // 3. Grid
            var gridTable = await dbService.ExecuteQueryAsync(@"
                SELECT TOP 50 
                    CustomerId,
                    CustomerCode,
                    CustomerName,
                    ContactNumber,
                    EmailAddress,
                    LoyaltyPoints,
                    CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS AccountStatus,
                    CreatedAt
                FROM Customers
                ORDER BY CustomerId DESC");

            dgvDetails.DataSource = gridTable;
            UiTheme.EnsureReadableColumnWidths(dgvDetails);
        }

        private async Task LoadExecutiveDashboardAsync(ChartArea area)
        {
            // 1. Load Executive KPIs
            var revTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    ISNULL(SUM(CASE WHEN PaymentStatus = 'Paid' THEN TotalAmount ELSE 0 END), 0) AS TotalRevenue,
                    COUNT(*) AS TotalInvoices
                FROM Invoices");

            var apptTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    COUNT(*) AS TotalAppointments,
                    ISNULL(SUM(CASE WHEN Status IN ('Pending', 'Confirmed', 'InProgress') THEN 1 ELSE 0 END), 0) AS ActiveJobs,
                    ISNULL(CAST(ROUND(100.0 * SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0), 1) AS DECIMAL(5,1)), 0.0) AS CompletionRate
                FROM ServiceAppointments");

            var custTable = await dbService.ExecuteQueryAsync("SELECT COUNT(*) AS TotalCustomers FROM Customers");

            decimal totalRev = revTable.Rows.Count > 0 && revTable.Rows[0]["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(revTable.Rows[0]["TotalRevenue"]) : 0;
            int activeJobs = apptTable.Rows.Count > 0 && apptTable.Rows[0]["ActiveJobs"] != DBNull.Value ? Convert.ToInt32(apptTable.Rows[0]["ActiveJobs"]) : 0;
            decimal compRate = apptTable.Rows.Count > 0 && apptTable.Rows[0]["CompletionRate"] != DBNull.Value ? Convert.ToDecimal(apptTable.Rows[0]["CompletionRate"]) : 0;
            int totalCust = custTable.Rows.Count > 0 && custTable.Rows[0]["TotalCustomers"] != DBNull.Value ? Convert.ToInt32(custTable.Rows[0]["TotalCustomers"]) : 0;

            lblKpiTitle1.Text = "TOTAL PAID REVENUE";
            lblKpiVal1.Text = string.Format(CultureInfo.CreateSpecificCulture("en-PH"), "\u20B1{0:N2}", totalRev);

            lblKpiTitle2.Text = "ACTIVE SERVICE JOBS";
            lblKpiVal2.Text = string.Format("{0} Active", activeJobs);

            lblKpiTitle3.Text = "COMPLETION RATE";
            lblKpiVal3.Text = string.Format("{0}%", compRate);

            lblKpiTitle4.Text = "REGISTERED CLIENTS";
            lblKpiVal4.Text = string.Format("{0} Clients", totalCust);

            // 2. Chart: Demand by Service Category
            var demandTable = await dbService.ExecuteQueryAsync(@"
                SELECT 
                    ServiceType,
                    COUNT(*) AS TotalJobs,
                    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedJobs
                FROM ServiceAppointments
                GROUP BY ServiceType
                ORDER BY TotalJobs DESC");

            area.AxisX.Title = "Service Category";
            area.AxisY.Title = "Service Jobs Volume";

            var seriesJobs = new Series("Total Work Orders")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            seriesJobs["PointWidth"] = "0.5";

            var seriesDone = new Series("Completed Orders")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(16, 149, 93),
                IsValueShownAsLabel = true
            };
            seriesDone["PointWidth"] = "0.5";

            foreach (DataRow row in demandTable.Rows)
            {
                string type = Convert.ToString(row["ServiceType"]);
                int total = Convert.ToInt32(row["TotalJobs"]);
                int done = Convert.ToInt32(row["CompletedJobs"]);

                int p = seriesJobs.Points.AddXY(type, total);
                if (type == "Installation") seriesJobs.Points[p].Color = Color.FromArgb(37, 99, 235);
                else if (type == "Maintenance") seriesJobs.Points[p].Color = Color.FromArgb(16, 185, 129);
                else seriesJobs.Points[p].Color = Color.FromArgb(245, 158, 11);

                seriesDone.Points.AddXY(type, done);
            }

            chartAnalytics.Series.Add(seriesJobs);
            chartAnalytics.Series.Add(seriesDone);

            // 3. Grid
            var gridTable = await dbService.ExecuteQueryAsync(@"
                SELECT TOP 50 
                    a.AppointmentId,
                    a.AppointmentCode,
                    c.CustomerName,
                    t.FullName AS TechnicianName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    a.Status
                FROM ServiceAppointments a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                ORDER BY a.AppointmentId DESC");

            dgvDetails.DataSource = gridTable;
            UiTheme.EnsureReadableColumnWidths(dgvDetails);
        }
    }
}

