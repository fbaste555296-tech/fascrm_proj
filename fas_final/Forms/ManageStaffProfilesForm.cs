using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ManageStaffProfilesForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private readonly string targetRole;
        private int? selectedUserId = null;

        public ManageStaffProfilesForm() : this("Receptionist")
        {
        }

        public ManageStaffProfilesForm(string targetRole)
        {
            this.targetRole = string.IsNullOrWhiteSpace(targetRole) ? "Receptionist" : targetRole;
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvStaff);
            ConfigureRoleLabels();
        }

        private void ConfigureRoleLabels()
        {
            if (string.Equals(targetRole, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                this.Text = "Manage Manager Profiles";
                lblTitle.Text = "Manage Manager Profiles";
                lblSubtitle.Text = "Branch and operational managers, login accounts, contact details, and assigned branches.";
                grpEditor.Text = "Manager Profile Editor (Compact Form)";
                btnAdd.Text = "+ Add Manager";
            }
            else
            {
                this.Text = "Manage Receptionist Profiles";
                lblTitle.Text = "Manage Receptionist Profiles";
                lblSubtitle.Text = "Receptionist staff roster, login accounts, contact details, and branch assignments.";
                grpEditor.Text = "Receptionist Profile Editor (Compact Form)";
                btnAdd.Text = "+ Add Receptionist";
            }
        }

        private async void ManageStaffProfilesForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (cboStatus.SelectedIndex == -1) cboStatus.SelectedIndex = 0;

            bool isTenantC = string.Equals(SessionContext.CurrentAccount?.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase);
            lblBranch.Visible = isTenantC;
            cboBranch.Visible = isTenantC;

            if (isTenantC)
            {
                await PopulateBranchesDropdownAsync();
            }

            await LoadStaffAsync();
        }

        private async Task PopulateBranchesDropdownAsync()
        {
            try
            {
                var dt = await dbService.GetBranchesAsync();
                cboBranch.DataSource = dt;
                cboBranch.DisplayMember = "BranchName";
                cboBranch.ValueMember = "BranchId";
                if (cboBranch.Items.Count > 0)
                {
                    if (SessionContext.CurrentAccount?.BranchId.HasValue == true)
                    {
                        cboBranch.SelectedValue = SessionContext.CurrentAccount.BranchId.Value;
                    }
                    else
                    {
                        cboBranch.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("PopulateBranchesDropdownAsync error: " + ex.Message);
            }
        }

        private async Task LoadStaffAsync()
        {
            try
            {
                var table = await dbService.GetStaffUsersByRoleAsync(targetRole);
                dgvStaff.DataSource = table;

                if (dgvStaff.Columns.Contains("UserId"))
                {
                    dgvStaff.Columns["UserId"].Width = 60;
                    dgvStaff.Columns["UserId"].HeaderText = "ID";
                }
                if (dgvStaff.Columns.Contains("FullName"))
                {
                    dgvStaff.Columns["FullName"].Width = 160;
                    dgvStaff.Columns["FullName"].HeaderText = "Full Name";
                }
                if (dgvStaff.Columns.Contains("Username"))
                {
                    dgvStaff.Columns["Username"].Width = 140;
                }
                if (dgvStaff.Columns.Contains("Email"))
                {
                    dgvStaff.Columns["Email"].Width = 160;
                }
                if (dgvStaff.Columns.Contains("ContactNumber"))
                {
                    dgvStaff.Columns["ContactNumber"].Width = 120;
                    dgvStaff.Columns["ContactNumber"].HeaderText = "Contact Number";
                }
                if (dgvStaff.Columns.Contains("Status"))
                {
                    dgvStaff.Columns["Status"].Width = 90;
                }
                if (dgvStaff.Columns.Contains("BranchId"))
                {
                    dgvStaff.Columns["BranchId"].Visible = false;
                }
                if (dgvStaff.Columns.Contains("BranchName"))
                {
                    dgvStaff.Columns["BranchName"].Width = 160;
                    dgvStaff.Columns["BranchName"].HeaderText = "Assigned Branch";
                }
                if (dgvStaff.Columns.Contains("CreatedAt"))
                {
                    dgvStaff.Columns["CreatedAt"].Width = 130;
                    dgvStaff.Columns["CreatedAt"].HeaderText = "Created Date";
                }

                UiTheme.EnsureReadableColumnWidths(dgvStaff);
                lblStatusBadge.Text = string.Format("\u25CF {0} {1}{2}", table.Rows.Count, targetRole, table.Rows.Count == 1 ? "" : "s");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading " + targetRole + " profiles: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStaff.CurrentRow != null && dgvStaff.CurrentRow.Index >= 0)
            {
                var row = dgvStaff.CurrentRow;
                if (row.Cells["UserId"].Value != DBNull.Value)
                {
                    selectedUserId = Convert.ToInt32(row.Cells["UserId"].Value);
                    txtFullName.Text = Convert.ToString(row.Cells["FullName"].Value);
                    txtUsername.Text = Convert.ToString(row.Cells["Username"].Value);
                    txtPassword.Text = string.Empty; // Blank preserves existing password
                    txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
                    txtPhone.Text = Convert.ToString(row.Cells["ContactNumber"].Value);
                    cboStatus.Text = Convert.ToString(row.Cells["Status"].Value ?? "Active");

                    if (cboBranch.Visible && dgvStaff.Columns.Contains("BranchId") && row.Cells["BranchId"].Value != DBNull.Value)
                    {
                        cboBranch.SelectedValue = Convert.ToInt32(row.Cells["BranchId"].Value);
                    }
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Preferred Password is required when creating a new staff account.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? branchId = null;
            string branchName = null;
            if (cboBranch.Visible)
            {
                if (cboBranch.SelectedIndex == -1 || cboBranch.SelectedValue == null)
                {
                    MessageBox.Show("Please select an Assigned Branch.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                branchId = Convert.ToInt32(cboBranch.SelectedValue);
                branchName = cboBranch.Text;
            }

            try
            {
                await dbService.SaveStaffUserAsync(null, fullName, username, password, txtEmail.Text.Trim(), txtPhone.Text.Trim(), cboStatus.Text, targetRole, branchId, branchName);
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "admin",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Create " + targetRole,
                    string.Format("Created {0} '{1}' (Username: {2}{3})", targetRole, fullName, username, branchName != null ? ", Branch: " + branchName : ""));

                MessageBox.Show(
                    string.Format("{0} profile created successfully!\n\n--- Login Credentials ---\nUsername: {1}\nPassword: {2}\nRole: {3}\nTenant: {4}{5}\n\nThe user can now sign in immediately using these credentials.",
                        targetRole, username, password, targetRole, SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                        branchName != null ? "\nBranch: " + branchName : ""),
                    targetRole + " Account Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearForm();
                await LoadStaffAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save " + targetRole + ": " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedUserId.HasValue)
            {
                MessageBox.Show("Please select a profile to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? branchId = null;
            string branchName = null;
            if (cboBranch.Visible)
            {
                if (cboBranch.SelectedIndex == -1 || cboBranch.SelectedValue == null)
                {
                    MessageBox.Show("Please select an Assigned Branch.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                branchId = Convert.ToInt32(cboBranch.SelectedValue);
                branchName = cboBranch.Text;
            }

            try
            {
                string password = txtPassword.Text.Trim();
                await dbService.SaveStaffUserAsync(selectedUserId.Value, fullName, username, password, txtEmail.Text.Trim(), txtPhone.Text.Trim(), cboStatus.Text, targetRole, branchId, branchName);
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "admin",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Update " + targetRole,
                    string.Format("Updated {0} #{1} - '{2}' ({3})", targetRole, selectedUserId.Value, fullName, username));

                MessageBox.Show(targetRole + " updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadStaffAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedUserId.HasValue)
            {
                MessageBox.Show("Please select a profile to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(string.Format("Delete {0} #{1} ('{2}')?", targetRole, selectedUserId.Value, txtUsername.Text), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteStaffUserAsync(selectedUserId.Value);
                    await DatabaseService.LogSystemActivity(
                        SessionContext.CurrentAccount?.Username ?? "admin",
                        SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                        "Delete " + targetRole,
                        string.Format("Deleted {0} #{1} ('{2}')", targetRole, selectedUserId.Value, txtUsername.Text));

                    MessageBox.Show(targetRole + " profile deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadStaffAsync();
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
            selectedUserId = null;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            cboStatus.SelectedIndex = 0;
            if (cboBranch.Visible && cboBranch.Items.Count > 0) cboBranch.SelectedIndex = 0;
            dgvStaff.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadStaffAsync();
            btnRefresh.Enabled = true;
        }
    }
}
