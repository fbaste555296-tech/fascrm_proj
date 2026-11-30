using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class CustomerNotificationsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedNotificationId = null;
        private bool isBindingNotifications = false;
        private bool isDisposingForm = false;

        public CustomerNotificationsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvNotifications);
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            dtpSentAt.Value = DateTime.Now;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvNotifications != null)
                dgvNotifications.SelectionChanged -= dgvNotifications_SelectionChanged;
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvNotifications != null)
                dgvNotifications.SelectionChanged -= dgvNotifications_SelectionChanged;
            base.OnHandleDestroyed(e);
        }

        private async void CustomerNotificationsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            dtpSentAt.Value = DateTime.Now;
            await PopulateCustomersAsync();
            if (isDisposingForm || this.IsDisposed) return;
            if (cboChannel.Items.Count > 0) cboChannel.SelectedIndex = 0; // Email
            if (cboStatus.Items.Count > 0 && cboStatus.SelectedIndex == -1) cboStatus.SelectedIndex = 0;
            await LoadNotificationsAsync();
            if (isDisposingForm || this.IsDisposed) return;
            ClearForm();
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isDisposingForm || this.IsDisposed) return;
            if (cboCustomer.SelectedItem is DataRowView rowView)
            {
                string email = string.Empty;
                if (rowView.Row.Table.Columns.Contains("EmailAddress") && rowView["EmailAddress"] != DBNull.Value)
                {
                    email = Convert.ToString(rowView["EmailAddress"]);
                }
                else if (rowView.Row.Table.Columns.Contains("Email") && rowView["Email"] != DBNull.Value)
                {
                    email = Convert.ToString(rowView["Email"]);
                }

                if (!string.IsNullOrEmpty(email))
                {
                    txtCustomerEmail.Text = email;
                }
            }
        }

        private async Task PopulateCustomersAsync()
        {
            try
            {
                var custTable = await dbService.GetCustomersAsync();
                if (isDisposingForm || this.IsDisposed) return;
                cboCustomer.DataSource = custTable;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerId";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error populating customers: " + ex.Message);
            }
        }

        private async Task LoadNotificationsAsync()
        {
            isBindingNotifications = true;
            try
            {
                var table = await dbService.GetCustomerNotificationsAsync();
                if (isDisposingForm || this.IsDisposed || dgvNotifications.IsDisposed) return;
                dgvNotifications.DataSource = table;

                if (dgvNotifications.Columns.Contains("NotificationId"))
                {
                    dgvNotifications.Columns["NotificationId"].Width = 60;
                }
                if (dgvNotifications.Columns.Contains("CustomerId")) dgvNotifications.Columns["CustomerId"].Visible = false;
                UiTheme.EnsureReadableColumnWidths(dgvNotifications);
                lblStatusBadge.Text = string.Format("\u25CF {0} Notifications", table.Rows.Count);
                dgvNotifications.ClearSelection();
                dgvNotifications.CurrentCell = null;
                selectedNotificationId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notifications: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isBindingNotifications = false;
            }
        }

        private void dgvNotifications_SelectionChanged(object sender, EventArgs e)
        {
            if (isBindingNotifications || isDisposingForm || this.IsDisposed || dgvNotifications == null || dgvNotifications.IsDisposed) return;

            try
            {
                if (dgvNotifications.CurrentRow != null && dgvNotifications.CurrentRow.Index >= 0 && dgvNotifications.Columns.Contains("NotificationId"))
                {
                    var row = dgvNotifications.CurrentRow;
                    if (row.Cells["NotificationId"].Value != DBNull.Value && row.Cells["NotificationId"].Value != null)
                    {
                        selectedNotificationId = Convert.ToInt32(row.Cells["NotificationId"].Value);
                        if (dgvNotifications.Columns.Contains("CustomerId") && row.Cells["CustomerId"].Value != DBNull.Value)
                            cboCustomer.SelectedValue = row.Cells["CustomerId"].Value;

                        txtAppointmentId.Text = dgvNotifications.Columns.Contains("AppointmentId") ? Convert.ToString(row.Cells["AppointmentId"].Value) : string.Empty;
                        cboChannel.Text = dgvNotifications.Columns.Contains("Channel") ? Convert.ToString(row.Cells["Channel"].Value ?? "Email") : "Email";
                        txtMessage.Text = dgvNotifications.Columns.Contains("Message") ? Convert.ToString(row.Cells["Message"].Value ?? string.Empty) : string.Empty;
                        cboStatus.Text = dgvNotifications.Columns.Contains("Status") ? Convert.ToString(row.Cells["Status"].Value ?? "Sent") : "Sent";

                        DateTime dt;
                        if (dgvNotifications.Columns.Contains("SentAt") && DateTime.TryParse(Convert.ToString(row.Cells["SentAt"].Value), out dt))
                            dtpSentAt.Value = dt;
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("dgvNotifications_SelectionChanged: " + ex.Message); }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int apptId = 0;
            if (!int.TryParse(txtAppointmentId.Text.Trim(), out apptId))
            {
                MessageBox.Show("Appointment ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = txtCustomerEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                email = cboCustomer.Text.ToLowerInvariant().Replace(" ", ".") + "@customer.com";
                txtCustomerEmail.Text = email;
            }

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                message = "Your aircon service appointment #" + apptId + " has been scheduled. Please confirm within 3 days or contact us to reschedule.";
                txtMessage.Text = message;
            }

            btnAdd.Enabled = false;

            try
            {
                string channel = cboChannel.Text.Trim();
                if (string.IsNullOrEmpty(channel)) channel = "Email";

                // 1. Dispatch real email via EmailService if Email channel selected
                if (channel == "Email")
                {
                    await EmailService.SendAppointmentEmailAsync(
                        email, 
                        cboCustomer.Text, 
                        "Aircon Service Appointment #" + apptId + " Notification", 
                        message);
                }

                // 2. Record notification in SQL Server database with exact current timestamp
                DateTime sentNow = DateTime.Now;
                dtpSentAt.Value = sentNow;
                await dbService.SaveCustomerNotificationAsync(null, apptId, customerId, channel, message, sentNow, cboStatus.Text);

                MessageBox.Show(
                    string.Format("{0} notification successfully dispatched and recorded!\n\nRecipient: {1}\nChannel: {0}\nPolicy: Stated 3-day confirmation requirement.", channel, email), 
                    channel + " Notification Sent", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);

                await LoadNotificationsAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send notification: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedNotificationId.HasValue)
            {
                MessageBox.Show("Please select a notification to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int apptId = 0;
            int.TryParse(txtAppointmentId.Text.Trim(), out apptId);
            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);

            try
            {
                string channel = cboChannel.Text.Trim();
                if (string.IsNullOrEmpty(channel)) channel = "Email";

                await dbService.SaveCustomerNotificationAsync(selectedNotificationId.Value, apptId, customerId, channel, txtMessage.Text.Trim(), dtpSentAt.Value, cboStatus.Text);
                MessageBox.Show("Notification record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadNotificationsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedNotificationId.HasValue)
            {
                MessageBox.Show("Please select a notification to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete notification #" + selectedNotificationId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteCustomerNotificationAsync(selectedNotificationId.Value);
                    MessageBox.Show("Notification deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadNotificationsAsync();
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
            isBindingNotifications = true;
            try
            {
                selectedNotificationId = null;
                if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
                txtAppointmentId.Text = "1";
                if (cboChannel.Items.Count > 0) cboChannel.SelectedIndex = 0;
                txtCustomerEmail.Clear();
                txtMessage.Clear();
                if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
                dtpSentAt.Value = DateTime.Now;
                if (dgvNotifications != null && !dgvNotifications.IsDisposed)
                {
                    dgvNotifications.ClearSelection();
                    dgvNotifications.CurrentCell = null;
                }
            }
            finally
            {
                isBindingNotifications = false;
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadNotificationsAsync();
            btnRefresh.Enabled = true;
        }
    }
}

