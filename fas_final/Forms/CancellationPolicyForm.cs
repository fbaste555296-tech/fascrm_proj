using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class CancellationPolicyForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();

        public CancellationPolicyForm()
        {
            InitializeComponent();
        }

        private async void CancellationPolicyForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadPolicyAsync();
        }

        private async System.Threading.Tasks.Task LoadPolicyAsync()
        {
            try
            {
                var row = await dbService.GetCancellationPolicyAsync();
                if (row != null)
                {
                    nudCutoffHours.Value = row["CancellationCutoffHours"] != DBNull.Value ? Convert.ToInt32(row["CancellationCutoffHours"]) : 24;
                    chkAllowOverride.Checked = row["AllowLateCancellationWithOverride"] == DBNull.Value || Convert.ToBoolean(row["AllowLateCancellationWithOverride"]);
                    txtPolicyTerms.Text = Convert.ToString(row["CancellationPolicyTerms"] ?? "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.");
                }
                else
                {
                    nudCutoffHours.Value = 24;
                    chkAllowOverride.Checked = true;
                    txtPolicyTerms.Text = "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";
                }

                string tenant = Models.SessionContext.CurrentAccount?.TenantName ?? "TenantA";
                lblStatusBadge.Text = string.Format("\u25CF Policy Active for {0} \u2022 Cutoff {1}h", tenant, nudCutoffHours.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cancellation policy: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = false;
                int cutoff = (int)nudCutoffHours.Value;
                bool allowOverride = chkAllowOverride.Checked;
                string terms = txtPolicyTerms.Text.Trim();

                if (string.IsNullOrWhiteSpace(terms))
                {
                    MessageBox.Show("Please enter the cancellation policy terms.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await dbService.UpdateCancellationPolicyAsync(cutoff, allowOverride, terms);

                string tenant = Models.SessionContext.CurrentAccount?.TenantName ?? "TenantA";
                lblStatusBadge.Text = string.Format("\u25CF Policy Updated for {0} \u2022 Cutoff {1}h", tenant, cutoff);
                lblStatusBadge.BackColor = Color.FromArgb(220, 252, 231);
                lblStatusBadge.ForeColor = Color.FromArgb(22, 101, 52);

                MessageBox.Show("Cancellation policy saved successfully! All newly booked appointments will snapshot these terms and cutoff window.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save cancellation policy: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private async void btnReset_Click(object sender, EventArgs e)
        {
            await LoadPolicyAsync();
        }
    }
}

