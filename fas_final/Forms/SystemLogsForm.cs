using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class SystemLogsForm : Form
    {
        private readonly DatabaseService masterDb;
        private bool isInitializing = true;

        public SystemLogsForm()
        {
            InitializeComponent();
            masterDb = new DatabaseService(SessionContext.GetConnectionString("MasterCrm"));
            UiTheme.ApplyGridStyle(dgvLogs);
        }

        private async void SystemLogsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            isInitializing = true;

            var acc = SessionContext.CurrentAccount;
            bool isTenantAdmin = acc != null &&
                                 !string.Equals(acc.Role, "Super Admin", StringComparison.OrdinalIgnoreCase) &&
                                 !string.Equals(acc.TenantName, "All tenants", StringComparison.OrdinalIgnoreCase);

            if (isTenantAdmin)
            {
                cboTenantFilter.SelectedItem = acc.TenantName;
                cboTenantFilter.Enabled = false;
                lblTitle.Text = string.Format("{0} \u2022 System Logs", acc.TenantName);
                lblSubtitle.Text = string.Format("Administrative audit log and activity trail strictly scoped to {0}.", acc.TenantName);
            }
            else
            {
                if (cboTenantFilter.SelectedIndex == -1) cboTenantFilter.SelectedIndex = 0;
            }

            await PopulateFilterDropdownsAsync();
            isInitializing = false;
            await LoadLogsAsync();
        }

        private async Task PopulateFilterDropdownsAsync()
        {
            try
            {
                string tenant = cboTenantFilter.SelectedItem != null ? cboTenantFilter.SelectedItem.ToString() : "All";

                cboUserFilter.Items.Clear();
                cboUserFilter.Items.Add("All");
                var users = await masterDb.GetDistinctLogUsersAsync(tenant);
                foreach (var u in users) cboUserFilter.Items.Add(u);
                cboUserFilter.SelectedIndex = 0;

                cboActionFilter.Items.Clear();
                cboActionFilter.Items.Add("All");
                var actions = await masterDb.GetDistinctLogActionsAsync(tenant);
                foreach (var a in actions) cboActionFilter.Items.Add(a);
                cboActionFilter.SelectedIndex = 0;
            }
            catch { }
        }

        private async Task LoadLogsAsync()
        {
            if (isInitializing) return;

            try
            {
                string tenant = cboTenantFilter.SelectedItem != null ? cboTenantFilter.SelectedItem.ToString() : "All";
                string user = cboUserFilter.SelectedItem != null ? cboUserFilter.SelectedItem.ToString() : "All";
                string action = cboActionFilter.SelectedItem != null ? cboActionFilter.SelectedItem.ToString() : "All";
                string search = txtSearch.Text?.Trim();

                var table = await masterDb.GetSystemLogsAsync(tenant, user, action, search);
                dgvLogs.DataSource = table;

                if (dgvLogs.Columns.Contains("SystemLogId"))
                {
                    dgvLogs.Columns["SystemLogId"].Width = 70;
                    dgvLogs.Columns["SystemLogId"].HeaderText = "Log ID";
                }
                if (dgvLogs.Columns.Contains("ActorUsername"))
                {
                    dgvLogs.Columns["ActorUsername"].Width = 130;
                    dgvLogs.Columns["ActorUsername"].HeaderText = "Actor";
                }
                if (dgvLogs.Columns.Contains("TenantName"))
                {
                    dgvLogs.Columns["TenantName"].Width = 110;
                    dgvLogs.Columns["TenantName"].HeaderText = "Tenant";
                }
                if (dgvLogs.Columns.Contains("Action"))
                {
                    dgvLogs.Columns["Action"].Width = 150;
                    dgvLogs.Columns["Action"].HeaderText = "Action";
                }
                if (dgvLogs.Columns.Contains("Details"))
                {
                    dgvLogs.Columns["Details"].Width = 340;
                    dgvLogs.Columns["Details"].HeaderText = "Event Details";
                }
                if (dgvLogs.Columns.Contains("OccurredAt"))
                {
                    dgvLogs.Columns["OccurredAt"].Width = 140;
                    dgvLogs.Columns["OccurredAt"].HeaderText = "Timestamp";
                }

                UiTheme.EnsureReadableColumnWidths(dgvLogs);
                lblStatusBadge.Text = string.Format("\u25CF {0} System Logs", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading system logs: " + ex.Message, "System Logs Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void cboTenantFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            await PopulateFilterDropdownsAsync();
            await LoadLogsAsync();
        }

        private async void cboUserFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private async void cboActionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await LoadLogsAsync();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            string fileName = string.Format("FAS_CRM_SystemLogs_{0:yyyyMMdd_HHmm}.csv", DateTime.Now);
            UiTheme.ExportDataGridViewToCsv(dgvLogs, fileName);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await PopulateFilterDropdownsAsync();
            await LoadLogsAsync();
            btnRefresh.Enabled = true;
        }
    }
}

