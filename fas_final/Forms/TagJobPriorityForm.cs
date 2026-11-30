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
    public partial class TagJobPriorityForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;
        private bool isRefreshing = false;

        public TagJobPriorityForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
        }

        private async void TagJobPriorityForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            cboPriority.Items.Clear();
            cboPriority.Items.AddRange(new object[] { "Low", "Normal", "High", "VIP / Urgent" });
            cboPriority.SelectedIndex = 1;

            await RefreshJobsTableAsync();
        }

        public async Task RefreshJobsTableAsync()
        {
            isRefreshing = true;
            try
            {
                jobsTable = await dbService.GetAllServiceJobsForPriorityAsync();
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvJobs.DataSource = jobsTable;
                UiTheme.EnsureReadableColumnWidths(dgvJobs);

                cboJobSelector.Items.Clear();
                foreach (DataRow row in jobsTable.Rows)
                {
                    cboJobSelector.Items.Add(new JobSelectItem
                    {
                        JobId = Convert.ToInt32(row["ServiceJobId"]),
                        JobCode = Convert.ToString(row["JobCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        Priority = Convert.ToString(row["Priority"]),
                        ServiceType = Convert.ToString(row["ServiceType"]),
                        Technician = Convert.ToString(row["TechnicianName"] ?? "Unassigned")
                    });
                }

                if (cboJobSelector.Items.Count > 0)
                {
                    cboJobSelector.SelectedIndex = 0;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Work Orders", jobsTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading service jobs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isRefreshing = false;
            }

            if (!this.IsDisposed && cboJobSelector.SelectedItem is JobSelectItem firstJob)
            {
                DisplaySelectedJob(firstJob);
            }
        }

        private void cboJobSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            if (cboJobSelector.SelectedItem is JobSelectItem job)
            {
                DisplaySelectedJob(job);
            }
        }

        private void DisplaySelectedJob(JobSelectItem job)
        {
            if (job == null || this.IsDisposed) return;

            lblCustomerVal.Text = job.CustomerName;
            lblServiceTypeVal.Text = job.ServiceType;
            lblTechVal.Text = job.Technician;
            lblCurrentPriorityVal.Text = job.Priority;

            if (job.Priority == "VIP / Urgent")
            {
                lblCurrentPriorityVal.ForeColor = Color.FromArgb(220, 38, 38);
            }
            else if (job.Priority == "High")
            {
                lblCurrentPriorityVal.ForeColor = Color.FromArgb(217, 119, 6);
            }
            else
            {
                lblCurrentPriorityVal.ForeColor = Color.FromArgb(30, 41, 59);
            }

            cboPriority.SelectedItem = job.Priority;
            HighlightGridRow(job.JobId);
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

        private async void btnSavePriority_Click(object sender, EventArgs e)
        {
            if (!(cboJobSelector.SelectedItem is JobSelectItem job))
            {
                MessageBox.Show("Please select a service job to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPriority = cboPriority.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newPriority))
            {
                MessageBox.Show("Please select a priority level.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSavePriority.Enabled = false;
                await dbService.UpdateJobPriorityAsync(job.JobId, newPriority);

                MessageBox.Show(string.Format("Priority for job {0} successfully updated to '{1}'!",
                    job.JobCode, newPriority), "Priority Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int prevId = job.JobId;
                await RefreshJobsTableAsync();

                // Re-select updated job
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
                MessageBox.Show("Failed to save priority: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSavePriority.Enabled = true;
            }
        }

        private class JobSelectItem
        {
            public int JobId { get; set; }
            public string JobCode { get; set; }
            public string CustomerName { get; set; }
            public string Priority { get; set; }
            public string ServiceType { get; set; }
            public string Technician { get; set; }

            public override string ToString()
            {
                return string.Format("{0} \u2022 {1} (Priority: {2})", JobCode, CustomerName, Priority);
            }
        }
    }
}

