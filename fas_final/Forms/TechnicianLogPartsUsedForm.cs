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
    public partial class TechnicianLogPartsUsedForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable partsTable;
        private DataTable jobsTable;

        public TechnicianLogPartsUsedForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvUsageHistory);
        }

        private async void TechnicianLogPartsUsedForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await SessionContext.EnsureTechnicianIdLoadedAsync();
            await RefreshDataAsync();
        }

        private async Task RefreshDataAsync()
        {
            try
            {
                await SessionContext.EnsureTechnicianIdLoadedAsync();
                int techId = SessionContext.CurrentAccount?.TechnicianId ?? 1;

                // Load Assigned Jobs
                jobsTable = await dbService.GetTechnicianAssignedJobsAsync(techId);
                cboJobSelector.Items.Clear();
                foreach (DataRow row in jobsTable.Rows)
                {
                    cboJobSelector.Items.Add(new JobSelectItem
                    {
                        JobId = Convert.ToInt32(row["ServiceJobId"]),
                        JobCode = Convert.ToString(row["JobCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        ServiceType = Convert.ToString(row["ServiceType"])
                    });
                }
                if (cboJobSelector.Items.Count > 0) cboJobSelector.SelectedIndex = 0;

                // Load Inventory Parts
                partsTable = await dbService.GetInventoryPartsAsync();
                cboPartSelector.Items.Clear();
                foreach (DataRow row in partsTable.Rows)
                {
                    cboPartSelector.Items.Add(new PartSelectItem
                    {
                        PartId = Convert.ToInt32(row["PartId"]),
                        PartCode = Convert.ToString(row["PartCode"]),
                        PartName = Convert.ToString(row["PartName"]),
                        UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                        StockQuantity = Convert.ToInt32(row["StockQuantity"])
                    });
                }
                if (cboPartSelector.Items.Count > 0) cboPartSelector.SelectedIndex = 0;

                // Load Usage History
                var usageTable = await dbService.GetJobPartsUsedHistoryAsync(techId);
                dgvUsageHistory.DataSource = usageTable;
                UiTheme.EnsureReadableColumnWidths(dgvUsageHistory);

                lblStatusBadge.Text = string.Format("\u25CF {0} Parts Logged \u2022 Technician ID: {1}", usageTable.Rows.Count, techId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing inventory and jobs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboPartSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockDisplay();
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockDisplay();
        }

        private void UpdateStockDisplay()
        {
            if (cboPartSelector.SelectedItem is PartSelectItem part)
            {
                lblStockInfo.Text = string.Format("In Stock: {0} units | Unit Price: \u20B1{1:N2}", part.StockQuantity, part.UnitPrice);
                decimal totalCost = (decimal)numQuantity.Value * part.UnitPrice;
                lblTotalCost.Text = string.Format("Total Cost: \u20B1{0:N2}", totalCost);

                if (part.StockQuantity <= 0)
                {
                    lblStockInfo.ForeColor = Color.Red;
                    btnLogStockOut.Enabled = false;
                }
                else
                {
                    lblStockInfo.ForeColor = Color.FromArgb(5, 150, 105);
                    btnLogStockOut.Enabled = true;
                    numQuantity.Maximum = Math.Max(1, part.StockQuantity);
                }
            }
            else
            {
                lblStockInfo.Text = "Select a part";
                lblTotalCost.Text = "Total Cost: \u20B10.00";
            }
        }

        private async void btnLogStockOut_Click(object sender, EventArgs e)
        {
            if (!(cboJobSelector.SelectedItem is JobSelectItem job))
            {
                MessageBox.Show("Please select an assigned job.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cboPartSelector.SelectedItem is PartSelectItem part))
            {
                MessageBox.Show("Please select an inventory part.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)numQuantity.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (qty > part.StockQuantity)
            {
                MessageBox.Show(string.Format("Cannot stock out {0} units! Only {1} units available in stock.", qty, part.StockQuantity),
                    "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLogStockOut.Enabled = false;
                int techId = SessionContext.CurrentAccount?.TechnicianId ?? 1;

                await dbService.LogJobPartsUsedAsync(job.JobId, techId, part.PartId, qty);

                MessageBox.Show(string.Format("Successfully logged {0}x {1} for job {2}!\nStock deducted by {0} units.",
                    qty, part.PartName, job.JobCode), "Stock Out Logged", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to log stock out: " + ex.Message, "Stock Out Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogStockOut.Enabled = true;
            }
        }

        private class JobSelectItem
        {
            public int JobId { get; set; }
            public string JobCode { get; set; }
            public string CustomerName { get; set; }
            public string ServiceType { get; set; }

            public override string ToString()
            {
                return string.Format("{0} \u2022 {1} ({2})", JobCode, CustomerName, ServiceType);
            }
        }

        private class PartSelectItem
        {
            public int PartId { get; set; }
            public string PartCode { get; set; }
            public string PartName { get; set; }
            public decimal UnitPrice { get; set; }
            public int StockQuantity { get; set; }

            public override string ToString()
            {
                return string.Format("{0} - {1} (\u20B1{2:N0}, Stock: {3})", PartCode, PartName, UnitPrice, StockQuantity);
            }
        }
    }
}

