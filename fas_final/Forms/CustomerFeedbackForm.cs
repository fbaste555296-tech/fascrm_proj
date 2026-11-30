using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class CustomerFeedbackForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private int? selectedFeedbackId = null;
        private bool isDisposingForm = false;

        public CustomerFeedbackForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvFeedback);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvFeedback != null)
                dgvFeedback.SelectionChanged -= dgvFeedback_SelectionChanged;
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvFeedback != null)
                dgvFeedback.SelectionChanged -= dgvFeedback_SelectionChanged;
            base.OnHandleDestroyed(e);
        }

        private async void CustomerFeedbackForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await PopulateCustomersAsync();
            if (cboRating.SelectedIndex == -1) cboRating.SelectedIndex = 0;
            await LoadFeedbackAsync();
        }

        private async Task PopulateCustomersAsync()
        {
            try
            {
                var custTable = await dbService.GetCustomersAsync();
                cboCustomer.DataSource = custTable;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerId";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error populating customers: " + ex.Message);
            }
        }

        private async Task LoadFeedbackAsync()
        {
            try
            {
                var table = await dbService.GetCustomerFeedbackAsync();
                dgvFeedback.DataSource = table;

                UiTheme.EnsureReadableColumnWidths(dgvFeedback);

                if (dgvFeedback.Columns.Contains("CustomerId")) dgvFeedback.Columns["CustomerId"].Visible = false;
                if (dgvFeedback.Columns.Contains("FeedbackId")) dgvFeedback.Columns["FeedbackId"].Width = 70;
                if (dgvFeedback.Columns.Contains("CustomerName")) dgvFeedback.Columns["CustomerName"].Width = 160;
                if (dgvFeedback.Columns.Contains("AppointmentId")) dgvFeedback.Columns["AppointmentId"].Width = 100;
                if (dgvFeedback.Columns.Contains("Rating")) dgvFeedback.Columns["Rating"].Width = 70;
                if (dgvFeedback.Columns.Contains("RecordedDate")) dgvFeedback.Columns["RecordedDate"].Width = 140;
                if (dgvFeedback.Columns.Contains("Comments"))
                {
                    dgvFeedback.Columns["Comments"].MinimumWidth = 300;
                    dgvFeedback.Columns["Comments"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Feedback Entries", table.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading feedback: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFeedback_SelectionChanged(object sender, EventArgs e)
        {
            if (isDisposingForm || this.IsDisposed || dgvFeedback == null || dgvFeedback.IsDisposed) return;

            try
            {
                if (dgvFeedback.CurrentRow != null && dgvFeedback.CurrentRow.Index >= 0 && dgvFeedback.Columns.Contains("FeedbackId"))
                {
                    var row = dgvFeedback.CurrentRow;
                    if (row.Cells["FeedbackId"].Value != DBNull.Value && row.Cells["FeedbackId"].Value != null)
                    {
                        selectedFeedbackId = Convert.ToInt32(row.Cells["FeedbackId"].Value);
                        if (dgvFeedback.Columns.Contains("CustomerId") && row.Cells["CustomerId"].Value != DBNull.Value)
                            cboCustomer.SelectedValue = row.Cells["CustomerId"].Value;

                        txtAppointmentId.Text = dgvFeedback.Columns.Contains("AppointmentId") ? Convert.ToString(row.Cells["AppointmentId"].Value) : string.Empty;
                        int rating = 5;
                        if (dgvFeedback.Columns.Contains("Rating") && row.Cells["Rating"].Value != DBNull.Value && row.Cells["Rating"].Value != null)
                            int.TryParse(Convert.ToString(row.Cells["Rating"].Value), out rating);
                        if (cboRating.Items.Count > 0)
                            cboRating.SelectedIndex = Math.Max(0, Math.Min(cboRating.Items.Count - 1, 5 - rating));

                        txtComments.Text = dgvFeedback.Columns.Contains("Comments") ? Convert.ToString(row.Cells["Comments"].Value ?? string.Empty) : string.Empty;
                        DateTime dt;
                        if (dgvFeedback.Columns.Contains("RecordedDate") && DateTime.TryParse(Convert.ToString(row.Cells["RecordedDate"].Value), out dt))
                            dtpRecordedDate.Value = dt;
                    }
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("dgvFeedback_SelectionChanged error: " + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int apptId = 0;
            if (!int.TryParse(txtAppointmentId.Text.Trim(), out apptId) || apptId <= 0)
            {
                MessageBox.Show("A valid positive Appointment ID is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string comments = txtComments.Text.Trim();
            if (string.IsNullOrWhiteSpace(comments))
            {
                MessageBox.Show("Please enter customer feedback or complaint comments.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await dbService.AppointmentExistsAsync(apptId))
            {
                MessageBox.Show("Appointment #" + apptId + " was not found. Please enter an existing Appointment ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            int rating = 5 - cboRating.SelectedIndex;

            try
            {
                DateTime recordedNow = DateTime.Now;
                dtpRecordedDate.Value = recordedNow;
                await dbService.SaveCustomerFeedbackAsync(null, customerId, apptId, rating, comments, recordedNow);
                MessageBox.Show("Customer feedback recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadFeedbackAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save feedback: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedFeedbackId.HasValue)
            {
                MessageBox.Show("Please select a feedback entry to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int apptId = 0;
            int.TryParse(txtAppointmentId.Text.Trim(), out apptId);
            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            int rating = 5 - cboRating.SelectedIndex;

            try
            {
                await dbService.SaveCustomerFeedbackAsync(selectedFeedbackId.Value, customerId, apptId, rating, txtComments.Text.Trim(), dtpRecordedDate.Value);
                MessageBox.Show("Customer feedback updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadFeedbackAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedFeedbackId.HasValue)
            {
                MessageBox.Show("Please select a feedback entry to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete feedback #" + selectedFeedbackId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteCustomerFeedbackAsync(selectedFeedbackId.Value);
                    MessageBox.Show("Feedback deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadFeedbackAsync();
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
            selectedFeedbackId = null;
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            txtAppointmentId.Text = "3";
            cboRating.SelectedIndex = 0;
            txtComments.Clear();
            dtpRecordedDate.Value = DateTime.Now;
            dgvFeedback.ClearSelection();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await PopulateCustomersAsync();
            await LoadFeedbackAsync();
            btnRefresh.Enabled = true;
        }
    }
}

