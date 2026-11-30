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
    public partial class MonitorLiveJobStatusForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;

        public MonitorLiveJobStatusForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
        }

        private async void MonitorLiveJobStatusForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            cboStatusFilter.Items.Clear();
            cboStatusFilter.Items.AddRange(new object[] { "All", "Assigned", "Pending", "Dispatched", "Servicing", "Completed", "Cancelled" });
            cboStatusFilter.SelectedIndex = 0;

            await LoadTechniciansFilterAsync();
            await RefreshLiveStatusAsync();
        }

        private async Task LoadTechniciansFilterAsync()
        {
            try
            {
                var table = await dbService.GetTechniciansAsync();
                cboTechFilter.Items.Clear();
                cboTechFilter.Items.Add(new TechFilterItem { TechnicianId = 0, DisplayName = "All Technicians" });
                foreach (DataRow row in table.Rows)
                {
                    cboTechFilter.Items.Add(new TechFilterItem
                    {
                        TechnicianId = Convert.ToInt32(row["TechnicianId"]),
                        DisplayName = Convert.ToString(row["FullName"])
                    });
                }
                cboTechFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technician filters: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task RefreshLiveStatusAsync()
        {
            try
            {
                string statusFilter = cboStatusFilter.SelectedItem?.ToString() ?? "All";
                int? techId = null;
                if (cboTechFilter.SelectedItem is TechFilterItem item && item.TechnicianId > 0)
                {
                    techId = item.TechnicianId;
                }
                string search = txtSearch.Text.Trim();

                jobsTable = await dbService.GetLiveJobStatusAsync(statusFilter, techId, search);
                dgvJobs.DataSource = jobsTable;
                UiTheme.EnsureReadableColumnWidths(dgvJobs);

                UpdateKpis(jobsTable);

                lblStatusBadge.Text = string.Format("\u25CF {0} Live Service Jobs", jobsTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading live job status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateKpis(DataTable table)
        {
            int total = table.Rows.Count;
            int pending = 0;
            int servicing = 0;
            int completed = 0;

            foreach (DataRow row in table.Rows)
            {
                string status = Convert.ToString(row["JobStatus"]);
                if (status == "Assigned" || status == "Pending" || status == "Scheduled" || status == "Dispatched" || status == "En Route") pending++;
                else if (status == "Servicing" || status == "On-Site") servicing++;
                else if (status == "Completed") completed++;
            }

            lblTotalVal.Text = total.ToString();
            lblEnRouteVal.Text = pending.ToString();
            lblOnSiteVal.Text = servicing.ToString();
            lblCompletedVal.Text = completed.ToString();
        }

        private async void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            await RefreshLiveStatusAsync();
        }

        private async void cboTechFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            await RefreshLiveStatusAsync();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await RefreshLiveStatusAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshLiveStatusAsync();
        }

        private class TechFilterItem
        {
            public int TechnicianId { get; set; }
            public string DisplayName { get; set; }

            public override string ToString()
            {
                return DisplayName;
            }
        }
    }
}

