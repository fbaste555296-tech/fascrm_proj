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
    public partial class CreateAssignJobsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable jobsTable;

        public CreateAssignJobsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvJobs);
        }

        private bool isSyncingSelector = false;
        private bool isUpdatingTechDropdown = false;
        private int lastValidTechIndex = -1;

        private async void CreateAssignJobsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            cboServiceType.Items.Clear();
            cboServiceType.Items.AddRange(new object[] { "Installation", "Maintenance", "Repair" });
            cboServiceType.SelectedIndex = 0;

            cboPriority.Items.Clear();
            cboPriority.Items.AddRange(new object[] { "Normal", "High", "VIP / Urgent" });
            cboPriority.SelectedIndex = 0;

            dtpScheduledDate.MinDate = new DateTime(2020, 1, 1);
            dtpScheduledDate.Value = DateTime.Now.AddHours(2);

            await LoadCustomersDropdownAsync();
            await RefreshTechniciansForServiceTypeAsync();
            await LoadJobsTableAsync();
        }

        private async Task LoadCustomersDropdownAsync()
        {
            try
            {
                isSyncingSelector = true;
                cboCustomer.Items.Clear();

                // 1. Load pending booked appointments from ServiceAppointments
                var apptTable = await dbService.GetPendingBookedAppointmentsForJobsAsync();
                foreach (DataRow row in apptTable.Rows)
                {
                    DateTime schedDate = Convert.ToDateTime(row["AppointmentDate"]);
                    int? techId = row["TechnicianId"] != DBNull.Value ? (int?)Convert.ToInt32(row["TechnicianId"]) : null;
                    cboCustomer.Items.Add(new JobSelectorItem
                    {
                        AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                        AppointmentCode = Convert.ToString(row["AppointmentCode"]),
                        CustomerId = Convert.ToInt32(row["CustomerId"]),
                        CustomerCode = Convert.ToString(row["CustomerCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        Address = Convert.ToString(row["Address"]),
                        ServiceType = Convert.ToString(row["ServiceType"]),
                        ScheduledDate = schedDate,
                        TechnicianId = techId,
                        Notes = Convert.ToString(row["Notes"])
                    });
                }

                // 2. Load active customers
                var table = await dbService.GetActiveCustomersListAsync();
                foreach (DataRow row in table.Rows)
                {
                    cboCustomer.Items.Add(new JobSelectorItem
                    {
                        CustomerId = Convert.ToInt32(row["CustomerId"]),
                        CustomerCode = Convert.ToString(row["CustomerCode"]),
                        CustomerName = Convert.ToString(row["CustomerName"]),
                        Address = Convert.ToString(row["Address"])
                    });
                }

                if (cboCustomer.Items.Count > 0)
                {
                    cboCustomer.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers & appointments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isSyncingSelector = false;
            }

            if (cboCustomer.SelectedItem is JobSelectorItem firstItem)
            {
                await ApplySelectedItemAsync(firstItem);
            }
        }

        private async void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isSyncingSelector) return;
            if (cboCustomer.SelectedItem is JobSelectorItem item)
            {
                await ApplySelectedItemAsync(item);
            }
        }

        private async Task ApplySelectedItemAsync(JobSelectorItem item)
        {
            if (item == null) return;
            isSyncingSelector = true;
            try
            {
                if (item.ScheduledDate.HasValue)
                {
                    if (dtpScheduledDate.MinDate > item.ScheduledDate.Value)
                    {
                        dtpScheduledDate.MinDate = new DateTime(2020, 1, 1);
                    }
                    dtpScheduledDate.Value = item.ScheduledDate.Value;
                }
                else
                {
                    dtpScheduledDate.Value = DateTime.Now.AddHours(2);
                }

                if (!string.IsNullOrEmpty(item.ServiceType))
                {
                    for (int i = 0; i < cboServiceType.Items.Count; i++)
                    {
                        if (string.Equals(cboServiceType.Items[i]?.ToString(), item.ServiceType, StringComparison.OrdinalIgnoreCase))
                        {
                            cboServiceType.SelectedIndex = i;
                            break;
                        }
                    }
                }

                await RefreshTechniciansForServiceTypeAsync();

                if (item.TechnicianId.HasValue && item.TechnicianId.Value > 0)
                {
                    for (int i = 0; i < cboTechnician.Items.Count; i++)
                    {
                        if (cboTechnician.Items[i] is TechSelectItem tech && tech.TechnicianId == item.TechnicianId.Value && tech.IsAvailable)
                        {
                            cboTechnician.SelectedIndex = i;
                            break;
                        }
                    }
                }

                txtNotes.Text = item.Notes ?? string.Empty;
            }
            finally
            {
                isSyncingSelector = false;
            }
        }

        private async Task RefreshTechniciansForServiceTypeAsync()
        {
            string selectedType = cboServiceType.SelectedItem?.ToString() ?? "Installation";
            int? currentApptId = (cboCustomer.SelectedItem as JobSelectorItem)?.AppointmentId;
            DateTime schedDate = dtpScheduledDate.Value;

            try
            {
                var table = await dbService.GetTechniciansBySpecialtyAsync(selectedType);
                var bookedTechIds = await dbService.GetBookedTechnicianIdsAsync(schedDate, currentApptId);

                isUpdatingTechDropdown = true;
                cboTechnician.Items.Clear();

                var items = new System.Collections.Generic.List<TechSelectItem>();
                foreach (DataRow row in table.Rows)
                {
                    int techId = Convert.ToInt32(row["TechnicianId"]);
                    bool isBooked = bookedTechIds.Contains(techId);

                    items.Add(new TechSelectItem
                    {
                        TechnicianId = techId,
                        FullName = Convert.ToString(row["FullName"]),
                        Specialization = Convert.ToString(row["Specialization"]),
                        IsAvailable = !isBooked
                    });
                }

                foreach (var it in items)
                {
                    cboTechnician.Items.Add(it);
                }

                int totalCount = items.Count;
                int availableCount = 0;
                foreach (var it in items)
                {
                    if (it.IsAvailable) availableCount++;
                }
                int bookedCount = totalCount - availableCount;

                int targetIndex = -1;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].IsAvailable)
                    {
                        targetIndex = i;
                        break;
                    }
                }

                cboTechnician.SelectedIndex = targetIndex;
                lastValidTechIndex = targetIndex;

                if (totalCount == 0)
                {
                    lblTechStatus.Text = string.Format("Warning:  No technicians found specializing in {0}", selectedType);
                    lblTechStatus.ForeColor = Color.Firebrick;
                    btnCreateJob.Enabled = false;
                }
                else if (availableCount == 0)
                {
                    cboTechnician.SelectedIndex = -1;
                    btnCreateJob.Enabled = false;
                    lblTechStatus.Text = string.Format("Warning:  All {0} {1} technicians are booked at this schedule", totalCount, selectedType);
                    lblTechStatus.ForeColor = Color.Firebrick;
                }
                else if (bookedCount > 0)
                {
                    btnCreateJob.Enabled = true;
                    lblTechStatus.Text = string.Format("Notice: {0} of {1} {2} technicians unavailable at this schedule", bookedCount, totalCount, selectedType);
                    lblTechStatus.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    btnCreateJob.Enabled = true;
                    lblTechStatus.Text = string.Format("\u2713 {0} active {1} technicians available", availableCount, selectedType);
                    lblTechStatus.ForeColor = Color.FromArgb(5, 150, 105);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technicians: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isUpdatingTechDropdown = false;
            }
        }

        private void cboTechnician_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cboTechnician.Items.Count) return;

            var item = cboTechnician.Items[e.Index] as TechSelectItem;
            bool isAvailable = item != null ? item.IsAvailable : true;
            string text = item != null ? item.ToString() : cboTechnician.Items[e.Index].ToString();

            if (!isAvailable)
            {
                using (var bgBrush = new SolidBrush(Color.FromArgb(243, 244, 246)))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                }
                using (var grayBrush = new SolidBrush(Color.FromArgb(156, 163, 175)))
                {
                    using (var italicFont = new Font(e.Font, FontStyle.Italic))
                    {
                        e.Graphics.DrawString(text, italicFont, grayBrush, e.Bounds.X + 2, e.Bounds.Y + 2);
                    }
                }
            }
            else
            {
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    e.DrawBackground();
                    using (var brush = new SolidBrush(e.ForeColor))
                    {
                        e.Graphics.DrawString(text, e.Font, brush, e.Bounds.X + 2, e.Bounds.Y + 2);
                    }
                }
                else
                {
                    using (var bgBrush = new SolidBrush(cboTechnician.BackColor))
                    {
                        e.Graphics.FillRectangle(bgBrush, e.Bounds);
                    }
                    using (var brush = new SolidBrush(Color.FromArgb(17, 24, 39)))
                    {
                        e.Graphics.DrawString(text, e.Font, brush, e.Bounds.X + 2, e.Bounds.Y + 2);
                    }
                }
            }

            e.DrawFocusRectangle();
        }

        private void cboTechnician_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdatingTechDropdown) return;

            if (cboTechnician.SelectedItem is TechSelectItem item)
            {
                if (!item.IsAvailable)
                {
                    int firstAvailableIndex = -1;
                    for (int i = 0; i < cboTechnician.Items.Count; i++)
                    {
                        if (cboTechnician.Items[i] is TechSelectItem it && it.IsAvailable && it.TechnicianId > 0)
                        {
                            firstAvailableIndex = i;
                            break;
                        }
                    }

                    isUpdatingTechDropdown = true;
                    try
                    {
                        if (firstAvailableIndex >= 0)
                        {
                            cboTechnician.SelectedIndex = firstAvailableIndex;
                            lastValidTechIndex = firstAvailableIndex;
                        }
                        else
                        {
                            cboTechnician.SelectedIndex = -1;
                            lastValidTechIndex = -1;
                        }
                    }
                    finally
                    {
                        isUpdatingTechDropdown = false;
                    }
                    return;
                }

                lastValidTechIndex = cboTechnician.SelectedIndex;
            }
        }

        private async void dtpScheduledDate_ValueChanged(object sender, EventArgs e)
        {
            if (isSyncingSelector) return;
            await RefreshTechniciansForServiceTypeAsync();
        }

        private async void cboServiceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isSyncingSelector) return;
            await RefreshTechniciansForServiceTypeAsync();
        }

        public async Task LoadJobsTableAsync()
        {
            try
            {
                jobsTable = await dbService.GetDispatchableJobsAsync();
                if (this.IsDisposed || !this.IsHandleCreated) return;

                dgvJobs.DataSource = jobsTable;
                UiTheme.EnsureReadableColumnWidths(dgvJobs);

                if (dgvJobs.Rows.Count > 0)
                {
                    dgvJobs.ClearSelection();
                    dgvJobs.Rows[0].Selected = true;
                    dgvJobs.FirstDisplayedScrollingRowIndex = 0;
                }

                lblStatusBadge.Text = string.Format("\u25CF {0} Service Jobs", jobsTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading service jobs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCreateJob_Click(object sender, EventArgs e)
        {
            if (!(cboCustomer.SelectedItem is JobSelectorItem item))
            {
                MessageBox.Show("Please select a customer or booked appointment.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string serviceType = cboServiceType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(serviceType))
            {
                MessageBox.Show("Please select a valid service type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(cboTechnician.SelectedItem is TechSelectItem tech) || !tech.IsAvailable || tech.TechnicianId <= 0)
            {
                MessageBox.Show("Please select an available technician matching the service type.\n\nUnavailable (booked) technicians cannot be selected.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime scheduledDate = dtpScheduledDate.Value;

            string priority = cboPriority.SelectedItem?.ToString() ?? "Normal";
            string notes = txtNotes.Text.Trim();

            try
            {
                btnCreateJob.Enabled = false;

                // Enforce double booking check (excluding current appointment if re-assigning)
                bool isDoubleBooked = await dbService.IsTechnicianDoubleBookedAsync(tech.TechnicianId, scheduledDate, item.AppointmentId);
                if (isDoubleBooked)
                {
                    MessageBox.Show(string.Format("Technician {0} is already booked for another service job within 1 hour of {1:MMM dd, yyyy h:mm tt}.\nPlease choose another technician or adjust the scheduled time.",
                        tech.FullName, scheduledDate), "Technician Double-Booking Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string createdJobCode;
                if (item.AppointmentId.HasValue)
                {
                    createdJobCode = await dbService.AssignExistingAppointmentJobAsync(item.AppointmentId.Value, item.CustomerId, serviceType, tech.TechnicianId, scheduledDate, priority, notes);
                }
                else
                {
                    createdJobCode = await dbService.CreateAndAssignServiceJobAsync(item.CustomerId, serviceType, tech.TechnicianId, scheduledDate, priority, notes);
                }

                // Immediately reload grid, badge count, and form inputs so new work order appears at Row 0
                txtNotes.Clear();
                if (cboPriority.Items.Count > 0) cboPriority.SelectedIndex = 0;
                await LoadJobsTableAsync();
                await LoadCustomersDropdownAsync();

                MessageBox.Show(string.Format("Service Job {0} successfully assigned to {1}!\n\nCustomer: {2}\nService: {3}\nScheduled: {4:MMM dd, yyyy h:mm tt}\nPriority: {5}",
                    createdJobCode, tech.FullName, item.CustomerName, serviceType, scheduledDate, priority),
                    "Job Created & Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to create/assign service job: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnCreateJob.Enabled = true;
                }
            }
        }

        private class JobSelectorItem
        {
            public int? AppointmentId { get; set; }
            public string AppointmentCode { get; set; }
            public int CustomerId { get; set; }
            public string CustomerCode { get; set; }
            public string CustomerName { get; set; }
            public string Address { get; set; }
            public string ServiceType { get; set; }
            public DateTime? ScheduledDate { get; set; }
            public int? TechnicianId { get; set; }
            public string Notes { get; set; }

            public override string ToString()
            {
                if (AppointmentId.HasValue && !string.IsNullOrEmpty(AppointmentCode))
                {
                    return string.Format("{0} \u2022 {1}  -  {2} ({3:M/d/yyyy h:mm tt})",
                        AppointmentCode, CustomerName, ServiceType, ScheduledDate);
                }
                return string.Format("{0} \u2022 {1} ({2})", CustomerCode, CustomerName, Address);
            }
        }

        private class TechSelectItem
        {
            public int TechnicianId { get; set; }
            public string FullName { get; set; }
            public string Specialization { get; set; }
            public bool IsAvailable { get; set; } = true;

            public override string ToString()
            {
                return IsAvailable ? string.Format("{0} ({1})", FullName, Specialization)
                                   : string.Format("{0} ({1})  -  Unavailable (Booked)", FullName, Specialization);
            }
        }
    }
}

