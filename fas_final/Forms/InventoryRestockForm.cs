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
    public partial class InventoryRestockForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable partsTable;
        private bool isRefreshing = false;

        public InventoryRestockForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvParts);
        }

        private async void InventoryRestockForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            cboNewCategory.Items.Clear();
            cboNewCategory.Items.AddRange(new object[] {
                "Refrigerant", "Compressor", "Motors", "Capacitors", "Electronics", "Piping", "Valves", "Filtration", "Chemicals"
            });
            cboNewCategory.SelectedIndex = 0;

            await RefreshPartsTableAsync();
        }

        private async void btnAddItem_Click(object sender, EventArgs e)
        {
            string partCode = txtNewPartCode.Text.Trim();
            if (string.IsNullOrEmpty(partCode))
            {
                MessageBox.Show("Please enter a Part Code / SKU (e.g., PRT-CAP-50).", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPartCode.Focus();
                return;
            }

            if (!partCode.StartsWith("PRT-", StringComparison.OrdinalIgnoreCase))
            {
                partCode = "PRT-" + partCode;
                txtNewPartCode.Text = partCode;
            }

            string partName = txtNewPartName.Text.Trim();
            if (string.IsNullOrEmpty(partName))
            {
                MessageBox.Show("Please enter a Part Name.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPartName.Focus();
                return;
            }

            string category = cboNewCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Please select an item Category.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNewCategory.Focus();
                return;
            }

            decimal unitPrice = numNewUnitPrice.Value;
            if (unitPrice <= 0)
            {
                MessageBox.Show("Unit Price must be greater than \u20B10.00.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numNewUnitPrice.Focus();
                return;
            }

            int stockQty = Convert.ToInt32(numNewStockQty.Value);
            int reorderPnt = Convert.ToInt32(numNewReorderPoint.Value);

            try
            {
                btnAddItem.Enabled = false;
                int newPartId = await dbService.AddInventoryPartAsync(partCode, partName, category, unitPrice, stockQty, reorderPnt);

                MessageBox.Show(string.Format("New inventory item '{0}' ({1}) successfully added to catalog!\n\nCategory: {2}\nUnit Price: \u20B1{3:N2}\nInitial Stock: {4} units\nReorder Point: {5} units",
                    partCode, partName, category, unitPrice, stockQty, reorderPnt),
                    "Item Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNewPartCode.Clear();
                txtNewPartName.Clear();
                cboNewCategory.SelectedIndex = 0;
                numNewUnitPrice.Value = 250m;
                numNewStockQty.Value = 20;
                numNewReorderPoint.Value = 5;

                await RefreshPartsTableAsync();

                // Auto-select newly added part in restock dropdown
                for (int i = 0; i < cboPartSelector.Items.Count; i++)
                {
                    if (cboPartSelector.Items[i] is PartSelectItem item && item.PartId == newPartId)
                    {
                        cboPartSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add inventory item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddItem.Enabled = true;
            }
        }

        public async Task RefreshPartsTableAsync()
        {
            isRefreshing = true;
            try
            {
                partsTable = await dbService.GetInventoryPartsAsync();
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvParts.DataSource = partsTable;
                UiTheme.EnsureReadableColumnWidths(dgvParts);

                cboPartSelector.Items.Clear();
                foreach (DataRow row in partsTable.Rows)
                {
                    cboPartSelector.Items.Add(new PartSelectItem
                    {
                        PartId = Convert.ToInt32(row["PartId"]),
                        PartCode = Convert.ToString(row["PartCode"]),
                        PartName = Convert.ToString(row["PartName"]),
                        Category = Convert.ToString(row["Category"]),
                        StockQuantity = Convert.ToInt32(row["StockQuantity"]),
                        UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                        ReorderPoint = Convert.ToInt32(row["ReorderPoint"])
                    });
                }

                if (cboPartSelector.Items.Count > 0)
                {
                    cboPartSelector.SelectedIndex = 0;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Inventory SKUs", partsTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory parts: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isRefreshing = false;
            }

            if (!this.IsDisposed && cboPartSelector.SelectedItem is PartSelectItem firstPart)
            {
                DisplaySelectedPart(firstPart);
            }
        }

        private void cboPartSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            if (cboPartSelector.SelectedItem is PartSelectItem part)
            {
                DisplaySelectedPart(part);
            }
        }

        private void DisplaySelectedPart(PartSelectItem part)
        {
            if (part == null || this.IsDisposed) return;

            lblPartNameVal.Text = part.PartName;
            lblCategoryVal.Text = part.Category;
            lblStockVal.Text = string.Format("{0} units", part.StockQuantity);
            lblReorderVal.Text = string.Format("{0} units", part.ReorderPoint);
            lblPriceVal.Text = string.Format("\u20B1{0:N2}", part.UnitPrice);

            if (part.StockQuantity <= part.ReorderPoint)
            {
                lblStockVal.ForeColor = Color.Firebrick;
                lblReorderAlert.Visible = true;
                lblReorderAlert.Text = "Warning:  LOW STOCK ALERT: At or below reorder threshold!";
            }
            else
            {
                lblStockVal.ForeColor = Color.FromArgb(5, 150, 105);
                lblReorderAlert.Visible = false;
            }

            HighlightGridRow(part.PartId);
        }

        private void dgvParts_SelectionChanged(object sender, EventArgs e)
        {
            if (isRefreshing || this.IsDisposed || !dgvParts.Columns.Contains("PartId")) return;
            if (dgvParts.CurrentRow != null && dgvParts.CurrentRow.Index >= 0 &&
                dgvParts.CurrentRow.Cells["PartId"].Value != null &&
                dgvParts.CurrentRow.Cells["PartId"].Value != DBNull.Value)
            {
                int selectedId = Convert.ToInt32(dgvParts.CurrentRow.Cells["PartId"].Value);
                if (cboPartSelector.SelectedItem is PartSelectItem current && current.PartId == selectedId) return;

                for (int i = 0; i < cboPartSelector.Items.Count; i++)
                {
                    if (cboPartSelector.Items[i] is PartSelectItem it && it.PartId == selectedId)
                    {
                        cboPartSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void HighlightGridRow(int partId)
        {
            if (this.IsDisposed || !dgvParts.Columns.Contains("PartId")) return;
            bool prev = isRefreshing;
            isRefreshing = true;
            try
            {
                foreach (DataGridViewRow row in dgvParts.Rows)
                {
                    if (row.Cells["PartId"].Value != null && row.Cells["PartId"].Value != DBNull.Value && Convert.ToInt32(row.Cells["PartId"].Value) == partId)
                    {
                        dgvParts.ClearSelection();
                        row.Selected = true;
                        dgvParts.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            finally
            {
                isRefreshing = prev;
            }
        }

        private async void btnRestock_Click(object sender, EventArgs e)
        {
            if (!(cboPartSelector.SelectedItem is PartSelectItem part))
            {
                MessageBox.Show("Please select an inventory part to restock.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qtyToAdd = (int)numRestockQty.Value;
            if (qtyToAdd <= 0)
            {
                MessageBox.Show("Restock quantity must be at least 1 unit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnRestock.Enabled = false;
                await dbService.RestockInventoryPartAsync(part.PartId, qtyToAdd);

                MessageBox.Show(string.Format("Successfully restocked {0} units for {1} ({2})!\nNew stock level: {3} units.",
                    qtyToAdd, part.PartCode, part.PartName, part.StockQuantity + qtyToAdd),
                    "Restock Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int prevId = part.PartId;
                await RefreshPartsTableAsync();

                // Re-select restocked part
                for (int i = 0; i < cboPartSelector.Items.Count; i++)
                {
                    if (cboPartSelector.Items[i] is PartSelectItem it && it.PartId == prevId)
                    {
                        cboPartSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restock failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRestock.Enabled = true;
            }
        }

        private class PartSelectItem
        {
            public int PartId { get; set; }
            public string PartCode { get; set; }
            public string PartName { get; set; }
            public string Category { get; set; }
            public int StockQuantity { get; set; }
            public decimal UnitPrice { get; set; }
            public int ReorderPoint { get; set; }

            public override string ToString()
            {
                return string.Format("{0} \u2022 {1} (Stock: {2})", PartCode, PartName, StockQuantity);
            }
        }
    }
}

