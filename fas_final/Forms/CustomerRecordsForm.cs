using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class CustomerRecordsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedCustomerId = null;
        private DataTable customersTable = null;
        private bool isDisposingForm = false;

        public CustomerRecordsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvCustomers);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvCustomers != null)
                dgvCustomers.SelectionChanged -= dgvCustomers_SelectionChanged;
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvCustomers != null)
                dgvCustomers.SelectionChanged -= dgvCustomers_SelectionChanged;
            base.OnHandleDestroyed(e);
        }

        private async void CustomerRecordsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var table = await dbService.GetCustomersAsync();
                if (isDisposingForm || this.IsDisposed || dgvCustomers.IsDisposed) return;
                customersTable = table;
                dgvCustomers.DataSource = table;
                ApplySearchFilter();

                if (dgvCustomers.Columns.Contains("CustomerId"))
                {
                    dgvCustomers.Columns["CustomerId"].Width = 60;
                }
                if (dgvCustomers.Columns.Contains("CustomerCode"))
                {
                    dgvCustomers.Columns["CustomerCode"].Width = 110;
                    dgvCustomers.Columns["CustomerCode"].HeaderText = "Code";
                }
                if (dgvCustomers.Columns.Contains("LoyaltyPoints"))
                {
                    dgvCustomers.Columns["LoyaltyPoints"].Width = 90;
                    dgvCustomers.Columns["LoyaltyPoints"].HeaderText = "Points";
                }
                if (dgvCustomers.Columns.Contains("IsActive"))
                {
                    dgvCustomers.Columns["IsActive"].Width = 70;
                    dgvCustomers.Columns["IsActive"].HeaderText = "Active";
                }

                UiTheme.EnsureReadableColumnWidths(dgvCustomers);
                lblStatusBadge.Text = string.Format("\u25CF {0} Customers Loaded", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            if (customersTable == null) return;
            string q = (txtSearch?.Text ?? string.Empty).Trim().Replace("'", "''");
            try
            {
                if (string.IsNullOrEmpty(q))
                {
                    customersTable.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    var filters = new System.Collections.Generic.List<string>();
                    if (customersTable.Columns.Contains("FullName")) filters.Add(string.Format("FullName LIKE '%{0}%'", q));
                    if (customersTable.Columns.Contains("CustomerCode")) filters.Add(string.Format("CustomerCode LIKE '%{0}%'", q));
                    if (customersTable.Columns.Contains("Email")) filters.Add(string.Format("Email LIKE '%{0}%'", q));
                    if (customersTable.Columns.Contains("Phone")) filters.Add(string.Format("Phone LIKE '%{0}%'", q));
                    customersTable.DefaultView.RowFilter = string.Join(" OR ", filters);
                }
                lblStatusBadge.Text = string.Format("\u25CF {0} Customers Loaded", customersTable.DefaultView.Count);
            }
            catch
            {
                customersTable.DefaultView.RowFilter = string.Empty;
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (isDisposingForm || this.IsDisposed || dgvCustomers == null || dgvCustomers.IsDisposed) return;
            try
            {
                if (dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.Index >= 0 && dgvCustomers.Columns.Contains("CustomerId"))
                {
                    var row = dgvCustomers.CurrentRow;
                    if (row.Cells["CustomerId"].Value != DBNull.Value && row.Cells["CustomerId"].Value != null)
                    {
                        selectedCustomerId = Convert.ToInt32(row.Cells["CustomerId"].Value);
                        txtFullName.Text = dgvCustomers.Columns.Contains("FullName") ? Convert.ToString(row.Cells["FullName"].Value) : string.Empty;
                        txtEmail.Text = dgvCustomers.Columns.Contains("Email") ? Convert.ToString(row.Cells["Email"].Value) : string.Empty;
                        txtPhone.Text = dgvCustomers.Columns.Contains("Phone") ? Convert.ToString(row.Cells["Phone"].Value) : string.Empty;
                        txtAddress.Text = dgvCustomers.Columns.Contains("Address") ? Convert.ToString(row.Cells["Address"].Value) : string.Empty;
                        txtLoyaltyPoints.Text = dgvCustomers.Columns.Contains("LoyaltyPoints") ? Convert.ToString(row.Cells["LoyaltyPoints"].Value ?? "0") : "0";
                        chkIsActive.Checked = !dgvCustomers.Columns.Contains("IsActive") || row.Cells["IsActive"].Value == DBNull.Value || Convert.ToBoolean(row.Cells["IsActive"].Value);
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("dgvCustomers_SelectionChanged: " + ex.Message); }
        }

        private bool ValidateCustomerInputs(out int points)
        {
            points = 0;
            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!SecurityHelper.IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid email address (e.g., customer@example.com) or leave it blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!SecurityHelper.IsValidPhone(txtPhone.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid contact number (7-15 digits) or leave it blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtLoyaltyPoints.Text))
            {
                if (!int.TryParse(txtLoyaltyPoints.Text.Trim(), out points) || points < 0)
                {
                    MessageBox.Show("Loyalty Points must be a non-negative whole number (0 or higher).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateCustomerInputs(out int points)) return;

            try
            {
                await dbService.SaveCustomerAsync(null, txtFullName.Text.Trim(), txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim(), points, chkIsActive.Checked);
                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedCustomerId.HasValue)
            {
                MessageBox.Show("Please select a customer row to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateCustomerInputs(out int points)) return;

            try
            {
                await dbService.SaveCustomerAsync(selectedCustomerId.Value, txtFullName.Text.Trim(), txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim(), points, chkIsActive.Checked);
                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedCustomerId.HasValue)
            {
                MessageBox.Show("Please select a customer row to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete customer #" + selectedCustomerId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteCustomerAsync(selectedCustomerId.Value);
                    MessageBox.Show("Customer removed.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadCustomersAsync();
                }
                catch (System.Data.SqlClient.SqlException sqlEx) when (sqlEx.Number == 547)
                {
                    var deactivate = MessageBox.Show(
                        "This customer has existing appointments, invoices, or feedback records and cannot be permanently deleted to preserve billing history.\n\nWould you like to mark this customer as Inactive instead?",
                        "Preserve Transaction History",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (deactivate == DialogResult.Yes)
                    {
                        await dbService.DeactivateCustomerAsync(selectedCustomerId.Value);
                        MessageBox.Show("Customer marked as Inactive successfully.", "Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        await LoadCustomersAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedCustomerId = null;
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtLoyaltyPoints.Text = "0";
            chkIsActive.Checked = true;
            dgvCustomers.ClearSelection();
            txtFullName.Focus();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadCustomersAsync();
            btnRefresh.Enabled = true;
        }
    }
}

