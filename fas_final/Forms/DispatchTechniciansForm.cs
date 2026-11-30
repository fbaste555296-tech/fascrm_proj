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
    public partial class DispatchTechniciansForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;
        private bool isRefreshing = false;
        private bool hasInitialLoaded = false;

        public DispatchTechniciansForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
            this.VisibleChanged += DispatchTechniciansForm_VisibleChanged;
        }

        private async void DispatchTechniciansForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            hasInitialLoaded = true;
            await RefreshAllAsync();
        }

        private async void DispatchTechniciansForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (hasInitialLoaded && this.Visible && !isRefreshing)
            {
                await RefreshAllAsync();
            }
        }

        public async Task RefreshAllAsync()
        {
            if (isRefreshing) return;
            isRefreshing = true;
            try
            {
                jobsTable = await dbService.GetDispatchableJobsAsync();
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvJobs.DataSource = jobsTable;
                UiTheme.EnsureReadableColumnWidths(dgvJobs);

                cboJobSelector.Items.Clear();
                foreach (DataRow row in jobsTable.Rows)
                {
                    int? techId = row["TechnicianId"] != DBNull.Value ? (int?)Convert.ToInt32(row["TechnicianId"]) : null;
                    cboJobSelector.Items.Add(new JobSelectItem
                    {
                        JobId = Convert.ToInt32(row["ServiceJobId"]),
                        JobCode = Convert.ToString(row["JobCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        ServiceType = Convert.ToString(row["ServiceType"]),
                        Address = Convert.ToString(row["CustomerAddress"]),
                        CurrentTech = Convert.ToString(row["CurrentTechnician"]),
                        TechnicianId = techId,
                        Status = Convert.ToString(row["JobStatus"])
                    });
                }

                if (cboJobSelector.Items.Count > 0)
                {
                    cboJobSelector.SelectedIndex = 0;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Jobs", jobsTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading jobs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isRefreshing = false;
            }

            if (!this.IsDisposed && cboJobSelector.SelectedItem is JobSelectItem firstJob)
            {
                await DisplaySelectedJobAsync(firstJob);
            }
        }

        private async void cboJobSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            if (cboJobSelector.SelectedItem is JobSelectItem job)
            {
                await DisplaySelectedJobAsync(job);
            }
        }

        private async Task DisplaySelectedJobAsync(JobSelectItem job)
        {
            if (job == null || this.IsDisposed) return;

            lblCustomerVal.Text = job.CustomerName;
            lblServiceTypeVal.Text = job.ServiceType;
            lblAddressVal.Text = job.Address;
            lblCurrentTechVal.Text = job.CurrentTech + " (" + job.Status + ")";
            HighlightGridRow(job.JobId);

            // Load technicians matching this job's ServiceType and pre-select the currently assigned technician
            await LoadTechniciansForJobAsync(job.ServiceType, job.TechnicianId);
        }

        private async Task LoadTechniciansForJobAsync(string serviceType, int? preselectedTechnicianId = null)
        {
            try
            {
                var table = await dbService.GetTechniciansBySpecialtyAsync(serviceType);
                if (this.IsDisposed || !this.IsHandleCreated) return;

                cboTechnician.Items.Clear();
                int preselectIdx = -1;
                int idx = 0;
                foreach (DataRow row in table.Rows)
                {
                    int techId = Convert.ToInt32(row["TechnicianId"]);
                    cboTechnician.Items.Add(new TechSelectItem
                    {
                        TechnicianId = techId,
                        FullName = Convert.ToString(row["FullName"]),
                        Specialization = Convert.ToString(row["Specialization"])
                    });
                    if (preselectedTechnicianId.HasValue && techId == preselectedTechnicianId.Value)
                    {
                        preselectIdx = idx;
                    }
                    idx++;
                }
                if (cboTechnician.Items.Count > 0)
                {
                    cboTechnician.SelectedIndex = preselectIdx >= 0 ? preselectIdx : 0;
                    btnDispatch.Enabled = true;
                }
                else
                {
                    btnDispatch.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technicians: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvJobs_SelectionChanged(object sender, EventArgs e)
        {
            if (isRefreshing || this.IsDisposed || !dgvJobs.Columns.Contains("ServiceJobId")) return;
            if (dgvJobs.CurrentRow != null && dgvJobs.CurrentRow.Index >= 0 && dgvJobs.CurrentRow.Cells["ServiceJobId"].Value != null && dgvJobs.CurrentRow.Cells["ServiceJobId"].Value != DBNull.Value)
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
            bool prevRefreshing = isRefreshing;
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
                isRefreshing = prevRefreshing;
            }
        }

        private async void btnDispatch_Click(object sender, EventArgs e)
        {
            if (!(cboJobSelector.SelectedItem is JobSelectItem job))
            {
                MessageBox.Show("Please select a job to dispatch.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cboTechnician.SelectedItem is TechSelectItem tech))
            {
                MessageBox.Show("Please select an available technician for this service type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string instructions = txtInstructions.Text.Trim();

            try
            {
                btnDispatch.Enabled = false;
                await dbService.DispatchTechnicianAsync(job.JobId, tech.TechnicianId, instructions);

                MessageBox.Show(string.Format("Successfully dispatched job {0} to {1}!\nJob status updated to 'Dispatched'.",
                    job.JobCode, tech.FullName), "Technician Dispatched", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtInstructions.Clear();
                await RefreshAllAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dispatch failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDispatch.Enabled = true;
            }
        }

        private class JobSelectItem
        {
            public int JobId { get; set; }
            public string JobCode { get; set; }
            public string CustomerName { get; set; }
            public string ServiceType { get; set; }
            public string Address { get; set; }
            public string CurrentTech { get; set; }
            public int? TechnicianId { get; set; }
            public string Status { get; set; }

            public override string ToString()
            {
                return string.Format("{0} \u2022 {1} ({2})", JobCode, CustomerName, ServiceType);
            }
        }

        private class TechSelectItem
        {
            public int TechnicianId { get; set; }
            public string FullName { get; set; }
            public string Specialization { get; set; }

            public override string ToString()
            {
                return string.Format("{0} ({1})", FullName, Specialization);
            }
        }
    }
}

