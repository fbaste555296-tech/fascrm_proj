using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class CustomerInquiriesForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedInquiryId = null;
        private DataTable inquiriesTable = null;
        private bool isBindingInquiries = false;
        private bool isDisposingForm = false;

        public CustomerInquiriesForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvInquiries);
            dtpDate.Value = DateTime.Now;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvInquiries != null)
                dgvInquiries.SelectionChanged -= dgvInquiries_SelectionChanged;
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvInquiries != null)
                dgvInquiries.SelectionChanged -= dgvInquiries_SelectionChanged;
            base.OnHandleDestroyed(e);
        }

        private async void CustomerInquiriesForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            dtpDate.Value = DateTime.Now;
            if (cboStatus.Items.Count > 0 && cboStatus.SelectedIndex == -1)
            {
                cboStatus.SelectedIndex = 0;
            }
            await PopulateCustomersDropdownAsync();
            await LoadInquiriesAsync();
            ClearForm();
        }

        private async Task PopulateCustomersDropdownAsync()
        {
            try
            {
                var custTable = await dbService.GetCustomersAsync();
                cboCustomerName.DataSource = custTable;
                cboCustomerName.DisplayMember = "FullName";
                cboCustomerName.ValueMember = "CustomerId";
                cboCustomerName.SelectedIndex = -1;
                cboCustomerName.Text = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error populating customers: " + ex.Message);
            }
        }

        private void cboCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCustomerName.SelectedItem is DataRowView drv)
            {
                string phone = Convert.ToString(drv["ContactNumber"] ?? "").Trim();
                string email = Convert.ToString(drv["EmailAddress"] ?? "").Trim();
                if (!string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(email))
                {
                    txtContactInfo.Text = string.Format("{0} / {1}", phone, email);
                }
                else if (!string.IsNullOrEmpty(phone))
                {
                    txtContactInfo.Text = phone;
                }
                else if (!string.IsNullOrEmpty(email))
                {
                    txtContactInfo.Text = email;
                }
            }
        }

        private async Task LoadInquiriesAsync()
        {
            isBindingInquiries = true;
            try
            {
                var table = await dbService.GetCustomerInquiriesAsync();
                if (this.IsDisposed || dgvInquiries.IsDisposed) return;
                inquiriesTable = table;
                dgvInquiries.DataSource = table;
                ApplyInquirySearchFilter();

                if (dgvInquiries.Columns.Contains("InquiryId"))
                {
                    dgvInquiries.Columns["InquiryId"].Width = 70;
                    dgvInquiries.Columns["InquiryId"].HeaderText = "ID";
                }
                if (dgvInquiries.Columns.Contains("CustomerName"))
                {
                    dgvInquiries.Columns["CustomerName"].Width = 160;
                    dgvInquiries.Columns["CustomerName"].HeaderText = "Customer Name";
                }
                if (dgvInquiries.Columns.Contains("ContactInfo"))
                {
                    dgvInquiries.Columns["ContactInfo"].Width = 150;
                    dgvInquiries.Columns["ContactInfo"].HeaderText = "Contact Info";
                }
                if (dgvInquiries.Columns.Contains("ServiceConcern"))
                {
                    dgvInquiries.Columns["ServiceConcern"].Width = 260;
                    dgvInquiries.Columns["ServiceConcern"].HeaderText = "Service Concern";
                }
                if (dgvInquiries.Columns.Contains("InquiryDate"))
                {
                    dgvInquiries.Columns["InquiryDate"].Width = 130;
                    dgvInquiries.Columns["InquiryDate"].HeaderText = "Date";
                }
                if (dgvInquiries.Columns.Contains("Status"))
                {
                    dgvInquiries.Columns["Status"].Width = 100;
                    dgvInquiries.Columns["Status"].HeaderText = "Status";
                }

                UiTheme.EnsureReadableColumnWidths(dgvInquiries);
                lblStatusBadge.Text = string.Format("\u25CF {0} Inquiries", table.Rows.Count);
                dgvInquiries.ClearSelection();
                dgvInquiries.CurrentCell = null;
                selectedInquiryId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inquiries: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isBindingInquiries = false;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyInquirySearchFilter();
        }

        private void ApplyInquirySearchFilter()
        {
            if (inquiriesTable == null) return;
            string q = (txtSearch?.Text ?? string.Empty).Trim().Replace("'", "''");
            isBindingInquiries = true;
            try
            {
                if (string.IsNullOrEmpty(q))
                {
                    inquiriesTable.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    var filters = new System.Collections.Generic.List<string>();
                    if (inquiriesTable.Columns.Contains("CustomerName")) filters.Add(string.Format("CustomerName LIKE '%{0}%'", q));
                    if (inquiriesTable.Columns.Contains("ContactInfo")) filters.Add(string.Format("ContactInfo LIKE '%{0}%'", q));
                    if (inquiriesTable.Columns.Contains("ServiceConcern")) filters.Add(string.Format("ServiceConcern LIKE '%{0}%'", q));
                    if (inquiriesTable.Columns.Contains("Status")) filters.Add(string.Format("Status LIKE '%{0}%'", q));
                    inquiriesTable.DefaultView.RowFilter = string.Join(" OR ", filters);
                }
                lblStatusBadge.Text = string.Format("\u25CF {0} Inquiries", inquiriesTable.DefaultView.Count);
            }
            catch
            {
                inquiriesTable.DefaultView.RowFilter = string.Empty;
            }
            finally
            {
                isBindingInquiries = false;
            }
        }

        private void dgvInquiries_SelectionChanged(object sender, EventArgs e)
        {
            if (isBindingInquiries || isDisposingForm || this.IsDisposed || dgvInquiries == null || dgvInquiries.IsDisposed) return;

            try
            {
                if (dgvInquiries.CurrentRow != null && dgvInquiries.CurrentRow.Index >= 0 && dgvInquiries.Columns.Contains("InquiryId"))
                {
                    var row = dgvInquiries.CurrentRow;
                    if (row.Cells["InquiryId"].Value != DBNull.Value && row.Cells["InquiryId"].Value != null)
                    {
                        selectedInquiryId = Convert.ToInt32(row.Cells["InquiryId"].Value);
                        cboCustomerName.Text = dgvInquiries.Columns.Contains("CustomerName") ? Convert.ToString(row.Cells["CustomerName"].Value ?? string.Empty) : string.Empty;
                        txtContactInfo.Text = dgvInquiries.Columns.Contains("ContactInfo") ? Convert.ToString(row.Cells["ContactInfo"].Value ?? string.Empty) : string.Empty;
                        txtConcern.Text = dgvInquiries.Columns.Contains("ServiceConcern") ? Convert.ToString(row.Cells["ServiceConcern"].Value ?? string.Empty) : string.Empty;

                        string status = dgvInquiries.Columns.Contains("Status") ? Convert.ToString(row.Cells["Status"].Value ?? string.Empty) : string.Empty;
                        if (!string.IsNullOrEmpty(status))
                        {
                            cboStatus.SelectedItem = status;
                        }

                        DateTime dt;
                        if (dgvInquiries.Columns.Contains("InquiryDate") && DateTime.TryParse(Convert.ToString(row.Cells["InquiryDate"].Value), out dt))
                        {
                            dtpDate.Value = dt;
                        }
                    }
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("dgvInquiries_SelectionChanged error: " + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string name = cboCustomerName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Customer Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string status = cboStatus.SelectedItem != null ? cboStatus.SelectedItem.ToString() : "New";
                DateTime inquiryNow = DateTime.Now;
                dtpDate.Value = inquiryNow;
                await dbService.SaveCustomerInquiryAsync(null, name, txtContactInfo.Text.Trim(), txtConcern.Text.Trim(), inquiryNow, status);
                MessageBox.Show("Customer Inquiry logged successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadInquiriesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to log inquiry: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedInquiryId.HasValue)
            {
                MessageBox.Show("Please select an inquiry to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = cboCustomerName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Customer Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string status = cboStatus.SelectedItem != null ? cboStatus.SelectedItem.ToString() : "Pending";
                await dbService.SaveCustomerInquiryAsync(selectedInquiryId.Value, name, txtContactInfo.Text.Trim(), txtConcern.Text.Trim(), dtpDate.Value, status);
                MessageBox.Show("Customer Inquiry updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadInquiriesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update inquiry: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedInquiryId.HasValue)
            {
                MessageBox.Show("Please select an inquiry to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this customer inquiry?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteCustomerInquiryAsync(selectedInquiryId.Value);
                    MessageBox.Show("Inquiry deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadInquiriesAsync();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to delete inquiry: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadInquiriesAsync();
            ClearForm();
        }

        private void ClearForm()
        {
            isBindingInquiries = true;
            try
            {
                selectedInquiryId = null;
                cboCustomerName.SelectedIndex = -1;
                cboCustomerName.Text = string.Empty;
                txtContactInfo.Clear();
                txtConcern.Clear();
                if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
                dtpDate.Value = DateTime.Now;
                if (dgvInquiries != null && !dgvInquiries.IsDisposed)
                {
                    dgvInquiries.ClearSelection();
                    dgvInquiries.CurrentCell = null;
                }
            }
            finally
            {
                isBindingInquiries = false;
            }
        }
    }
}

