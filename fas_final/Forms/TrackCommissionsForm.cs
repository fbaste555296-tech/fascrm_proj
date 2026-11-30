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
    public partial class TrackCommissionsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();

        public TrackCommissionsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvCommissions);
        }

        private async void TrackCommissionsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadTechniciansDropdownAsync();
            await RefreshCommissionDataAsync();
        }

        private async Task LoadTechniciansDropdownAsync()
        {
            try
            {
                var table = await dbService.GetTechniciansAsync();
                cboTechnicians.Items.Clear();
                cboTechnicians.Items.Add(new TechFilterItem { TechnicianId = 0, DisplayName = "All Technicians" });
                foreach (DataRow row in table.Rows)
                {
                    cboTechnicians.Items.Add(new TechFilterItem
                    {
                        TechnicianId = Convert.ToInt32(row["TechnicianId"]),
                        DisplayName = string.Format("{0} ({1})", row["FullName"], row["Specialization"])
                    });
                }
                cboTechnicians.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technicians: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task RefreshCommissionDataAsync()
        {
            try
            {
                int? techId = null;
                if (cboTechnicians.SelectedItem is TechFilterItem item && item.TechnicianId > 0)
                {
                    techId = item.TechnicianId;
                }

                // Load summary
                var summary = await dbService.GetCommissionTrackingSummaryAsync(techId);
                lblCompletedJobsVal.Text = summary.CompletedCount.ToString();
                lblTotalPayoutVal.Text = string.Format("\u20B1{0:N2}", summary.TotalCommission);
                lblAvgCommissionVal.Text = string.Format("\u20B1{0:N2}", summary.AvgCommission);

                // Load grid
                var table = await dbService.GetCommissionTrackingDataAsync(techId);
                dgvCommissions.DataSource = table;
                UiTheme.EnsureReadableColumnWidths(dgvCommissions);

                lblStatusBadge.Text = string.Format("\u25CF {0} Work Orders Audited", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error tracking commissions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void cboTechnicians_SelectedIndexChanged(object sender, EventArgs e)
        {
            await RefreshCommissionDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshCommissionDataAsync();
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

