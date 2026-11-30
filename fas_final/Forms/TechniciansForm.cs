using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class TechniciansForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedTechnicianId = null;

        public TechniciansForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvTechnicians);
        }

        private async void TechniciansForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (cboSpecialization.SelectedIndex == -1) cboSpecialization.SelectedIndex = 0;
            if (cboStatus.SelectedIndex == -1) cboStatus.SelectedIndex = 0;

            bool isTenantC = string.Equals(SessionContext.CurrentAccount?.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase);
            lblBranch.Visible = isTenantC;
            cboBranch.Visible = isTenantC;

            if (isTenantC)
            {
                await PopulateBranchesDropdownAsync();
            }

            await LoadTechniciansAsync();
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
                    // Default to user's assigned branch if any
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

        private async Task LoadTechniciansAsync()
        {
            try
            {
                var table = await dbService.GetTechniciansAsync();
                dgvTechnicians.DataSource = table;

                if (dgvTechnicians.Columns.Contains("TechnicianId"))
                {
                    dgvTechnicians.Columns["TechnicianId"].Width = 60;
                    dgvTechnicians.Columns["TechnicianId"].HeaderText = "ID";
                }
                if (dgvTechnicians.Columns.Contains("FullName"))
                {
                    dgvTechnicians.Columns["FullName"].Width = 150;
                }
                if (dgvTechnicians.Columns.Contains("Username"))
                {
                    dgvTechnicians.Columns["Username"].Width = 130;
                }
                if (dgvTechnicians.Columns.Contains("Specialization"))
                {
                    dgvTechnicians.Columns["Specialization"].Width = 120;
                }
                if (dgvTechnicians.Columns.Contains("ContactNumber"))
                {
                    dgvTechnicians.Columns["ContactNumber"].Width = 110;
                }
                if (dgvTechnicians.Columns.Contains("Email"))
                {
                    dgvTechnicians.Columns["Email"].Width = 150;
                }
                if (dgvTechnicians.Columns.Contains("Status"))
                {
                    dgvTechnicians.Columns["Status"].Width = 80;
                }
                if (dgvTechnicians.Columns.Contains("CommissionRate"))
                {
                    dgvTechnicians.Columns["CommissionRate"].Visible = false;
                }
                if (dgvTechnicians.Columns.Contains("BranchId"))
                {
                    dgvTechnicians.Columns["BranchId"].Visible = false;
                }
                if (dgvTechnicians.Columns.Contains("BranchName"))
                {
                    dgvTechnicians.Columns["BranchName"].Width = 140;
                    dgvTechnicians.Columns["BranchName"].HeaderText = "Assigned Branch";
                }

                UiTheme.EnsureReadableColumnWidths(dgvTechnicians);
                lblStatusBadge.Text = string.Format("\u25CF {0} Technicians", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technicians: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTechnicians_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTechnicians.CurrentRow != null && dgvTechnicians.CurrentRow.Index >= 0)
            {
                var row = dgvTechnicians.CurrentRow;
                if (row.Cells["TechnicianId"].Value != DBNull.Value)
                {
                    selectedTechnicianId = Convert.ToInt32(row.Cells["TechnicianId"].Value);
                    txtFullName.Text = Convert.ToString(row.Cells["FullName"].Value);

                    if (dgvTechnicians.Columns.Contains("Username") && row.Cells["Username"].Value != DBNull.Value)
                    {
                        txtUsername.Text = Convert.ToString(row.Cells["Username"].Value);
                    }
                    txtPassword.Text = string.Empty; // Blank means preserve existing password
                    
                    string spec = Convert.ToString(row.Cells["Specialization"].Value ?? string.Empty);
                    if (!string.IsNullOrEmpty(spec))
                    {
                        cboSpecialization.Text = spec;
                    }

                    txtPhone.Text = Convert.ToString(row.Cells["ContactNumber"].Value);
                    txtEmail.Text = Convert.ToString(row.Cells["Email"].Value);
                    cboStatus.Text = Convert.ToString(row.Cells["Status"].Value ?? "Active");

                    if (cboBranch.Visible && dgvTechnicians.Columns.Contains("BranchId") && row.Cells["BranchId"].Value != DBNull.Value)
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

            string serviceType = cboSpecialization.Text.Trim();
            if (serviceType != "Installation" && serviceType != "Maintenance" && serviceType != "Repair")
            {
                MessageBox.Show("Please select a valid Technician Service Type (Installation, Maintenance, or Repair).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? branchId = null;
            string branchName = null;
            if (cboBranch.Visible)
            {
                if (cboBranch.SelectedIndex == -1 || cboBranch.SelectedValue == null)
                {
                    MessageBox.Show("Please select an Assigned Branch for this technician.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                branchId = Convert.ToInt32(cboBranch.SelectedValue);
                branchName = cboBranch.Text;
            }

            try
            {
                string customUser = txtUsername.Text.Trim();
                string prefPass = txtPassword.Text.Trim();
                var result = await dbService.SaveTechnicianAsync(null, fullName, serviceType, txtPhone.Text.Trim(), txtEmail.Text.Trim(), cboStatus.Text, customUser, prefPass, branchId, branchName);
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "admin",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Create Technician",
                    string.Format("Created technician '{0}' ({1}, Account: {2})", fullName, serviceType, result.Username));
                MessageBox.Show(
                    string.Format("Technician profile created successfully!\n\n--- Technician Login Credentials ---\nUsername: {0}\nPassword: {1}\nRole: Technician\nSpecialty: {2}\nTenant: {3}{4}\n\nThe technician can now sign in immediately using these credentials.",
                        result.Username, result.Password, serviceType, Models.SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                        branchName != null ? "\nBranch: " + branchName : ""),
                    "Technician Account Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ClearForm();
                await LoadTechniciansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save technician: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedTechnicianId.HasValue)
            {
                MessageBox.Show("Please select a technician to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string serviceType = cboSpecialization.Text.Trim();
            if (serviceType != "Installation" && serviceType != "Maintenance" && serviceType != "Repair")
            {
                MessageBox.Show("Please select a valid Technician Service Type (Installation, Maintenance, or Repair).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? branchId = null;
            string branchName = null;
            if (cboBranch.Visible)
            {
                if (cboBranch.SelectedIndex == -1 || cboBranch.SelectedValue == null)
                {
                    MessageBox.Show("Please select an Assigned Branch for this technician.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                branchId = Convert.ToInt32(cboBranch.SelectedValue);
                branchName = cboBranch.Text;
            }

            try
            {
                string customUser = txtUsername.Text.Trim();
                string prefPass = txtPassword.Text.Trim();
                await dbService.SaveTechnicianAsync(selectedTechnicianId.Value, fullName, serviceType, txtPhone.Text.Trim(), txtEmail.Text.Trim(), cboStatus.Text, customUser, prefPass, branchId, branchName);
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "admin",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Update Technician",
                    string.Format("Updated technician #{0} - '{1}' ({2}, Status: {3})", selectedTechnicianId.Value, fullName, serviceType, cboStatus.Text));
                MessageBox.Show("Technician updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadTechniciansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedTechnicianId.HasValue)
            {
                MessageBox.Show("Please select a technician to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete technician #" + selectedTechnicianId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteTechnicianAsync(selectedTechnicianId.Value);
                    await DatabaseService.LogSystemActivity(
                        SessionContext.CurrentAccount?.Username ?? "admin",
                        SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                        "Delete Technician",
                        string.Format("Deleted technician #{0} and associated login", selectedTechnicianId.Value));
                    MessageBox.Show("Technician deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadTechniciansAsync();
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
            selectedTechnicianId = null;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            if (cboSpecialization.Items.Count > 0) cboSpecialization.SelectedIndex = 0;
            txtPhone.Clear();
            txtEmail.Clear();
            cboStatus.SelectedIndex = 0;
            if (cboBranch.Visible && cboBranch.Items.Count > 0) cboBranch.SelectedIndex = 0;
            dgvTechnicians.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadTechniciansAsync();
            btnRefresh.Enabled = true;
        }
    }
}

