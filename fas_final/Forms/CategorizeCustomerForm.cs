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
    public partial class CategorizeCustomerForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable customersTable;
        private bool isRefreshing = false;

        public CategorizeCustomerForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvCustomers);
        }

        private async void CategorizeCustomerForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            isRefreshing = true;
            try
            {
                cboFilterCategory.Items.Clear();
                cboFilterCategory.Items.AddRange(new object[] { "All", "Residential", "Commercial", "Enterprise" });
                cboFilterCategory.SelectedIndex = 0;

                cboAssignCategory.Items.Clear();
                cboAssignCategory.Items.AddRange(new object[] { "Residential", "Commercial", "Enterprise" });
                cboAssignCategory.SelectedIndex = 0;
            }
            finally
            {
                isRefreshing = false;
            }

            await RefreshCustomerTableAsync();
        }

        public async Task RefreshCustomerTableAsync()
        {
            isRefreshing = true;
            try
            {
                string catFilter = cboFilterCategory.SelectedItem?.ToString() ?? "All";
                string search = txtSearch.Text.Trim();

                customersTable = await dbService.GetCategorizedCustomersAsync(catFilter, search);
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvCustomers.DataSource = customersTable;
                UiTheme.EnsureReadableColumnWidths(dgvCustomers);

                cboCustomerSelector.Items.Clear();
                foreach (DataRow row in customersTable.Rows)
                {
                    cboCustomerSelector.Items.Add(new CustSelectItem
                    {
                        CustomerId = Convert.ToInt32(row["CustomerId"]),
                        CustomerCode = Convert.ToString(row["CustomerCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        Category = Convert.ToString(row["Category"]),
                        Phone = Convert.ToString(row["ContactNumber"]),
                        Address = Convert.ToString(row["Address"])
                    });
                }

                if (cboCustomerSelector.Items.Count > 0)
                {
                    cboCustomerSelector.SelectedIndex = 0;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Categorized Customers", customersTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isRefreshing = false;
            }

            if (!this.IsDisposed && cboCustomerSelector.SelectedItem is CustSelectItem firstCust)
            {
                DisplaySelectedCustomer(firstCust);
            }
        }

        private void cboCustomerSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            if (cboCustomerSelector.SelectedItem is CustSelectItem cust)
            {
                DisplaySelectedCustomer(cust);
            }
        }

        private void DisplaySelectedCustomer(CustSelectItem cust)
        {
            if (cust == null || this.IsDisposed) return;

            lblCodeVal.Text = cust.CustomerCode;
            lblPhoneVal.Text = cust.Phone;
            lblAddressVal.Text = cust.Address;
            lblCurrentCatVal.Text = cust.Category;

            if (cust.Category == "Enterprise")
            {
                lblCurrentCatVal.ForeColor = Color.FromArgb(126, 34, 206);
            }
            else if (cust.Category == "Commercial")
            {
                lblCurrentCatVal.ForeColor = Color.FromArgb(37, 99, 235);
            }
            else
            {
                lblCurrentCatVal.ForeColor = Color.FromArgb(16, 149, 93);
            }

            cboAssignCategory.SelectedItem = cust.Category;
            HighlightGridRow(cust.CustomerId);
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (isRefreshing || this.IsDisposed || !dgvCustomers.Columns.Contains("CustomerId")) return;
            if (dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.Index >= 0 &&
                dgvCustomers.CurrentRow.Cells["CustomerId"].Value != null &&
                dgvCustomers.CurrentRow.Cells["CustomerId"].Value != DBNull.Value)
            {
                int selectedId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerId"].Value);
                if (cboCustomerSelector.SelectedItem is CustSelectItem current && current.CustomerId == selectedId) return;

                for (int i = 0; i < cboCustomerSelector.Items.Count; i++)
                {
                    if (cboCustomerSelector.Items[i] is CustSelectItem it && it.CustomerId == selectedId)
                    {
                        cboCustomerSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void HighlightGridRow(int custId)
        {
            if (this.IsDisposed || !dgvCustomers.Columns.Contains("CustomerId")) return;
            bool prev = isRefreshing;
            isRefreshing = true;
            try
            {
                foreach (DataGridViewRow row in dgvCustomers.Rows)
                {
                    if (row.Cells["CustomerId"].Value != null && row.Cells["CustomerId"].Value != DBNull.Value && Convert.ToInt32(row.Cells["CustomerId"].Value) == custId)
                    {
                        dgvCustomers.ClearSelection();
                        row.Selected = true;
                        dgvCustomers.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            finally
            {
                isRefreshing = prev;
            }
        }

        private async void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            await RefreshCustomerTableAsync();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;
            await RefreshCustomerTableAsync();
        }

        private async void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (!(cboCustomerSelector.SelectedItem is CustSelectItem cust))
            {
                MessageBox.Show("Please select a customer to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newCategory = cboAssignCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newCategory))
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSaveCategory.Enabled = false;
                await dbService.UpdateCustomerCategoryAsync(cust.CustomerId, newCategory);

                MessageBox.Show(string.Format("Customer '{0}' successfully classified as '{1}'!",
                    cust.CustomerName, newCategory), "Category Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int prevId = cust.CustomerId;
                await RefreshCustomerTableAsync();

                // Re-select customer
                for (int i = 0; i < cboCustomerSelector.Items.Count; i++)
                {
                    if (cboCustomerSelector.Items[i] is CustSelectItem it && it.CustomerId == prevId)
                    {
                        cboCustomerSelector.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSaveCategory.Enabled = true;
            }
        }

        private class CustSelectItem
        {
            public int CustomerId { get; set; }
            public string CustomerCode { get; set; }
            public string CustomerName { get; set; }
            public string Category { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }

            public override string ToString()
            {
                return string.Format("{0} \u2022 {1} ({2})", CustomerCode, CustomerName, Category);
            }
        }
    }
}

