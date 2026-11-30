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
    public partial class TechnicianCommissionsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();

        public TechnicianCommissionsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvCommissions);
        }

        private async void TechnicianCommissionsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await SessionContext.EnsureTechnicianIdLoadedAsync();
            await LoadEarningsAsync();
        }

        private async Task LoadEarningsAsync()
        {
            try
            {
                await SessionContext.EnsureTechnicianIdLoadedAsync();
                int techId = SessionContext.CurrentAccount?.TechnicianId ?? 1;
                string techName = SessionContext.CurrentAccount?.Username ?? "Technician";
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "Tenant";

                // Load KPI summary
                var summary = await dbService.GetTechnicianCommissionsSummaryAsync(techId);
                lblCompletedVal.Text = summary.CompletedCount.ToString();
                lblCommissionVal.Text = string.Format("\u20B1{0:N2}", summary.TotalCommission);
                lblActiveVal.Text = summary.ActiveCount.ToString();

                // Load Grid
                var table = await dbService.GetTechnicianCommissionsGridAsync(techId);
                dgvCommissions.DataSource = table;
                UiTheme.EnsureReadableColumnWidths(dgvCommissions);

                lblStatusBadge.Text = string.Format("\u25CF Earnings for {0} (ID: {1}) \u2022 {2}", techName, techId, tenant);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading commissions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadEarningsAsync();
        }
    }
}

