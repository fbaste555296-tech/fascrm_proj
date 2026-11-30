using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class TechnicianAssignedJobsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;

        public TechnicianAssignedJobsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
        }

        private async void TechnicianAssignedJobsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await SessionContext.EnsureTechnicianIdLoadedAsync();
            cboStatusFilter.SelectedIndex = 0;
            await LoadAssignedJobsAsync();
        }

        public async Task LoadAssignedJobsAsync()
        {
            try
            {
                await SessionContext.EnsureTechnicianIdLoadedAsync();
                int techId = SessionContext.CurrentAccount?.TechnicianId ?? 1;
                string techName = SessionContext.CurrentAccount?.Username ?? "Technician";
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "Tenant";

                jobsTable = await dbService.GetTechnicianAssignedJobsAsync(techId);
                ApplyFilter();

                lblStatusBadge.Text = string.Format("\u25CF {0} Assigned Jobs \u2022 Technician: {1} (ID: {2}) \u2022 {3}", 
                    jobsTable.Rows.Count, techName, techId, tenant);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assigned jobs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            if (jobsTable == null) return;

            string search = txtSearch.Text.Trim().Replace("'", "''");
            string status = cboStatusFilter.SelectedItem?.ToString() ?? "All";

            string filter = "1=1";
            if (!string.IsNullOrEmpty(search))
            {
                filter += string.Format(" AND (JobCode LIKE '%{0}%' OR CustomerName LIKE '%{0}%' OR CustomerAddress LIKE '%{0}%' OR ServiceType LIKE '%{0}%')", search);
            }
            if (status != "All" && !string.IsNullOrEmpty(status))
            {
                filter += string.Format(" AND JobStatus = '{0}'", status);
            }

            var view = new DataView(jobsTable) { RowFilter = filter };
            dgvJobs.DataSource = view;

            UiTheme.EnsureReadableColumnWidths(dgvJobs);
            lblCount.Text = string.Format("Showing {0} of {1} jobs", view.Count, jobsTable.Rows.Count);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadAssignedJobsAsync();
        }

        private void dgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            if (this.IsDisposed || dgvJobs.CurrentRow == null || dgvJobs.CurrentRow.Index < 0) return;
            var row = dgvJobs.CurrentRow;
            string GetVal(string col, string fallback = "") =>
                dgvJobs.Columns.Contains(col) && row.Cells[col].Value != null && row.Cells[col].Value != DBNull.Value
                    ? Convert.ToString(row.Cells[col].Value)
                    : fallback;

            lblSelectedJob.Text = string.Format("Job: {0} ({1}) \u2022 Customer: {2} ({3}) \u2022 Address: {4} \u2022 Status: {5} \u2022 Remarks: {6}",
                GetVal("JobCode"),
                GetVal("ServiceType"),
                GetVal("CustomerName"),
                GetVal("CustomerPhone"),
                GetVal("CustomerAddress"),
                GetVal("JobStatus"),
                GetVal("Remarks", "None"));
        }
    }
}

