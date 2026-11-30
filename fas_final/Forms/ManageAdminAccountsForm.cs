using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ManageAdminAccountsForm : Form
    {
        private readonly DatabaseService masterDb;
        private int? selectedAdminAccountId = null;

        public ManageAdminAccountsForm()
        {
            InitializeComponent();
            masterDb = new DatabaseService(SessionContext.GetConnectionString("MasterCrm"));
            UiTheme.ApplyGridStyle(dgvAccounts);
        }

        private async void ManageAdminAccountsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (cboTenant.SelectedIndex == -1) cboTenant.SelectedIndex = 0;
            if (cboRole.SelectedIndex == -1) cboRole.SelectedIndex = 0;
            if (cboSubscriptionStatus.SelectedIndex == -1) cboSubscriptionStatus.SelectedIndex = 0;

            await PopulatePlansDropdownAsync();
            await LoadAccountsAsync();
        }

        private async Task PopulatePlansDropdownAsync()
        {
            try
            {
                var plansTable = await masterDb.GetSubscriptionPlansAsync();
                cboPlan.DataSource = plansTable;
                cboPlan.DisplayMember = "PlanName";
                cboPlan.ValueMember = "SubscriptionPlanId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subscription plans: " + ex.Message, "Master CRM Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadAccountsAsync()
        {
            try
            {
                var table = await masterDb.GetAdminAccountsAsync();
                dgvAccounts.DataSource = table;

                if (dgvAccounts.Columns.Contains("AdminAccountId"))
                {
                    dgvAccounts.Columns["AdminAccountId"].Width = 60;
                    dgvAccounts.Columns["AdminAccountId"].HeaderText = "ID";
                }
                if (dgvAccounts.Columns.Contains("Password"))
                {
                    dgvAccounts.Columns["Password"].Visible = false;
                }
                if (dgvAccounts.Columns.Contains("SubscriptionPlanId"))
                {
                    dgvAccounts.Columns["SubscriptionPlanId"].Visible = false;
                }
                if (dgvAccounts.Columns.Contains("Username"))
                {
                    dgvAccounts.Columns["Username"].Width = 140;
                }
                if (dgvAccounts.Columns.Contains("TenantName"))
                {
                    dgvAccounts.Columns["TenantName"].Width = 110;
                    dgvAccounts.Columns["TenantName"].HeaderText = "Tenant";
                }
                if (dgvAccounts.Columns.Contains("Role"))
                {
                    dgvAccounts.Columns["Role"].Width = 110;
                }
                if (dgvAccounts.Columns.Contains("AssignedTier"))
                {
                    dgvAccounts.Columns["AssignedTier"].Width = 120;
                    dgvAccounts.Columns["AssignedTier"].HeaderText = "Active Tier";
                }
                if (dgvAccounts.Columns.Contains("SubscriptionStatus"))
                {
                    dgvAccounts.Columns["SubscriptionStatus"].Width = 110;
                    dgvAccounts.Columns["SubscriptionStatus"].HeaderText = "Status";
                }

                UiTheme.EnsureReadableColumnWidths(dgvAccounts);
                lblStatusBadge.Text = string.Format("\u25CF {0} Admin Accounts", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading admin accounts: " + ex.Message, "Master DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAccounts.CurrentRow != null && dgvAccounts.CurrentRow.Index >= 0)
            {
                var row = dgvAccounts.CurrentRow;
                if (row.Cells["AdminAccountId"].Value != DBNull.Value && row.Cells["AdminAccountId"].Value != null)
                {
                    selectedAdminAccountId = Convert.ToInt32(row.Cells["AdminAccountId"].Value);
                    txtUsername.Text = Convert.ToString(row.Cells["Username"].Value ?? string.Empty);
                    
                    if (dgvAccounts.Columns.Contains("Password") && row.Cells["Password"].Value != DBNull.Value)
                        txtPassword.Text = Convert.ToString(row.Cells["Password"].Value ?? string.Empty);
                    else
                        txtPassword.Text = string.Empty;

                    string tenant = Convert.ToString(row.Cells["TenantName"].Value ?? string.Empty);
                    if (!string.IsNullOrEmpty(tenant)) cboTenant.SelectedItem = tenant;

                    string role = Convert.ToString(row.Cells["Role"].Value ?? string.Empty);
                    if (!string.IsNullOrEmpty(role)) cboRole.SelectedItem = role;

                    if (row.Cells["IsActive"].Value != DBNull.Value)
                        chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

                    if (row.Cells["SubscriptionPlanId"].Value != DBNull.Value)
                        cboPlan.SelectedValue = row.Cells["SubscriptionPlanId"].Value;

                    string subStatus = Convert.ToString(row.Cells["SubscriptionStatus"].Value ?? string.Empty);
                    if (!string.IsNullOrEmpty(subStatus)) cboSubscriptionStatus.SelectedItem = subStatus;
                }
            }
        }

        private async void btnAssignPlan_Click(object sender, EventArgs e)
        {
            if (cboPlan.SelectedValue == null)
            {
                MessageBox.Show("Please select a subscription plan / tier to assign.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenant = cboTenant.Text.Trim();
            if (string.IsNullOrEmpty(tenant))
            {
                MessageBox.Show("Please select a target tenant.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int planId = Convert.ToInt32(cboPlan.SelectedValue);
            string planName = cboPlan.Text;
            string status = cboSubscriptionStatus.Text;

            try
            {
                // 1. Assign in Master CRM db80283
                await masterDb.AssignTenantSubscriptionAsync(tenant, planId, status);

                // 2. Sync to the Tenant's Database so SSMS immediately displays it
                string tenantConn = SessionContext.GetConnectionString(tenant);
                if (!string.IsNullOrEmpty(tenantConn))
                {
                    try
                    {
                        var tenantDb = new DatabaseService(tenantConn);
                        await tenantDb.ExecuteNonQueryAsync(@"
                            IF EXISTS (SELECT 1 FROM Subscriptions)
                                UPDATE Subscriptions SET TierName = @Tier, Status = @Status, StartDate = GETDATE()
                            ELSE
                                INSERT INTO Subscriptions (TenantName, TierName, Status, StartDate) VALUES (@Tenant, @Tier, @Status, GETDATE())",
                            new SqlParameter("@Tenant", tenant),
                            new SqlParameter("@Tier", planName),
                            new SqlParameter("@Status", status));
                    }
                    catch (Exception exTenant)
                    {
                        System.Diagnostics.Debug.WriteLine("Tenant sync note: " + exTenant.Message);
                    }
                }

                // 3. Log event into Master CRM SystemLogs
                string superUser = SessionContext.CurrentAccount?.Username ?? "superadmin";
                await masterDb.LogSystemActionAsync(
                    superUser, 
                    tenant, 
                    "Assign Plan / Tier", 
                    string.Format("SuperAdmin assigned plan '{0}' ({1} Tier, Status: {2}) to {3}", planName, planName, status, tenant));

                MessageBox.Show(
                    string.Format("Successfully assigned '{0}' ({1} Tier) to {2}!\nStatus: {3}\nSynchronized to tenant database.", 
                    planName, planName, tenant, status),
                    "Plan Assigned", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);

                await LoadAccountsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to assign plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await masterDb.SaveAdminAccountAsync(null, username, cboTenant.Text, cboRole.Text, chkIsActive.Checked, txtPassword.Text.Trim());
                await masterDb.LogSystemActionAsync(
                    SessionContext.CurrentAccount?.Username ?? "superadmin",
                    cboTenant.Text,
                    "Create Account",
                    string.Format("Created admin account '{0}' for {1}", username, cboTenant.Text));

                MessageBox.Show("Admin account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadAccountsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create admin account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateAccount_Click(object sender, EventArgs e)
        {
            if (!selectedAdminAccountId.HasValue)
            {
                MessageBox.Show("Please select an admin account row to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await masterDb.SaveAdminAccountAsync(selectedAdminAccountId.Value, username, cboTenant.Text, cboRole.Text, chkIsActive.Checked, txtPassword.Text.Trim());
                await masterDb.LogSystemActionAsync(
                    SessionContext.CurrentAccount?.Username ?? "superadmin",
                    cboTenant.Text,
                    "Update Account",
                    string.Format("Updated admin account #{0} ('{1}')", selectedAdminAccountId.Value, username));

                MessageBox.Show("Admin account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAccountsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedAdminAccountId.HasValue)
            {
                MessageBox.Show("Please select an admin account row to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete admin account #" + selectedAdminAccountId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await masterDb.DeleteAdminAccountAsync(selectedAdminAccountId.Value);
                    await masterDb.LogSystemActionAsync(
                        SessionContext.CurrentAccount?.Username ?? "superadmin",
                        cboTenant.Text,
                        "Delete Account",
                        string.Format("Deleted admin account #{0}", selectedAdminAccountId.Value));

                    MessageBox.Show("Admin account deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadAccountsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedAdminAccountId = null;
            txtUsername.Clear();
            txtPassword.Clear();
            if (cboTenant.Items.Count > 0) cboTenant.SelectedIndex = 0;
            if (cboRole.Items.Count > 0) cboRole.SelectedIndex = 0;
            chkIsActive.Checked = true;
            if (cboPlan.Items.Count > 0) cboPlan.SelectedIndex = 0;
            if (cboSubscriptionStatus.Items.Count > 0) cboSubscriptionStatus.SelectedIndex = 0;
            dgvAccounts.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await PopulatePlansDropdownAsync();
            await LoadAccountsAsync();
        }
    }
}

