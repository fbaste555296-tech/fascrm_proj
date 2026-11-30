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
    public partial class TechnicianUpdateJobStatusForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;
        private bool isRefreshing = false;

        public TechnicianUpdateJobStatusForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
        }

        private async void TechnicianUpdateJobStatusForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await SessionContext.EnsureTechnicianIdLoadedAsync();
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Servicing", "Completed" });
            cboStatus.SelectedIndex = 0;
            await RefreshJobsListAsync();
        }

        private async Task RefreshJobsListAsync()
        {
            isRefreshing = true;
            try
            {
                await SessionContext.EnsureTechnicianIdLoadedAsync();
                bool isTechnician = string.Equals(SessionContext.CurrentAccount?.Role, "Technician", StringComparison.OrdinalIgnoreCase);
                int? techId = isTechnician ? (SessionContext.CurrentAccount?.TechnicianId ?? 1) : (int?)null;
                string userName = SessionContext.CurrentAccount?.Username ?? "Technician";

                jobsTable = await dbService.GetTechnicianAssignedJobsAsync(techId);
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvJobs.DataSource = jobsTable;
                UiTheme.EnsureReadableColumnWidths(dgvJobs);

                cboJobSelector.Items.Clear();
                foreach (DataRow row in jobsTable.Rows)
                {
                    string assignedTech = row.Table.Columns.Contains("TechnicianName") ? Convert.ToString(row["TechnicianName"]) : "";
                    cboJobSelector.Items.Add(new JobSelectItem
                    {
                        JobId = Convert.ToInt32(row["ServiceJobId"]),
                        JobCode = Convert.ToString(row["JobCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        Status = Convert.ToString(row["JobStatus"]),
                        ServiceType = Convert.ToString(row["ServiceType"]),
                        Address = Convert.ToString(row["CustomerAddress"]),
                        Remarks = Convert.ToString(row["Remarks"] ?? ""),
                        AssignedTech = assignedTech,
                        IsRelay = !isTechnician
                    });
                }

                if (cboJobSelector.Items.Count > 0)
                {
                    cboJobSelector.SelectedIndex = 0;
                }
                else
                {
                    ClearEditor();
                }

                if (!isTechnician)
                {
                    lblStatusBadge.Text = string.Format("\u25CF Relay Mode: {0} Active Jobs in Tenant", jobsTable.Rows.Count);
                    lblStatusBadge.BackColor = Color.FromArgb(254, 243, 199);
                    lblStatusBadge.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    lblStatusBadge.Text = string.Format("\u25CF {0} Jobs Assigned to {1}", jobsTable.Rows.Count, userName);
                    lblStatusBadge.BackColor = Color.FromArgb(236, 253, 245);
                    lblStatusBadge.ForeColor = Color.FromArgb(5, 150, 105);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technician jobs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isRefreshing = false;
            }

            if (!this.IsDisposed && cboJobSelector.SelectedItem is JobSelectItem firstItem)
            {
                DisplaySelectedJob(firstItem);
            }
        }

        private void cboJobSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            if (cboJobSelector.SelectedItem is JobSelectItem item)
            {
                DisplaySelectedJob(item);
            }
        }

        private void DisplaySelectedJob(JobSelectItem item)
        {
            if (item == null || this.IsDisposed) return;

            lblCustomerVal.Text = item.CustomerName;
            lblServiceTypeVal.Text = item.ServiceType;
            lblAddressVal.Text = item.Address;

            if (string.Equals(item.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                cboStatus.SelectedItem = "Completed";
            }
            else
            {
                cboStatus.SelectedItem = "Servicing";
            }

            txtRemarks.Text = item.Remarks;
            HighlightGridRow(item.JobId);
        }

        private void dgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            if (isRefreshing || this.IsDisposed || !dgvJobs.Columns.Contains("ServiceJobId")) return;
            if (dgvJobs.CurrentRow != null && dgvJobs.CurrentRow.Index >= 0 &&
                dgvJobs.CurrentRow.Cells["ServiceJobId"].Value != null &&
                dgvJobs.CurrentRow.Cells["ServiceJobId"].Value != DBNull.Value)
            {
                int selectedId = Convert.ToInt32(dgvJobs.CurrentRow.Cells["ServiceJobId"].Value);
                if (cboJobSelector.SelectedItem is JobSelectItem current && current.JobId == selectedId) return;

                for (int i = 0; i < cboJobSelector.Items.Count; i++)
                {
                    if (cboJobSelector.Items[i] is JobSelectItem it && it.JobId == selectedId)
                    {
                        cboJobSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void HighlightGridRow(int jobId)
        {
            if (this.IsDisposed || !dgvJobs.Columns.Contains("ServiceJobId")) return;
            bool prev = isRefreshing;
            isRefreshing = true;
            try
            {
                foreach (DataGridViewRow row in dgvJobs.Rows)
                {
                    if (row.Cells["ServiceJobId"].Value != null && row.Cells["ServiceJobId"].Value != DBNull.Value && Convert.ToInt32(row.Cells["ServiceJobId"].Value) == jobId)
                    {
                        dgvJobs.ClearSelection();
                        row.Selected = true;
                        dgvJobs.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            finally
            {
                isRefreshing = prev;
            }
        }

        private async void btnSaveStatus_Click(object sender, EventArgs e)
        {
            if (!(cboJobSelector.SelectedItem is JobSelectItem selectedJob))
            {
                MessageBox.Show("Please select a service job to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newStatus = cboStatus.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newStatus))
            {
                MessageBox.Show("Please select a status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string remarksInput = txtRemarks.Text.Trim();

            try
            {
                btnSaveStatus.Enabled = false;
                bool isTechnician = string.Equals(SessionContext.CurrentAccount?.Role, "Technician", StringComparison.OrdinalIgnoreCase);
                int? techId = isTechnician ? (SessionContext.CurrentAccount?.TechnicianId ?? 1) : (int?)null;
                string user = SessionContext.CurrentAccount?.Username ?? "Staff";
                string role = SessionContext.CurrentAccount?.Role ?? "User";

                string auditStamp = string.Format("[{0:yyyy-MM-dd HH:mm} - Status set to {1} by {2} ({3})]", DateTime.Now, newStatus, user, role);
                string finalRemarks = string.IsNullOrEmpty(remarksInput) ? auditStamp : remarksInput + Environment.NewLine + auditStamp;

                await dbService.UpdateTechnicianJobStatusAsync(selectedJob.JobId, techId, newStatus, finalRemarks);

                MessageBox.Show(string.Format("Job status for {0} updated to '{1}' successfully!\n\nAudit Stamp: {2}", selectedJob.JobCode, newStatus, auditStamp),
                    "Status Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int prevId = selectedJob.JobId;
                await RefreshJobsListAsync();

                // Re-select the updated job
                for (int i = 0; i < cboJobSelector.Items.Count; i++)
                {
                    if (cboJobSelector.Items[i] is JobSelectItem it && it.JobId == prevId)
                    {
                        cboJobSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSaveStatus.Enabled = true;
            }
        }

        private void ClearEditor()
        {
            lblCustomerVal.Text = "-";
            lblServiceTypeVal.Text = "-";
            lblAddressVal.Text = "-";
            txtRemarks.Clear();
        }

        private class JobSelectItem
        {
            public int JobId { get; set; }
            public string JobCode { get; set; }
            public string CustomerName { get; set; }
            public string Status { get; set; }
            public string ServiceType { get; set; }
            public string Address { get; set; }
            public string Remarks { get; set; }
            public string AssignedTech { get; set; }
            public bool IsRelay { get; set; }

            public override string ToString()
            {
                if (IsRelay && !string.IsNullOrEmpty(AssignedTech))
                {
                    return string.Format("{0} \u2022 {1} ({2}) - Tech: {3}", JobCode, CustomerName, Status, AssignedTech);
                }
                return string.Format("{0} \u2022 {1} ({2})", JobCode, CustomerName, Status);
            }
        }
    }
}

