using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ManagerPermissionsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedPermissionId = null;

        public ManagerPermissionsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvPermissions);
        }

        private async void ManagerPermissionsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            string currentTenant = Models.SessionContext.CurrentAccount?.TenantName ?? "";
            string currentTier = Models.SessionContext.CurrentAccount?.Tier ?? "";
            if (string.Equals(currentTenant, "TenantA", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentTier, "Basic", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusBadge.Text = "\u25CF Tier Restricted";
                lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
                lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
                pnlEditor.Enabled = false;
                dgvPermissions.Enabled = false;
                MessageBox.Show(
                    "Manager Permissions are not applicable for Tenant A (Basic Tier).\n\n" +
                    "Tenant A does not utilize a Manager role. Manager permissions are only available for Standard (Tenant B) and Enterprise (Tenant C) tiers.",
                    "Feature Not Available in Basic Tier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            await LoadPermissionsAsync();
        }

        private async Task LoadPermissionsAsync()
        {
            try
            {
                var table = await dbService.GetManagerPermissionsAsync();
                dgvPermissions.DataSource = table;

                if (dgvPermissions.Columns.Contains("PermissionId"))
                {
                    dgvPermissions.Columns["PermissionId"].Width = 60;
                }
                UiTheme.EnsureReadableColumnWidths(dgvPermissions);
                lblStatusBadge.Text = string.Format("\u25CF {0} Manager Grants", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading permissions: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPermissions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPermissions.CurrentRow != null && dgvPermissions.CurrentRow.Index >= 0)
            {
                var row = dgvPermissions.CurrentRow;
                if (row.Cells["PermissionId"].Value != DBNull.Value)
                {
                    selectedPermissionId = Convert.ToInt32(row.Cells["PermissionId"].Value);
                    txtModuleName.Text = Convert.ToString(row.Cells["ModuleName"].Value);
                    chkView.Checked = Convert.ToBoolean(row.Cells["CanView"].Value ?? true);
                    chkCreate.Checked = Convert.ToBoolean(row.Cells["CanCreate"].Value ?? true);
                    chkEdit.Checked = Convert.ToBoolean(row.Cells["CanEdit"].Value ?? true);
                    chkDelete.Checked = Convert.ToBoolean(row.Cells["CanDelete"].Value ?? false);
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string moduleName = txtModuleName.Text.Trim();
            if (string.IsNullOrEmpty(moduleName))
            {
                MessageBox.Show("Module Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await dbService.SaveManagerPermissionAsync(null, moduleName, chkView.Checked, chkCreate.Checked, chkEdit.Checked, chkDelete.Checked);
                MessageBox.Show("Manager permission saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadPermissionsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save permission: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedPermissionId.HasValue)
            {
                MessageBox.Show("Please select a permission grant to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string moduleName = txtModuleName.Text.Trim();
            if (string.IsNullOrEmpty(moduleName))
            {
                MessageBox.Show("Module Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await dbService.SaveManagerPermissionAsync(selectedPermissionId.Value, moduleName, chkView.Checked, chkCreate.Checked, chkEdit.Checked, chkDelete.Checked);
                MessageBox.Show("Manager permission updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadPermissionsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedPermissionId.HasValue)
            {
                MessageBox.Show("Please select a permission grant to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete permission grant #" + selectedPermissionId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteManagerPermissionAsync(selectedPermissionId.Value);
                    MessageBox.Show("Permission grant deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadPermissionsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedPermissionId = null;
            txtModuleName.Clear();
            chkView.Checked = true;
            chkCreate.Checked = true;
            chkEdit.Checked = true;
            chkDelete.Checked = false;
            dgvPermissions.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadPermissionsAsync();
            btnRefresh.Enabled = true;
        }
    }
}

