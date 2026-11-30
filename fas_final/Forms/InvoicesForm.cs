using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class InvoicesForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedInvoiceId = null;
        private DataTable invoicesTable = null;
        private bool isDisposingForm = false;

        public TextBox txtAppliedLoyaltyReward => txtRewardName;

        public InvoicesForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvInvoices);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvInvoices != null)
            {
                dgvInvoices.SelectionChanged -= dgvInvoices_SelectionChanged;
            }
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvInvoices != null)
            {
                dgvInvoices.SelectionChanged -= dgvInvoices_SelectionChanged;
            }
            base.OnHandleDestroyed(e);
        }

        private async void InvoicesForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            try
            {
                const string sqlEnsure = @"
                    IF OBJECT_ID('Invoices', 'U') IS NOT NULL AND COL_LENGTH('Invoices', 'LoyaltyRewardName') IS NULL
                        ALTER TABLE Invoices ADD LoyaltyRewardName NVARCHAR(150) NULL;
                    IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'LoyaltyRewardName') IS NULL
                        ALTER TABLE ServiceAppointments ADD LoyaltyRewardName NVARCHAR(150) NULL;";
                await dbService.ExecuteNonQueryAsync(sqlEnsure);
            }
            catch { }

            cboPaymentMethod.Items.Clear();
            cboPaymentMethod.Items.AddRange(new object[] { "GCash", "Cash" });
            cboPaymentMethod.SelectedIndex = 0;

            await PopulateCustomersAsync();
            CalculateTotal();
            await LoadInvoicesAsync();
        }

        private async Task PopulateCustomersAsync()
        {
            try
            {
                var custTable = await dbService.GetCustomersAsync();
                cboCustomer.DataSource = custTable;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerId";

                if (cboPaymentMethod.SelectedIndex == -1) cboPaymentMethod.SelectedIndex = 0;
                if (cboPaymentStatus.SelectedIndex == -1) cboPaymentStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error populating customers: " + ex.Message);
            }
        }

        private async Task LoadInvoicesAsync()
        {
            try
            {
                var table = await dbService.GetInvoicesAsync();
                if (isDisposingForm || this.IsDisposed || dgvInvoices.IsDisposed) return;
                invoicesTable = table;
                dgvInvoices.DataSource = table;
                ApplyInvoiceSearchFilter();

                if (dgvInvoices.Columns.Contains("InvoiceId"))
                {
                    dgvInvoices.Columns["InvoiceId"].Width = 60;
                }
                if (dgvInvoices.Columns.Contains("CustomerId")) dgvInvoices.Columns["CustomerId"].Visible = false;

                if (dgvInvoices.Columns.Contains("ServiceAmount"))
                    dgvInvoices.Columns["ServiceAmount"].DefaultCellStyle.Format = "N2";
                if (dgvInvoices.Columns.Contains("DiscountAmount"))
                {
                    dgvInvoices.Columns["DiscountAmount"].HeaderText = "Discount";
                    dgvInvoices.Columns["DiscountAmount"].DefaultCellStyle.Format = "N2";
                    dgvInvoices.Columns["DiscountAmount"].Width = 85;
                }
                if (dgvInvoices.Columns.Contains("Tax"))
                    dgvInvoices.Columns["Tax"].DefaultCellStyle.Format = "N2";
                if (dgvInvoices.Columns.Contains("TotalAmount"))
                    dgvInvoices.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
                if (dgvInvoices.Columns.Contains("LoyaltyRewardName"))
                {
                    dgvInvoices.Columns["LoyaltyRewardName"].HeaderText = "Applied Reward";
                    dgvInvoices.Columns["LoyaltyRewardName"].Width = 140;
                }

                UiTheme.EnsureReadableColumnWidths(dgvInvoices);
                lblStatusBadge.Text = string.Format("\u25CF {0} Invoices Loaded", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoices: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyInvoiceSearchFilter();
        }

        private void ApplyInvoiceSearchFilter()
        {
            if (invoicesTable == null) return;
            string q = (txtSearch?.Text ?? string.Empty).Trim().Replace("'", "''");
            try
            {
                if (string.IsNullOrEmpty(q))
                {
                    invoicesTable.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    var filters = new System.Collections.Generic.List<string>();
                    if (invoicesTable.Columns.Contains("CustomerName")) filters.Add(string.Format("CustomerName LIKE '%{0}%'", q));
                    if (invoicesTable.Columns.Contains("PaymentMethod")) filters.Add(string.Format("PaymentMethod LIKE '%{0}%'", q));
                    if (invoicesTable.Columns.Contains("PaymentStatus")) filters.Add(string.Format("PaymentStatus LIKE '%{0}%'", q));
                    if (invoicesTable.Columns.Contains("LoyaltyRewardName")) filters.Add(string.Format("LoyaltyRewardName LIKE '%{0}%'", q));
                    if (int.TryParse(q, out int num))
                    {
                        if (invoicesTable.Columns.Contains("InvoiceId")) filters.Add(string.Format("InvoiceId = {0}", num));
                        if (invoicesTable.Columns.Contains("AppointmentId")) filters.Add(string.Format("AppointmentId = {0}", num));
                    }
                    invoicesTable.DefaultView.RowFilter = string.Join(" OR ", filters);
                }
                lblStatusBadge.Text = string.Format("\u25CF {0} Invoices Loaded", invoicesTable.DefaultView.Count);
            }
            catch
            {
                invoicesTable.DefaultView.RowFilter = string.Empty;
            }
        }

        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (isDisposingForm || this.IsDisposed || dgvInvoices == null || dgvInvoices.IsDisposed) return;

            try
            {
                if (dgvInvoices.CurrentRow != null && dgvInvoices.CurrentRow.Index >= 0 && dgvInvoices.Columns.Contains("InvoiceId"))
                {
                    var row = dgvInvoices.CurrentRow;
                    if (row.Cells["InvoiceId"].Value != DBNull.Value && row.Cells["InvoiceId"].Value != null)
                    {
                        selectedInvoiceId = Convert.ToInt32(row.Cells["InvoiceId"].Value);
                        txtAppointmentId.Text = dgvInvoices.Columns.Contains("AppointmentId") ? Convert.ToString(row.Cells["AppointmentId"].Value) : string.Empty;

                        if (dgvInvoices.Columns.Contains("CustomerId") && row.Cells["CustomerId"].Value != DBNull.Value)
                            cboCustomer.SelectedValue = row.Cells["CustomerId"].Value;

                        if (dgvInvoices.Columns.Contains("ServiceAmount") && row.Cells["ServiceAmount"].Value != DBNull.Value)
                            txtServiceAmount.Text = Convert.ToDecimal(row.Cells["ServiceAmount"].Value).ToString("F2");
                        
                        decimal discount = 0m;
                        if (dgvInvoices.Columns.Contains("DiscountAmount") && row.Cells["DiscountAmount"].Value != DBNull.Value)
                            decimal.TryParse(row.Cells["DiscountAmount"].Value.ToString(), out discount);
                        txtDiscount.Text = discount.ToString("F2");

                        if (dgvInvoices.Columns.Contains("Tax") && row.Cells["Tax"].Value != DBNull.Value)
                            txtTax.Text = Convert.ToDecimal(row.Cells["Tax"].Value).ToString("F2");
                        if (dgvInvoices.Columns.Contains("TotalAmount") && row.Cells["TotalAmount"].Value != DBNull.Value)
                            txtTotalAmount.Text = Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("F2");

                        string pm = dgvInvoices.Columns.Contains("PaymentMethod") ? Convert.ToString(row.Cells["PaymentMethod"].Value ?? "GCash") : "GCash";
                        if (pm != "GCash" && pm != "Cash") pm = "GCash";
                        cboPaymentMethod.SelectedItem = pm;
                        cboPaymentStatus.Text = dgvInvoices.Columns.Contains("PaymentStatus") ? Convert.ToString(row.Cells["PaymentStatus"].Value ?? "Pending") : "Pending";

                        DateTime dt;
                        if (dgvInvoices.Columns.Contains("IssuedDate") && DateTime.TryParse(Convert.ToString(row.Cells["IssuedDate"].Value), out dt))
                            dtpIssuedDate.Value = dt;

                        string rewardName = "None";
                        if (dgvInvoices.Columns.Contains("LoyaltyRewardName") &&
                            row.Cells["LoyaltyRewardName"].Value != null &&
                            row.Cells["LoyaltyRewardName"].Value != DBNull.Value)
                        {
                            rewardName = Convert.ToString(row.Cells["LoyaltyRewardName"].Value);
                        }
                        txtRewardName.Text = string.IsNullOrWhiteSpace(rewardName) ? "None" : rewardName;

                        if (string.Equals(txtRewardName.Text, "None", StringComparison.OrdinalIgnoreCase) &&
                            dgvInvoices.Columns.Contains("AppointmentId") &&
                            int.TryParse(Convert.ToString(row.Cells["AppointmentId"].Value), out int apptIdVal))
                        {
                            _ = LoadAppointmentRewardNameAsync(apptIdVal);
                        }
                    }
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("dgvInvoices_SelectionChanged error: " + ex.Message);
            }
        }

        private async Task LoadAppointmentRewardNameAsync(int apptId)
        {
            try
            {
                var appt = await dbService.GetAppointmentDetailsAsync(apptId);
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                if (appt != null && appt.Table.Columns.Contains("LoyaltyRewardName") && appt["LoyaltyRewardName"] != DBNull.Value)
                {
                    string rewardName = Convert.ToString(appt["LoyaltyRewardName"]);
                    if (!string.IsNullOrWhiteSpace(rewardName))
                        txtRewardName.Text = rewardName;
                }
            }
            catch
            {
            }
        }

        private void txtAppointmentId_TextChanged(object sender, EventArgs e)
        {
        }

        private async void txtAppointmentId_Leave(object sender, EventArgs e)
        {
            await AutoFillAppointmentDetailsAsync();
        }

        private async Task AutoFillAppointmentDetailsAsync()
        {
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            if (int.TryParse(txtAppointmentId.Text.Trim(), out int apptId) && apptId > 0)
            {
                try
                {
                    var appt = await dbService.GetAppointmentDetailsAsync(apptId);
                    if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                    if (appt != null)
                    {
                        if (appt["CustomerId"] != DBNull.Value)
                        {
                            cboCustomer.SelectedValue = appt["CustomerId"];
                        }

                        string rewardName = "None";
                        if (appt.Table.Columns.Contains("LoyaltyRewardName") && appt["LoyaltyRewardName"] != DBNull.Value)
                        {
                            rewardName = Convert.ToString(appt["LoyaltyRewardName"]);
                        }

                        decimal discount = 0m;
                        if (appt.Table.Columns.Contains("DiscountAmount") && appt["DiscountAmount"] != DBNull.Value)
                        {
                            discount = Convert.ToDecimal(appt["DiscountAmount"]);
                        }

                        txtRewardName.Text = string.IsNullOrWhiteSpace(rewardName) ? "None" : rewardName;
                        txtDiscount.Text = discount.ToString("F2");

                        string serviceType = Convert.ToString(appt["ServiceType"]);
                        if (string.Equals(serviceType, "Installation", StringComparison.OrdinalIgnoreCase))
                            txtServiceAmount.Text = "2500.00";
                        else if (string.Equals(serviceType, "Repair", StringComparison.OrdinalIgnoreCase))
                            txtServiceAmount.Text = "1800.00";
                        else if (string.Equals(serviceType, "Maintenance", StringComparison.OrdinalIgnoreCase))
                            txtServiceAmount.Text = "1500.00";

                        CalculateTotal();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Appointment autofill error: " + ex.Message);
                }
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void txtServiceAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal service = 0;
            decimal.TryParse(txtServiceAmount.Text.Trim(), out service);
            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text.Trim(), out discount);
            
            // Total Due: TotalAmount = ServiceAmount - DiscountAmount
            decimal total = Math.Max(0m, service - discount);
            decimal taxDeduction = Math.Round(total * 0.12m, 2);

            txtTax.Text = taxDeduction.ToString("F2");
            txtTotalAmount.Text = total.ToString("F2");
        }

        private async Task<bool> ValidateInvoiceInputsAsync(int? excludeInvoiceId, int apptId, decimal service, decimal discount)
        {
            if (apptId <= 0)
            {
                MessageBox.Show("A valid positive Appointment ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Customer is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (service <= 0m)
            {
                MessageBox.Show("Service Amount must be greater than 0.00.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (discount < 0m)
            {
                MessageBox.Show("Discount cannot be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (discount > service)
            {
                MessageBox.Show("Discount cannot exceed the Service Amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!await dbService.AppointmentExistsAsync(apptId))
            {
                MessageBox.Show("Appointment #" + apptId + " was not found in the active tenant database.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (await dbService.InvoiceExistsForAppointmentAsync(apptId, excludeInvoiceId))
            {
                MessageBox.Show("An invoice already exists for Appointment #" + apptId + ". Please select and update the existing invoice instead of creating a duplicate.", "Duplicate Invoice Prevented", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            int apptId = 0;
            if (!int.TryParse(txtAppointmentId.Text.Trim(), out apptId))
            {
                MessageBox.Show("Valid Appointment ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal service = 0;
            decimal.TryParse(txtServiceAmount.Text.Trim(), out service);
            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text.Trim(), out discount);
            decimal tax = 0;
            decimal.TryParse(txtTax.Text.Trim(), out tax);
            decimal total = 0;
            decimal.TryParse(txtTotalAmount.Text.Trim(), out total);

            if (!await ValidateInvoiceInputsAsync(null, apptId, service, discount)) return;

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            string paymentMethod = cboPaymentMethod.Text.Trim();
            if (paymentMethod != "GCash" && paymentMethod != "Cash") paymentMethod = "GCash";

            try
            {
                await dbService.SaveInvoiceAsync(null, apptId, customerId, service, discount, tax, total, paymentMethod, cboPaymentStatus.Text, dtpIssuedDate.Value, txtRewardName.Text.Trim());
                string dbName = Models.SessionContext.CurrentAccount?.DatabaseName ?? "tenant database";
                MessageBox.Show(string.Format("Invoice created and saved to {0} successfully!", dbName), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadInvoicesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedInvoiceId.HasValue)
            {
                MessageBox.Show("Select an invoice to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int apptId = 0;
            int.TryParse(txtAppointmentId.Text.Trim(), out apptId);
            decimal service = 0;
            decimal.TryParse(txtServiceAmount.Text.Trim(), out service);
            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text.Trim(), out discount);
            decimal tax = 0;
            decimal.TryParse(txtTax.Text.Trim(), out tax);
            decimal total = 0;
            decimal.TryParse(txtTotalAmount.Text.Trim(), out total);

            if (!await ValidateInvoiceInputsAsync(selectedInvoiceId.Value, apptId, service, discount)) return;

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            string paymentMethod = cboPaymentMethod.Text.Trim();
            if (paymentMethod != "GCash" && paymentMethod != "Cash") paymentMethod = "GCash";

            try
            {
                await dbService.SaveInvoiceAsync(selectedInvoiceId.Value, apptId, customerId, service, discount, tax, total, paymentMethod, cboPaymentStatus.Text, dtpIssuedDate.Value, txtRewardName.Text.Trim());
                string dbName = Models.SessionContext.CurrentAccount?.DatabaseName ?? "tenant database";
                MessageBox.Show(string.Format("Invoice updated successfully in {0}!", dbName), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadInvoicesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (!selectedInvoiceId.HasValue)
            {
                MessageBox.Show("Please select an invoice row from the list to print its official receipt.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenantName = Models.SessionContext.CurrentAccount?.TenantName ?? "FAS CRM";
            string branchLine = string.Equals(tenantName, "TenantC", StringComparison.OrdinalIgnoreCase)
                ? ("Branch: " + (Models.SessionContext.CurrentAccount?.BranchName ?? Models.SessionContext.SelectedActiveBranchName ?? "Davao Main Branch"))
                : string.Empty;

            int invId = selectedInvoiceId.Value;
            string apptId = txtAppointmentId.Text.Trim();
            string customerName = cboCustomer.Text.Trim();
            string rewardName = string.IsNullOrWhiteSpace(txtRewardName.Text) ? "None" : txtRewardName.Text.Trim();
            string serviceAmt = txtServiceAmount.Text.Trim();
            string discountAmt = txtDiscount.Text.Trim();
            string taxAmt = txtTax.Text.Trim();
            string totalAmt = txtTotalAmount.Text.Trim();
            string payMethod = cboPaymentMethod.Text.Trim();
            string payStatus = cboPaymentStatus.Text.Trim();
            string issued = dtpIssuedDate.Value.ToString("yyyy-MM-dd HH:mm");

            using (var doc = new PrintDocument())
            {
                doc.DocumentName = "FAS_CRM_Receipt_INV_" + invId;
                doc.PrintPage += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    float left = 70f;
                    float right = 680f;
                    float y = 70f;

                    using (var fTitle = new Font("Segoe UI", 18F, FontStyle.Bold))
                    using (var fSub = new Font("Segoe UI", 10F, FontStyle.Regular))
                    using (var fSec = new Font("Segoe UI", 11F, FontStyle.Bold))
                    using (var fBody = new Font("Segoe UI", 10F, FontStyle.Regular))
                    using (var fTotal = new Font("Segoe UI", 13F, FontStyle.Bold))
                    using (var navyBrush = new SolidBrush(Color.FromArgb(26, 74, 122)))
                    using (var darkBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                    using (var mutedBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                    using (var linePen = new Pen(Color.FromArgb(203, 213, 225), 1f))
                    using (var thickPen = new Pen(Color.FromArgb(26, 74, 122), 2.5f))
                    {
                        g.DrawString("FAS CRM - OFFICIAL SERVICE RECEIPT", fTitle, navyBrush, left, y);
                        y += 34f;
                        g.DrawString("Multi-Tenant Aircon Management Suite  |  " + tenantName + (string.IsNullOrEmpty(branchLine) ? "" : "  |  " + branchLine), fSub, mutedBrush, left, y);
                        y += 26f;
                        g.DrawLine(thickPen, left, y, right, y);
                        y += 22f;

                        g.DrawString("Invoice No.:  INV-" + invId.ToString("D5"), fSec, darkBrush, left, y);
                        g.DrawString("Issued Date:  " + issued, fBody, darkBrush, 430f, y);
                        y += 26f;
                        g.DrawString("Appointment ID:  #" + apptId, fBody, darkBrush, left, y);
                        g.DrawString("Payment Status:  " + payStatus.ToUpperInvariant(), fSec, navyBrush, 430f, y);
                        y += 26f;
                        g.DrawString("Customer Name:  " + customerName, fBody, darkBrush, left, y);
                        g.DrawString("Payment Method:  " + payMethod, fBody, darkBrush, 430f, y);
                        y += 32f;

                        g.DrawLine(linePen, left, y, right, y);
                        y += 18f;
                        g.DrawString("BILLING SUMMARY", fSec, navyBrush, left, y);
                        y += 28f;

                        g.DrawString("Aircon Service Charge", fBody, darkBrush, left, y);
                        g.DrawString("PHP " + serviceAmt, fBody, darkBrush, 520f, y);
                        y += 24f;

                        g.DrawString("Loyalty Reward (" + rewardName + ")", fBody, darkBrush, left, y);
                        g.DrawString("- PHP " + discountAmt, fBody, darkBrush, 520f, y);
                        y += 24f;

                        g.DrawString("Included 12% VAT (Deducted / Inclusive)", fBody, mutedBrush, left, y);
                        g.DrawString("PHP " + taxAmt, fBody, mutedBrush, 520f, y);
                        y += 28f;

                        g.DrawLine(thickPen, left, y, right, y);
                        y += 16f;

                        g.DrawString("TOTAL AMOUNT DUE", fTotal, navyBrush, left, y);
                        g.DrawString("PHP " + totalAmt, fTotal, navyBrush, 505f, y);
                        y += 45f;

                        g.DrawLine(linePen, left, y, right, y);
                        y += 18f;
                        g.DrawString("Thank you for choosing FAS CRM Aircon Services! Please retain this official receipt for warranty support.", fSub, mutedBrush, left, y);
                        y += 20f;
                        g.DrawString("Printed on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  |  Cashier/Staff: " + (Models.SessionContext.CurrentAccount?.Username ?? "staff"), fSub, mutedBrush, left, y);
                    }
                };

                try
                {
                    using (var preview = new PrintPreviewDialog())
                    {
                        preview.Document = doc;
                        preview.Width = 900;
                        preview.Height = 700;
                        preview.StartPosition = FormStartPosition.CenterParent;
                        preview.ShowDialog(this);
                    }
                }
                catch (Exception printEx)
                {
                    var saveFallback = MessageBox.Show(
                        "Print Preview could not access a configured printer (" + printEx.Message + ").\n\nWould you like to save the Official Receipt as a text file instead?",
                        "Save Official Receipt",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);
                    if (saveFallback == DialogResult.Yes)
                    {
                        using (var sfd = new SaveFileDialog())
                        {
                            sfd.Filter = "Text Receipt (*.txt)|*.txt";
                            sfd.FileName = "FAS_CRM_Receipt_INV_" + invId.ToString("D5") + ".txt";
                            if (sfd.ShowDialog(this) == DialogResult.OK)
                            {
                                string receiptText =
                                    "============================================================\r\n" +
                                    "            FAS CRM - OFFICIAL SERVICE RECEIPT\r\n" +
                                    "  " + tenantName + (string.IsNullOrEmpty(branchLine) ? "" : " | " + branchLine) + "\r\n" +
                                    "============================================================\r\n" +
                                    "Invoice No.     : INV-" + invId.ToString("D5") + "\r\n" +
                                    "Issued Date     : " + issued + "\r\n" +
                                    "Appointment ID  : #" + apptId + "\r\n" +
                                    "Customer Name   : " + customerName + "\r\n" +
                                    "Payment Method  : " + payMethod + "\r\n" +
                                    "Payment Status  : " + payStatus.ToUpperInvariant() + "\r\n" +
                                    "------------------------------------------------------------\r\n" +
                                    "Service Charge  : PHP " + serviceAmt + "\r\n" +
                                    "Loyalty Reward  : " + rewardName + " (-PHP " + discountAmt + ")\r\n" +
                                    "12% VAT (Incl.) : PHP " + taxAmt + "\r\n" +
                                    "------------------------------------------------------------\r\n" +
                                    "TOTAL DUE       : PHP " + totalAmt + "\r\n" +
                                    "============================================================\r\n" +
                                    "Printed on: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n";
                                System.IO.File.WriteAllText(sfd.FileName, receiptText, new System.Text.UTF8Encoding(true));
                                MessageBox.Show("Official Receipt saved to:\n" + sfd.FileName, "Receipt Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedInvoiceId.HasValue)
            {
                MessageBox.Show("Select an invoice to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete invoice #" + selectedInvoiceId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteInvoiceAsync(selectedInvoiceId.Value);
                    MessageBox.Show("Invoice deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadInvoicesAsync();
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
            selectedInvoiceId = null;
            txtAppointmentId.Text = "1";
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            txtServiceAmount.Text = "1500.00";
            txtDiscount.Text = "0.00";
            txtRewardName.Text = "None";
            CalculateTotal();
            cboPaymentMethod.SelectedIndex = 0;
            cboPaymentStatus.SelectedIndex = 0;
            dtpIssuedDate.Value = DateTime.Now;
            dgvInvoices.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await PopulateCustomersAsync();
            await LoadInvoicesAsync();
            btnRefresh.Enabled = true;
        }
    }
}

