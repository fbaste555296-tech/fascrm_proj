using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ManageSubscriptionPlansForm : Form
    {
        private readonly DatabaseService masterDb;
        private int? selectedPlanId = null;

        public ManageSubscriptionPlansForm()
        {
            InitializeComponent();
            masterDb = new DatabaseService(SessionContext.GetConnectionString("MasterCrm"));
            UiTheme.ApplyGridStyle(dgvPlans);
        }

        private async void ManageSubscriptionPlansForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadPlansAsync();
        }

        private async Task LoadPlansAsync()
        {
            try
            {
                var table = await masterDb.GetSubscriptionPlansAsync();
                dgvPlans.DataSource = table;

                if (dgvPlans.Columns.Contains("SubscriptionPlanId"))
                {
                    dgvPlans.Columns["SubscriptionPlanId"].Width = 60;
                    dgvPlans.Columns["SubscriptionPlanId"].HeaderText = "ID";
                }
                if (dgvPlans.Columns.Contains("PlanName"))
                {
                    dgvPlans.Columns["PlanName"].Width = 140;
                    dgvPlans.Columns["PlanName"].HeaderText = "Tier / Plan";
                }
                if (dgvPlans.Columns.Contains("MonthlyPrice"))
                {
                    dgvPlans.Columns["MonthlyPrice"].Width = 120;
                    dgvPlans.Columns["MonthlyPrice"].HeaderText = "Monthly (PHP)";
                    dgvPlans.Columns["MonthlyPrice"].DefaultCellStyle.Format = "N2";
                }
                if (dgvPlans.Columns.Contains("AssignedTenantsCount"))
                {
                    dgvPlans.Columns["AssignedTenantsCount"].Width = 120;
                    dgvPlans.Columns["AssignedTenantsCount"].HeaderText = "Tenants Bought";
                }
                if (dgvPlans.Columns.Contains("Description"))
                {
                    dgvPlans.Columns["Description"].Width = 350;
                    dgvPlans.Columns["Description"].HeaderText = "Module Scope & Description";
                }

                UiTheme.EnsureReadableColumnWidths(dgvPlans);
                lblStatusBadge.Text = string.Format("\u25CF {0} Subscription Plans", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subscription plans: " + ex.Message, "Master CRM Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPlans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPlans.CurrentRow != null && dgvPlans.CurrentRow.Index >= 0)
            {
                var row = dgvPlans.CurrentRow;
                if (row.Cells["SubscriptionPlanId"].Value != DBNull.Value && row.Cells["SubscriptionPlanId"].Value != null)
                {
                    selectedPlanId = Convert.ToInt32(row.Cells["SubscriptionPlanId"].Value);
                    txtPlanName.Text = Convert.ToString(row.Cells["PlanName"].Value ?? string.Empty);
                    txtPrice.Text = Convert.ToString(row.Cells["MonthlyPrice"].Value ?? "0.00");
                    txtDescription.Text = Convert.ToString(row.Cells["Description"].Value ?? string.Empty);

                    if (row.Cells["IsActive"].Value != DBNull.Value)
                        chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtPlanName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Plan Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal price = 0;
            decimal.TryParse(txtPrice.Text.Trim(), out price);

            try
            {
                await masterDb.SaveSubscriptionPlanAsync(null, name, txtDescription.Text.Trim(), price, chkIsActive.Checked);
                await masterDb.LogSystemActionAsync(
                    SessionContext.CurrentAccount?.Username ?? "superadmin",
                    "MasterCrm",
                    "Create Plan",
                    string.Format("Created plan tier '{0}' with price {1}", name, price));

                MessageBox.Show("Subscription plan added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadPlansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedPlanId.HasValue)
            {
                MessageBox.Show("Please select a plan row to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtPlanName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Plan Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal price = 0;
            decimal.TryParse(txtPrice.Text.Trim(), out price);

            try
            {
                await masterDb.SaveSubscriptionPlanAsync(selectedPlanId.Value, name, txtDescription.Text.Trim(), price, chkIsActive.Checked);
                await masterDb.LogSystemActionAsync(
                    SessionContext.CurrentAccount?.Username ?? "superadmin",
                    "MasterCrm",
                    "Update Plan",
                    string.Format("Updated plan tier #{0} ('{1}')", selectedPlanId.Value, name));

                MessageBox.Show("Subscription plan updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadPlansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedPlanId.HasValue)
            {
                MessageBox.Show("Please select a plan to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete plan #" + selectedPlanId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await masterDb.DeleteSubscriptionPlanAsync(selectedPlanId.Value);
                    await masterDb.LogSystemActionAsync(
                        SessionContext.CurrentAccount?.Username ?? "superadmin",
                        "MasterCrm",
                        "Delete Plan",
                        string.Format("Deleted plan tier #{0}", selectedPlanId.Value));

                    MessageBox.Show("Subscription plan deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadPlansAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete plan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedPlanId = null;
            txtPlanName.Clear();
            txtPrice.Text = "0.00";
            txtDescription.Clear();
            chkIsActive.Checked = true;
            dgvPlans.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadPlansAsync();
        }
    }
}

