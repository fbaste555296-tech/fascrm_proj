using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class BranchesForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedBranchId = null;

        public BranchesForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvBranches);
        }

        private async void BranchesForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadBranchesAsync();
        }

        public async Task LoadBranchesAsync()
        {
            try
            {
                var table = await dbService.GetBranchesAsync();
                dgvBranches.DataSource = table;

                if (dgvBranches.Columns.Contains("BranchId"))
                {
                    dgvBranches.Columns["BranchId"].Width = 60;
                    dgvBranches.Columns["BranchId"].HeaderText = "ID";
                }
                if (dgvBranches.Columns.Contains("BranchCode"))
                {
                    dgvBranches.Columns["BranchCode"].Width = 95;
                    dgvBranches.Columns["BranchCode"].HeaderText = "Branch Code";
                }
                if (dgvBranches.Columns.Contains("BranchName"))
                {
                    dgvBranches.Columns["BranchName"].Width = 180;
                    dgvBranches.Columns["BranchName"].HeaderText = "Branch Name";
                }
                if (dgvBranches.Columns.Contains("Address"))
                {
                    dgvBranches.Columns["Address"].Width = 240;
                    dgvBranches.Columns["Address"].HeaderText = "Address";
                }
                if (dgvBranches.Columns.Contains("ContactNumber"))
                {
                    dgvBranches.Columns["ContactNumber"].Width = 120;
                    dgvBranches.Columns["ContactNumber"].HeaderText = "Contact";
                }
                if (dgvBranches.Columns.Contains("StaffCount"))
                {
                    dgvBranches.Columns["StaffCount"].Width = 85;
                    dgvBranches.Columns["StaffCount"].HeaderText = "Staff";
                }
                if (dgvBranches.Columns.Contains("IsActive"))
                {
                    dgvBranches.Columns["IsActive"].Width = 70;
                    dgvBranches.Columns["IsActive"].HeaderText = "Active";
                }
                if (dgvBranches.Columns.Contains("CreatedAt"))
                {
                    dgvBranches.Columns["CreatedAt"].Width = 135;
                    dgvBranches.Columns["CreatedAt"].HeaderText = "Created Date";
                    dgvBranches.Columns["CreatedAt"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                }

                UiTheme.EnsureReadableColumnWidths(dgvBranches);
                lblStatusBadge.Text = string.Format("\u25CF {0} Branches", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading branches: " + ex.Message, "Branches Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBranches_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBranches.CurrentRow != null && dgvBranches.CurrentRow.Index >= 0)
            {
                var row = dgvBranches.CurrentRow;
                if (row.Cells["BranchId"].Value != DBNull.Value && row.Cells["BranchId"].Value != null)
                {
                    selectedBranchId = Convert.ToInt32(row.Cells["BranchId"].Value);
                    txtBranchCode.Text = row.Cells["BranchCode"].Value?.ToString() ?? string.Empty;
                    txtBranchName.Text = row.Cells["BranchName"].Value?.ToString() ?? string.Empty;
                    txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                    txtContactNumber.Text = row.Cells["ContactNumber"].Value?.ToString() ?? string.Empty;
                    chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value ?? true);
                }
            }
        }

        private async void btnAddBranch_Click(object sender, EventArgs e)
        {
            string code = txtBranchCode.Text.Trim();
            string name = txtBranchName.Text.Trim();
            string addr = txtAddress.Text.Trim();
            string phone = txtContactNumber.Text.Trim();
            bool active = chkIsActive.Checked;

            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Branch Code is required (e.g. BR-04).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBranchCode.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Branch Name is required (e.g. Matina Branch).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBranchName.Focus();
                return;
            }

            try
            {
                btnAddBranch.Enabled = false;
                int newBranchId = await dbService.SaveBranchAsync(null, code, name, addr, phone, active);

                if (chkAutoSeed.Checked)
                {
                    await dbService.GenerateStarterBranchDataAsync(newBranchId, code, name);
                    MessageBox.Show(
                        string.Format("Branch '{0}' ({1}) created successfully with starter customers, inventory parts, and sample appointments!", name, code),
                        "Branch Created & Seeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        string.Format("Branch '{0}' ({1}) created successfully!", name, code),
                        "Branch Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "adminC",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantC",
                    "Add Branch",
                    string.Format("Created branch {0} - {1} (ID: {2}, Auto-Seeded: {3})", code, name, newBranchId, chkAutoSeed.Checked));

                ClearForm();
                await LoadBranchesAsync();
                NotifyParentDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add branch: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddBranch.Enabled = true;
            }
        }

        private async void btnUpdateBranch_Click(object sender, EventArgs e)
        {
            if (!selectedBranchId.HasValue)
            {
                MessageBox.Show("Please select a branch from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = txtBranchCode.Text.Trim();
            string name = txtBranchName.Text.Trim();
            string addr = txtAddress.Text.Trim();
            string phone = txtContactNumber.Text.Trim();
            bool active = chkIsActive.Checked;

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Branch Code and Branch Name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnUpdateBranch.Enabled = false;
                await dbService.SaveBranchAsync(selectedBranchId.Value, code, name, addr, phone, active);

                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "adminC",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantC",
                    "Update Branch",
                    string.Format("Updated branch ID {0}: {1} - {2}", selectedBranchId.Value, code, name));

                MessageBox.Show(string.Format("Branch '{0}' updated successfully!", name), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadBranchesAsync();
                NotifyParentDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update branch: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdateBranch.Enabled = true;
            }
        }

        private async void btnDeleteBranch_Click(object sender, EventArgs e)
        {
            if (!selectedBranchId.HasValue)
            {
                MessageBox.Show("Please select a branch to delete or deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format("Are you sure you want to deactivate or remove branch '{0}'?", txtBranchName.Text),
                "Confirm Branch Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                btnDeleteBranch.Enabled = false;
                await dbService.DeleteBranchAsync(selectedBranchId.Value);

                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "adminC",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantC",
                    "Deactivate Branch",
                    string.Format("Deactivated branch ID {0}: {1}", selectedBranchId.Value, txtBranchName.Text));

                MessageBox.Show("Branch updated/deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadBranchesAsync();
                NotifyParentDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to deactivate branch: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDeleteBranch.Enabled = true;
            }
        }

        private async void btnGenerateStarter_Click(object sender, EventArgs e)
        {
            if (!selectedBranchId.HasValue)
            {
                MessageBox.Show("Please select a branch from the list to generate starter data for.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = txtBranchCode.Text.Trim();
            string name = txtBranchName.Text.Trim();

            try
            {
                btnGenerateStarter.Enabled = false;
                await dbService.GenerateStarterBranchDataAsync(selectedBranchId.Value, code, name);

                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "adminC",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantC",
                    "Generate Starter Branch Data",
                    string.Format("Generated starter customers, inventory parts, and bookings for branch {0} ({1})", name, code));

                MessageBox.Show(
                    string.Format("Starter operational dataset generated for '{0}'!\n\n\u2022 5 Starter Customers added\n\u2022 5 Inventory Parts restocked\n\u2022 3 Sample Bookings & Work Orders scheduled", name),
                    "Starter Data Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBranchesAsync();
                NotifyParentDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate starter data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateStarter.Enabled = true;
            }
        }

        private void NotifyParentDashboard()
        {
            try
            {
                if (this.TopLevelControl is MainDashboardForm dashboard)
                {
                    _ = dashboard.PopulateActiveBranchesAsync();
                }
                else if (this.ParentForm is MainDashboardForm parentDashboard)
                {
                    _ = parentDashboard.PopulateActiveBranchesAsync();
                }
                else if (this.Parent?.Parent is MainDashboardForm grandparentDashboard)
                {
                    _ = grandparentDashboard.PopulateActiveBranchesAsync();
                }
            }
            catch { }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadBranchesAsync();
        }

        private void ClearForm()
        {
            selectedBranchId = null;
            txtBranchCode.Clear();
            txtBranchName.Clear();
            txtAddress.Clear();
            txtContactNumber.Clear();
            chkIsActive.Checked = true;
            chkAutoSeed.Checked = true;
            if (dgvBranches.CurrentRow != null)
                dgvBranches.ClearSelection();
        }
    }
}

