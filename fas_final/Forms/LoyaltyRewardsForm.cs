using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class LoyaltyRewardsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedRewardId = null;

        public LoyaltyRewardsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvRewards);
        }

        private async void LoyaltyRewardsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadRewardsAsync();
        }

        private async Task LoadRewardsAsync()
        {
            try
            {
                var table = await dbService.GetLoyaltyRewardsAsync();
                dgvRewards.DataSource = table;

                if (dgvRewards.Columns.Contains("RewardId"))
                {
                    dgvRewards.Columns["RewardId"].Width = 60;
                }
                UiTheme.EnsureReadableColumnWidths(dgvRewards);
                lblStatusBadge.Text = string.Format("\u25CF {0} Loyalty Rewards", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rewards: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRewards_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRewards.CurrentRow != null && dgvRewards.CurrentRow.Index >= 0)
            {
                var row = dgvRewards.CurrentRow;
                if (row.Cells["RewardId"].Value != DBNull.Value)
                {
                    selectedRewardId = Convert.ToInt32(row.Cells["RewardId"].Value);
                    txtRewardName.Text = Convert.ToString(row.Cells["RewardName"].Value);
                    txtPoints.Text = Convert.ToString(row.Cells["PointsRequired"].Value);
                    txtDescription.Text = Convert.ToString(row.Cells["DiscountDescription"].Value);
                    chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value ?? true);
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtRewardName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Reward Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int points = 0;
            int.TryParse(txtPoints.Text.Trim(), out points);

            try
            {
                await dbService.SaveLoyaltyRewardAsync(null, name, points, txtDescription.Text.Trim(), chkIsActive.Checked);
                MessageBox.Show("Reward created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadRewardsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save reward: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedRewardId.HasValue)
            {
                MessageBox.Show("Please select a reward to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtRewardName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Reward Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int points = 0;
            int.TryParse(txtPoints.Text.Trim(), out points);

            try
            {
                await dbService.SaveLoyaltyRewardAsync(selectedRewardId.Value, name, points, txtDescription.Text.Trim(), chkIsActive.Checked);
                MessageBox.Show("Reward updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadRewardsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedRewardId.HasValue)
            {
                MessageBox.Show("Please select a reward to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete reward #" + selectedRewardId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteLoyaltyRewardAsync(selectedRewardId.Value);
                    MessageBox.Show("Reward deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadRewardsAsync();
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
            selectedRewardId = null;
            txtRewardName.Clear();
            txtPoints.Text = "100";
            txtDescription.Clear();
            chkIsActive.Checked = true;
            dgvRewards.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadRewardsAsync();
            btnRefresh.Enabled = true;
        }
    }
}

