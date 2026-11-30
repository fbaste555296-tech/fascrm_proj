using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class ServiceAppointmentsForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();
        private DataTable allTechniciansTable = null;
        private int? selectedAppointmentId = null;
        private int policyCutoffHours = 24;
        private string policyTerms = "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";
        private bool allowLateOverride = true;
        private bool isDisposingForm = false;

        public ServiceAppointmentsForm()
        {
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvAppointments);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isDisposingForm = true;
            if (dgvAppointments != null)
            {
                dgvAppointments.SelectionChanged -= dgvAppointments_SelectionChanged;
            }
            base.OnFormClosing(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            isDisposingForm = true;
            if (dgvAppointments != null)
            {
                dgvAppointments.SelectionChanged -= dgvAppointments_SelectionChanged;
            }
            base.OnHandleDestroyed(e);
        }

        private static object GetSafeCellValue(DataGridViewRow row, string columnName)
        {
            if (row == null || row.DataGridView == null || row.DataGridView.IsDisposed) return null;
            var cols = row.DataGridView.Columns;
            if (cols == null || !cols.Contains(columnName)) return null;
            int idx = cols[columnName].Index;
            if (idx < 0 || idx >= row.Cells.Count) return null;
            var val = row.Cells[idx].Value;
            return val == DBNull.Value ? null : val;
        }

        private async void ServiceAppointmentsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await dbService.EnsureAppointmentLoyaltyColumnsAsync();
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            await LoadPolicySettingsAsync();
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            await PopulateDropdownsAsync();
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            await LoadAppointmentsAsync();
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            ClearForm();
        }

        private async Task LoadPolicySettingsAsync()
        {
            try
            {
                var row = await dbService.GetCancellationPolicyAsync();
                if (row != null)
                {
                    if (row["CancellationCutoffHours"] != DBNull.Value)
                        policyCutoffHours = Convert.ToInt32(row["CancellationCutoffHours"]);
                    if (row["AllowLateCancellationWithOverride"] != DBNull.Value)
                        allowLateOverride = Convert.ToBoolean(row["AllowLateCancellationWithOverride"]);
                    if (row["CancellationPolicyTerms"] != DBNull.Value)
                        policyTerms = Convert.ToString(row["CancellationPolicyTerms"]);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Policy load error: " + ex.Message);
            }
        }

        private void UpdatePolicyNotice()
        {
            if (lblPolicyNotice == null) return;
            DateTime deadline = dtpScheduledDate.Value.AddHours(-policyCutoffHours);
            lblPolicyNotice.Text = string.Format("Cancellation Policy: Cutoff {0}h prior \u2022 Deadline: {1:yyyy-MM-dd HH:mm} \u2022 Late cancels require Mgr/Admin override",
                policyCutoffHours, deadline);
        }

        private async void dtpScheduledDate_ValueChanged(object sender, EventArgs e)
        {
            if (isBindingAppointments || isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            try
            {
                UpdatePolicyNotice();
                await UpdateTechnicianAvailabilityAsync(cboServiceType.Text, dtpScheduledDate.Value);
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("dtpScheduledDate_ValueChanged error: " + ex.Message); }
        }

        private async Task PopulateDropdownsAsync()
        {
            try
            {
                // Customers (Display CustomerName and Code, with search capability)
                var custTable = await dbService.GetCustomersAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                cboCustomer.DataSource = custTable;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerId";

                // Technicians
                allTechniciansTable = await dbService.GetTechniciansAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

                if (cboServiceType.SelectedIndex == -1) cboServiceType.SelectedIndex = 0;
                await UpdateTechnicianAvailabilityAsync(cboServiceType.Text, dtpScheduledDate.Value);
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

                if (cboStatus.SelectedIndex == -1) cboStatus.SelectedIndex = 0;
                await UpdateCustomerLoyaltyDisplayAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Dropdown populate error: " + ex.Message);
            }
        }

        private async void cboServiceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBindingAppointments || isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            try
            {
                await UpdateTechnicianAvailabilityAsync(cboServiceType.Text, dtpScheduledDate.Value);
                await UpdateCustomerLoyaltyDisplayAsync();
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("cboServiceType_SelectedIndexChanged error: " + ex.Message); }
        }

        private async void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isBindingAppointments || isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            try
            {
                await UpdateCustomerLoyaltyDisplayAsync();
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("cboCustomer_SelectedIndexChanged error: " + ex.Message); }
        }

        private void cboLoyaltyDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        public static decimal ParseDiscountAmount(string discountDesc, string rewardName, string serviceType)
        {
            decimal baseRate = 1500m;
            if (string.Equals(serviceType, "Installation", StringComparison.OrdinalIgnoreCase)) baseRate = 2500m;
            else if (string.Equals(serviceType, "Repair", StringComparison.OrdinalIgnoreCase)) baseRate = 1800m;
            else if (string.Equals(serviceType, "Maintenance", StringComparison.OrdinalIgnoreCase)) baseRate = 1500m;

            string combined = ((rewardName ?? "") + " " + (discountDesc ?? "")).ToUpperInvariant();

            // 1. Percentage match (e.g. 10%, 20%, 25%)
            var matchPercent = System.Text.RegularExpressions.Regex.Match(combined, @"(\d+)\s*\%");
            if (matchPercent.Success)
            {
                if (decimal.TryParse(matchPercent.Groups[1].Value, out decimal pct))
                {
                    return Math.Round(baseRate * (pct / 100m), 2);
                }
            }

            // 2. Fixed amount with PHP or OFF (e.g. PHP 300, PHP 1,000, 500 Off)
            var matchFixed = System.Text.RegularExpressions.Regex.Match(combined, @"(?:PHP|P|\$)?\s*([0-9,]+)\s*(?:OFF|DISCOUNT|VOUCHER)");
            if (matchFixed.Success)
            {
                string numStr = matchFixed.Groups[1].Value.Replace(",", "");
                if (decimal.TryParse(numStr, out decimal amt))
                {
                    return amt;
                }
            }

            // 3. Fallback: look for 3 to 4 digit number in text
            var matchNum = System.Text.RegularExpressions.Regex.Match(combined, @"([1-9][0-9]{2,3})");
            if (matchNum.Success)
            {
                string numStr = matchNum.Groups[1].Value.Replace(",", "");
                if (decimal.TryParse(numStr, out decimal amt))
                {
                    return amt;
                }
            }

            return 0m;
        }

        private int loyaltyRefreshVersion = 0;

        private async Task UpdateCustomerLoyaltyDisplayAsync()
        {
            if (isBindingAppointments || isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            int myVersion = System.Threading.Interlocked.Increment(ref loyaltyRefreshVersion);

            if (cboCustomer.SelectedValue == null)
            {
                lblCustomerPoints.Text = "Loyalty Reward Discount (Select customer)";
                lblCustomerPoints.ForeColor = Color.FromArgb(100, 116, 139);
                cboLoyaltyDiscount.Items.Clear();
                cboLoyaltyDiscount.Items.Add(new LoyaltyRewardDropdownItem { RewardId = null, RewardName = "None (No Customer Selected)" });
                cboLoyaltyDiscount.SelectedIndex = 0;
                cboLoyaltyDiscount.Enabled = false;
                return;
            }

            int customerId = 0;
            if (cboCustomer.SelectedValue is int cId)
            {
                customerId = cId;
            }
            else if (cboCustomer.SelectedValue is DataRowView drv)
            {
                customerId = Convert.ToInt32(drv["CustomerId"]);
            }
            else
            {
                int.TryParse(cboCustomer.SelectedValue.ToString(), out customerId);
            }

            if (customerId <= 0) return;

            try
            {
                int points = await dbService.GetCustomerLoyaltyPointsAsync(customerId);
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated || myVersion != loyaltyRefreshVersion) return;
                var rewardsTable = await dbService.GetEligibleLoyaltyRewardsAsync(points);
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated || myVersion != loyaltyRefreshVersion) return;

                string currentServiceType = cboServiceType.Text.Trim();
                if (string.IsNullOrEmpty(currentServiceType)) currentServiceType = "Installation";

                cboLoyaltyDiscount.Items.Clear();

                if (rewardsTable.Rows.Count > 0)
                {
                    lblCustomerPoints.Text = string.Format("Loyalty Balance: {0:N0} pts  -  Eligible Reward Available!", points);
                    lblCustomerPoints.ForeColor = Color.FromArgb(16, 149, 93);

                    cboLoyaltyDiscount.Items.Add(new LoyaltyRewardDropdownItem
                    {
                        RewardId = null,
                        RewardName = "None (Save Points)",
                        DiscountDescription = "No discount applied",
                        PointsRequired = 0,
                        CalculatedDiscount = 0m
                    });

                    foreach (DataRow row in rewardsTable.Rows)
                    {
                        int rId = Convert.ToInt32(row["RewardId"]);
                        string rName = Convert.ToString(row["RewardName"]);
                        int ptsReq = Convert.ToInt32(row["PointsRequired"]);
                        string desc = Convert.ToString(row["DiscountDescription"]);
                        decimal calcDiscount = ParseDiscountAmount(desc, rName, currentServiceType);

                        cboLoyaltyDiscount.Items.Add(new LoyaltyRewardDropdownItem
                        {
                            RewardId = rId,
                            RewardName = rName,
                            PointsRequired = ptsReq,
                            DiscountDescription = desc,
                            CalculatedDiscount = calcDiscount
                        });
                    }

                    cboLoyaltyDiscount.Enabled = true;
                    cboLoyaltyDiscount.SelectedIndex = 0;
                }
                else
                {
                    lblCustomerPoints.Text = string.Format("Loyalty Balance: {0:N0} pts  -  Not enough points for a reward yet", points);
                    lblCustomerPoints.ForeColor = Color.FromArgb(100, 116, 139);

                    cboLoyaltyDiscount.Items.Add(new LoyaltyRewardDropdownItem
                    {
                        RewardId = null,
                        RewardName = "None (Insufficient Points)",
                        DiscountDescription = "Not enough points",
                        PointsRequired = 0,
                        CalculatedDiscount = 0m
                    });
                    cboLoyaltyDiscount.SelectedIndex = 0;
                    cboLoyaltyDiscount.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Loyalty display error: " + ex.Message);
            }
        }

        private bool isUpdatingTechDropdown = false;
        private bool isBindingAppointments = false;
        private int lastValidTechIndex = -1;

        private void cboTechnician_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= cboTechnician.Items.Count) return;

            var item = cboTechnician.Items[e.Index] as TechDropdownItem;
            bool isAvailable = item != null ? item.IsAvailable : true;
            string text = item != null ? item.ToString() : cboTechnician.Items[e.Index].ToString();

            // Background
            if (!isAvailable)
            {
                using (var bgBrush = new SolidBrush(Color.FromArgb(248, 249, 250)))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                }
            }
            else if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                e.DrawBackground();
            }
            else
            {
                using (var bgBrush = new SolidBrush(cboTechnician.BackColor))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                }
            }

            // Text color
            Color textColor = isAvailable
                ? (((e.State & DrawItemState.Selected) == DrawItemState.Selected) ? SystemColors.HighlightText : Color.FromArgb(30, 41, 59))
                : SystemColors.GrayText;

            using (Font itemFont = isAvailable ? new Font(e.Font, FontStyle.Regular) : new Font(e.Font, FontStyle.Italic))
            {
                var textBounds = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 1, e.Bounds.Width - 4, e.Bounds.Height - 2);
                var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(e.Graphics, text, itemFont, textBounds, textColor, flags);
            }

            e.DrawFocusRectangle();
        }

        private void cboTechnician_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isUpdatingTechDropdown) return;

            if (cboTechnician.SelectedItem is TechDropdownItem item)
            {
                if (!item.IsAvailable || item.TechnicianId <= 0)
                {
                    // Revert to first available technician or deselect
                    int firstAvailableIndex = -1;
                    for (int i = 0; i < cboTechnician.Items.Count; i++)
                    {
                        if (cboTechnician.Items[i] is TechDropdownItem it && it.IsAvailable && it.TechnicianId > 0)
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

        private async Task UpdateTechnicianAvailabilityAsync(string serviceType, DateTime scheduledDate, int? preselectedTechId = null)
        {
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            if (allTechniciansTable == null)
            {
                allTechniciansTable = await dbService.GetTechniciansAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            }

            string cleanServiceType = (serviceType ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanServiceType)) cleanServiceType = "Installation";

            // Query booked technician IDs overlapping with this schedule
            var bookedTechIds = await dbService.GetBookedTechnicianIdsAsync(scheduledDate, selectedAppointmentId);
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

            var matchingRows = allTechniciansTable.AsEnumerable()
                .Where(r => string.Equals(r.Field<string>("Status")?.Trim(), "Active", StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(r.Field<string>("Specialization")?.Trim(), cleanServiceType, StringComparison.OrdinalIgnoreCase))
                .ToList();

            isUpdatingTechDropdown = true;
            cboTechnician.DataSource = null;
            cboTechnician.Items.Clear();

            try
            {
                if (matchingRows.Count == 0)
                {
                    var placeholder = new TechDropdownItem
                    {
                        TechnicianId = -1,
                        FullName = string.Format("-- No {0} Technicians Available --", cleanServiceType),
                        Specialization = cleanServiceType,
                        IsAvailable = false
                    };
                    cboTechnician.Items.Add(placeholder);
                    cboTechnician.SelectedIndex = -1;
                    btnAdd.Enabled = false;

                    lblAvailabilityAlert.Text = string.Format("No technicians are available for {0} at this schedule  -  please book another schedule.", cleanServiceType);
                    lblAvailabilityAlert.BackColor = Color.FromArgb(254, 226, 226);
                    lblAvailabilityAlert.ForeColor = Color.FromArgb(153, 27, 27);
                    pnlAvailabilityAlert.BackColor = Color.FromArgb(239, 68, 68);
                    return;
                }

                var items = new System.Collections.Generic.List<TechDropdownItem>();
                foreach (var row in matchingRows)
                {
                    int techId = row.Field<int>("TechnicianId");
                    string name = row.Field<string>("FullName");
                    bool isBooked = bookedTechIds.Contains(techId);

                    items.Add(new TechDropdownItem
                    {
                        TechnicianId = techId,
                        FullName = name,
                        Specialization = cleanServiceType,
                        IsAvailable = !isBooked
                    });
                }

                foreach (var it in items)
                {
                    cboTechnician.Items.Add(it);
                }

                int totalCount = items.Count;
                int availableCount = items.Count(t => t.IsAvailable);
                int bookedCount = totalCount - availableCount;

                // Selection logic: preselected if available, else first available, else none
                int targetIndex = -1;
                if (preselectedTechId.HasValue)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i].TechnicianId == preselectedTechId.Value && items[i].IsAvailable)
                        {
                            targetIndex = i;
                            break;
                        }
                    }
                }

                if (targetIndex == -1)
                {
                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i].IsAvailable)
                        {
                            targetIndex = i;
                            break;
                        }
                    }
                }

                cboTechnician.SelectedIndex = targetIndex;
                lastValidTechIndex = targetIndex;

                // Update Status Banner and + Book Appt Button
                if (availableCount == 0)
                {
                    cboTechnician.SelectedIndex = -1;
                    btnAdd.Enabled = false;
                    lblAvailabilityAlert.Text = string.Format("No technicians are available for {0} at this schedule  -  please book another schedule.", cleanServiceType);
                    lblAvailabilityAlert.BackColor = Color.FromArgb(254, 226, 226);
                    lblAvailabilityAlert.ForeColor = Color.FromArgb(153, 27, 27);
                    pnlAvailabilityAlert.BackColor = Color.FromArgb(239, 68, 68);
                }
                else if (bookedCount > 0)
                {
                    btnAdd.Enabled = true;
                    lblAvailabilityAlert.Text = string.Format("Notice: One or more {0} technicians are unavailable at this schedule. Select an available technician or book another schedule.", cleanServiceType);
                    lblAvailabilityAlert.BackColor = Color.FromArgb(254, 243, 199);
                    lblAvailabilityAlert.ForeColor = Color.FromArgb(146, 64, 14);
                    pnlAvailabilityAlert.BackColor = Color.FromArgb(245, 158, 11);
                }
                else
                {
                    btnAdd.Enabled = true;
                    lblAvailabilityAlert.Text = string.Format("{0} {1} technicians available for this schedule.", availableCount, cleanServiceType);
                    lblAvailabilityAlert.BackColor = Color.FromArgb(240, 253, 244);
                    lblAvailabilityAlert.ForeColor = Color.FromArgb(22, 101, 52);
                    pnlAvailabilityAlert.BackColor = Color.FromArgb(34, 197, 94);
                }
            }
            finally
            {
                isUpdatingTechDropdown = false;
            }
        }

        private async Task LoadAppointmentsAsync()
        {
            if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            isBindingAppointments = true;
            try
            {
                var table = await dbService.GetAppointmentsAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated || dgvAppointments.IsDisposed) return;
                dgvAppointments.DataSource = table;

                if (dgvAppointments.Columns.Contains("AppointmentId"))
                {
                    dgvAppointments.Columns["AppointmentId"].Width = 60;
                }
                if (dgvAppointments.Columns.Contains("AppointmentCode"))
                {
                    dgvAppointments.Columns["AppointmentCode"].Width = 110;
                    dgvAppointments.Columns["AppointmentCode"].HeaderText = "Code";
                }
                if (dgvAppointments.Columns.Contains("CustomerId")) dgvAppointments.Columns["CustomerId"].Visible = false;
                if (dgvAppointments.Columns.Contains("BranchId")) dgvAppointments.Columns["BranchId"].Visible = false;
                if (dgvAppointments.Columns.Contains("TechnicianId")) dgvAppointments.Columns["TechnicianId"].Visible = false;
                if (dgvAppointments.Columns.Contains("AppliedRewardId")) dgvAppointments.Columns["AppliedRewardId"].Visible = false;
                if (dgvAppointments.Columns.Contains("CancellationPolicyTerms")) dgvAppointments.Columns["CancellationPolicyTerms"].Visible = false;

                if (dgvAppointments.Columns.Contains("DiscountAmount"))
                {
                    dgvAppointments.Columns["DiscountAmount"].HeaderText = "Discount";
                    dgvAppointments.Columns["DiscountAmount"].DefaultCellStyle.Format = "N2";
                    dgvAppointments.Columns["DiscountAmount"].Width = 90;
                }
                if (dgvAppointments.Columns.Contains("LoyaltyRewardName"))
                {
                    dgvAppointments.Columns["LoyaltyRewardName"].HeaderText = "Loyalty Reward";
                    dgvAppointments.Columns["LoyaltyRewardName"].Width = 140;
                }

                if (dgvAppointments.Columns.Contains("CancellationDeadline"))
                {
                    dgvAppointments.Columns["CancellationDeadline"].HeaderText = "Cancel Deadline";
                    dgvAppointments.Columns["CancellationDeadline"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    dgvAppointments.Columns["CancellationDeadline"].Width = 130;
                }
                if (dgvAppointments.Columns.Contains("IsLateCancellation"))
                {
                    dgvAppointments.Columns["IsLateCancellation"].HeaderText = "Late Cancel?";
                    dgvAppointments.Columns["IsLateCancellation"].Width = 85;
                }
                if (dgvAppointments.Columns.Contains("ManagerOverrideBy"))
                {
                    dgvAppointments.Columns["ManagerOverrideBy"].HeaderText = "Override By";
                    dgvAppointments.Columns["ManagerOverrideBy"].Width = 100;
                }
                if (dgvAppointments.Columns.Contains("SyncStatus"))
                {
                    dgvAppointments.Columns["SyncStatus"].HeaderText = "Sync";
                    dgvAppointments.Columns["SyncStatus"].Width = 70;
                }

                UiTheme.EnsureReadableColumnWidths(dgvAppointments);

                int staleCount = await dbService.GetStaleAppointmentsCountAsync(3);
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                int pendingSyncCount = await dbService.GetPendingSyncCountAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

                if (staleCount > 0)
                {
                    lblStatusBadge.Text = string.Format("\u25CF {0} Appointments ({1} Inactive >3d)", table.Rows.Count, staleCount);
                    lblStatusBadge.BackColor = Color.FromArgb(254, 243, 199);
                    lblStatusBadge.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else
                {
                    lblStatusBadge.Text = string.Format("\u25CF {0} Appointments{1}", table.Rows.Count,
                        pendingSyncCount > 0 ? " \u2022 " + pendingSyncCount + " pending sync" : "");
                    lblStatusBadge.BackColor = Color.FromArgb(220, 252, 231);
                    lblStatusBadge.ForeColor = Color.FromArgb(22, 101, 52);
                }

                dgvAppointments.ClearSelection();
                dgvAppointments.CurrentCell = null;
                selectedAppointmentId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isBindingAppointments = false;
            }
        }

        private async void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            if (isBindingAppointments || isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
            if (dgvAppointments == null || dgvAppointments.IsDisposed) return;

            try
            {
                if (dgvAppointments.CurrentRow != null && dgvAppointments.CurrentRow.Index >= 0)
                {
                    var row = dgvAppointments.CurrentRow;
                    object apptIdObj = GetSafeCellValue(row, "AppointmentId");
                    if (apptIdObj != null)
                    {
                        // Extract ALL cell values safely BEFORE any await so disposal/navigation can never cause missing column errors
                        int apptId = Convert.ToInt32(apptIdObj);
                        object custIdObj = GetSafeCellValue(row, "CustomerId");
                        object rewardNameObj = GetSafeCellValue(row, "LoyaltyRewardName");
                        object discountObj = GetSafeCellValue(row, "DiscountAmount");
                        string serviceType = Convert.ToString(GetSafeCellValue(row, "ServiceType") ?? "Installation");
                        object techIdObj = GetSafeCellValue(row, "TechnicianId");
                        int? techId = techIdObj != null ? (int?)Convert.ToInt32(techIdObj) : null;
                        string schedStr = Convert.ToString(GetSafeCellValue(row, "ScheduledDate") ?? string.Empty);
                        string statusStr = Convert.ToString(GetSafeCellValue(row, "Status") ?? "Pending");
                        string notesStr = Convert.ToString(GetSafeCellValue(row, "Notes") ?? string.Empty);

                        selectedAppointmentId = apptId;

                        if (custIdObj != null)
                            cboCustomer.SelectedValue = custIdObj;

                        await UpdateCustomerLoyaltyDisplayAsync();
                        if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

                        if (rewardNameObj != null && !string.IsNullOrWhiteSpace(Convert.ToString(rewardNameObj)))
                        {
                            string rName = Convert.ToString(rewardNameObj);
                            decimal disc = discountObj != null ? Convert.ToDecimal(discountObj) : 0m;
                            lblCustomerPoints.Text = string.Format("Reward Applied: {0} (-PHP {1:N2})", rName, disc);
                            lblCustomerPoints.ForeColor = Color.FromArgb(16, 149, 93);
                        }

                        cboServiceType.Text = serviceType;

                        DateTime dt;
                        if (DateTime.TryParse(schedStr, out dt))
                        {
                            if (dt < dtpScheduledDate.MinDate)
                                dtpScheduledDate.MinDate = dt.AddMinutes(-5);
                            dtpScheduledDate.Value = dt;
                        }

                        await UpdateTechnicianAvailabilityAsync(serviceType, dtpScheduledDate.Value, techId);
                        if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;

                        cboStatus.Text = statusStr;
                        txtNotes.Text = notesStr;
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                // Form was disposed while switching modules
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("dgvAppointments_SelectionChanged error: " + ex.Message);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a registered customer from the dropdown.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime sched = dtpScheduledDate.Value;
            if (sched < DateTime.Now)
            {
                MessageBox.Show("Backdated bookings are not allowed. You cannot book an appointment in the past.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime minAllowed = DateTime.Now.AddHours(1);
            if (sched < minAllowed)
            {
                MessageBox.Show(string.Format("Appointment lead time violation: Bookings must be scheduled at least 1 hour from the current time.\n\nCurrent Time: {0:yyyy-MM-dd HH:mm}\nMinimum Allowable Time: {1:yyyy-MM-dd HH:mm}", DateTime.Now, minAllowed), "Lead Time Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedServiceType = cboServiceType.Text.Trim();
            if (selectedServiceType != "Installation" && selectedServiceType != "Maintenance" && selectedServiceType != "Repair")
            {
                MessageBox.Show("Please select a valid Service Type: Installation, Maintenance, or Repair.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            var selectedTech = cboTechnician.SelectedItem as TechDropdownItem;
            if (selectedTech == null || !selectedTech.IsAvailable || selectedTech.TechnicianId <= 0)
            {
                MessageBox.Show(string.Format("Please select an active, available technician specialized in {0}.\n\nUnavailable (booked) technicians cannot be selected.", selectedServiceType), "Technician Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int techId = selectedTech.TechnicianId;

            int? appliedRewardId = null;
            string appliedRewardName = null;
            decimal discountAmount = 0m;
            int pointsToDeduct = 0;

            if (cboLoyaltyDiscount.SelectedItem is LoyaltyRewardDropdownItem chosenReward &&
                chosenReward.RewardId.HasValue && chosenReward.RewardId.Value > 0)
            {
                appliedRewardId = chosenReward.RewardId.Value;
                appliedRewardName = chosenReward.RewardName;
                discountAmount = chosenReward.CalculatedDiscount;
                pointsToDeduct = chosenReward.PointsRequired;
            }

            string finalNotes = txtNotes.Text.Trim();
            if (appliedRewardId.HasValue && !string.IsNullOrEmpty(appliedRewardName))
            {
                string loyaltyTag = string.Format("[Loyalty Applied: {0}]", appliedRewardName);
                if (!finalNotes.Contains("[Loyalty Applied:"))
                {
                    finalNotes = string.IsNullOrWhiteSpace(finalNotes) ? loyaltyTag : finalNotes + " " + loyaltyTag;
                }
            }

            try
            {
                DateTime deadline = sched.AddHours(-policyCutoffHours);

                bool pointsAwarded = await dbService.SaveAppointmentAsync(null, customerId, techId, selectedServiceType, sched, finalNotes, cboStatus.Text, policyCutoffHours, policyTerms, appliedRewardId, appliedRewardName, discountAmount, pointsToDeduct);

                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "user",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Book Appointment",
                    string.Format("Booked appointment for customer ID {0} with Tech ID {1} ({2}) on {3:yyyy-MM-dd HH:mm}" +
                        (appliedRewardId.HasValue ? string.Format(" [Loyalty: {0}, -{1} pts, Disc: PHP {2:N2}]", appliedRewardName, pointsToDeduct, discountAmount) : "") +
                        (pointsAwarded ? " [+5 Loyalty Points Awarded]" : ""),
                        customerId, techId, selectedServiceType, sched));

                string saveLocation = SessionContext.IsLocalDbMode ? "Local DB (Pending Cloud Sync)" : "Cloud DB";
                string rewardNotice = appliedRewardId.HasValue
                    ? string.Format("\n\nLoyalty Reward Applied: {0}\nDiscount: -PHP {1:N2}\nPoints Deducted: -{2:N0} pts", appliedRewardName, discountAmount, pointsToDeduct)
                    : "";
                string pointsNotice = pointsAwarded
                    ? "\n\nLoyalty Points Earned: +5 pts added to customer balance!"
                    : "";

                MessageBox.Show(string.Format("Appointment booked successfully in {0}!\n\nCancellation Cutoff: {1} hours\nCancellation Deadline: {2:yyyy-MM-dd HH:mm}{3}{4}\n\nTerms: {5}",
                    saveLocation, policyCutoffHours, deadline, rewardNotice, pointsNotice, policyTerms), "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadAppointmentsAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                ClearForm(customerId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!selectedAppointmentId.HasValue)
            {
                MessageBox.Show("Please select an appointment row to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime sched = dtpScheduledDate.Value;
            bool isActiveBooking = !string.Equals(cboStatus.Text, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(cboStatus.Text, "LateCancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(cboStatus.Text, "Completed", StringComparison.OrdinalIgnoreCase);

            if (isActiveBooking)
            {
                if (sched < DateTime.Now)
                {
                    MessageBox.Show("Backdated bookings are not allowed. You cannot reschedule an active appointment in the past.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime minAllowed = DateTime.Now.AddHours(1);
                if (sched < minAllowed)
                {
                    MessageBox.Show(string.Format("Appointment lead time violation: Active bookings must be scheduled at least 1 hour from the current time.\n\nCurrent Time: {0:yyyy-MM-dd HH:mm}\nMinimum Allowable Time: {1:yyyy-MM-dd HH:mm}", DateTime.Now, minAllowed), "Lead Time Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string selectedServiceType = cboServiceType.Text.Trim();
            if (selectedServiceType != "Installation" && selectedServiceType != "Maintenance" && selectedServiceType != "Repair")
            {
                MessageBox.Show("Please select a valid Service Type: Installation, Maintenance, or Repair.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
            var selectedTech = cboTechnician.SelectedItem as TechDropdownItem;
            if (selectedTech == null || !selectedTech.IsAvailable || selectedTech.TechnicianId <= 0)
            {
                MessageBox.Show(string.Format("Please select an active, available technician specialized in {0}.\n\nUnavailable (booked) technicians cannot be selected.", selectedServiceType), "Technician Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int techId = selectedTech.TechnicianId;

            try
            {
                bool pointsAwarded = await dbService.SaveAppointmentAsync(selectedAppointmentId.Value, customerId, techId, selectedServiceType, sched, txtNotes.Text.Trim(), cboStatus.Text, policyCutoffHours, policyTerms);
                await DatabaseService.LogSystemActivity(
                    SessionContext.CurrentAccount?.Username ?? "user",
                    SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                    "Update Appointment",
                    string.Format("Updated appointment #{0} (Status: {1}, Tech ID: {2}){3}", selectedAppointmentId.Value, cboStatus.Text, techId,
                        pointsAwarded ? " [+5 Loyalty Points Awarded]" : ""));
                MessageBox.Show(
                    "Appointment updated successfully!" + (pointsAwarded ? "\n\nLoyalty Points Earned: +5 pts added to customer balance!" : ""),
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAppointmentsAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                await UpdateCustomerLoyaltyDisplayAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnQuickStatus_Click(object sender, EventArgs e)
        {
            if (!selectedAppointmentId.HasValue)
            {
                MessageBox.Show("Select an appointment to change status.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newStatus = cboStatus.Text;
            if (string.Equals(newStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                // Route through policy cancellation validation
                btnCancelAppt_Click(sender, e);
                return;
            }

            try
            {
                bool pointsAwarded = await dbService.UpdateAppointmentStatusAsync(selectedAppointmentId.Value, newStatus);
                MessageBox.Show(
                    string.Format("Appointment #{0} status updated to '{1}'.{2}", selectedAppointmentId.Value, newStatus,
                        pointsAwarded ? "\n\nLoyalty Points Earned: +5 pts added to customer balance!" : ""),
                    "Status Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAppointmentsAsync();
                if (isDisposingForm || this.IsDisposed || !this.IsHandleCreated) return;
                await UpdateCustomerLoyaltyDisplayAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCancelAppt_Click(object sender, EventArgs e)
        {
            if (!selectedAppointmentId.HasValue)
            {
                MessageBox.Show("Please select an appointment to cancel.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvAppointments.CurrentRow == null) return;
            var row = dgvAppointments.CurrentRow;

            DateTime schedDate;
            if (!DateTime.TryParse(Convert.ToString(GetSafeCellValue(row, "ScheduledDate")), out schedDate))
                schedDate = dtpScheduledDate.Value;

            int cutoff = policyCutoffHours;
            object cutoffObj = GetSafeCellValue(row, "CancellationCutoffHours");
            if (cutoffObj != null)
                cutoff = Convert.ToInt32(cutoffObj);

            DateTime deadline = schedDate.AddHours(-cutoff);
            object deadlineObj = GetSafeCellValue(row, "CancellationDeadline");
            if (deadlineObj != null)
                deadline = Convert.ToDateTime(deadlineObj);

            bool isPastDeadline = DateTime.Now > deadline;
            string userRole = SessionContext.CurrentAccount?.Role ?? "Receptionist";
            bool isManagerOrAdmin = userRole == "Admin" || userRole == "Manager" || userRole == "Super Admin";

            if (isPastDeadline)
            {
                if (!isManagerOrAdmin)
                {
                    // Receptionist standard cancellation blocked
                    var prompt = MessageBox.Show(
                        string.Format("LATE CANCELLATION BLOCKED\n\nThe cancellation cutoff deadline for Appointment #{0} passed on {1:yyyy-MM-dd HH:mm}.\n(Cutoff window: {2} hours prior to scheduled service).\n\nUnder tenant policy, standard cancellation is BLOCKED.\nLate cancellations require Manager or Admin authorization override.\n\nDo you want to request Manager/Admin Override for this cancellation?",
                            selectedAppointmentId.Value, deadline, cutoff),
                        "Cancellation Cutoff Enforcement",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (prompt != DialogResult.Yes) return;

                    string overrideUser = UiTheme.ShowPrompt("Enter Manager or Admin Username to authorize override:", "Manager/Admin Override Authorization", "managerB");
                    if (string.IsNullOrWhiteSpace(overrideUser))
                    {
                        MessageBox.Show("Override cancelled. The appointment remains in its current status.", "Action Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string reason = UiTheme.ShowPrompt("Enter reason for late cancellation:", "Cancellation Reason", "Customer requested emergency cancellation") ?? "Customer emergency";

                    try
                    {
                        await dbService.CancelAppointmentWithPolicyAsync(selectedAppointmentId.Value, reason, true, overrideUser);
                        await DatabaseService.LogSystemActivity(
                            overrideUser,
                            SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                            "Late Cancel Appointment (Override)",
                            string.Format("Appointment #{0} cancelled with override by {1}. Reason: {2}", selectedAppointmentId.Value, overrideUser, reason));
                        MessageBox.Show(string.Format("Appointment #{0} was cancelled with Manager Override by '{1}'.\nStatus set to: LateCancelled.", selectedAppointmentId.Value, overrideUser), "Late Cancellation Authorized", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadAppointmentsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to cancel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Manager or Admin acting directly
                    var confirm = MessageBox.Show(
                        string.Format("LATE CANCELLATION OVERRIDE\n\nThe cancellation deadline passed on {0:yyyy-MM-dd HH:mm}.\n\nAs {1}, do you want to authorize a Late Cancellation Override for Appointment #{2}?",
                            deadline, userRole, selectedAppointmentId.Value),
                        "Confirm Late Cancellation Override",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes) return;

                    string reason = UiTheme.ShowPrompt("Enter reason for late cancellation override:", "Late Cancellation Reason", "Manager authorized late cancellation") ?? "Manager authorized";

                    try
                    {
                        await dbService.CancelAppointmentWithPolicyAsync(selectedAppointmentId.Value, reason, true, SessionContext.CurrentAccount?.Username);
                        await DatabaseService.LogSystemActivity(
                            SessionContext.CurrentAccount?.Username ?? "user",
                            SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                            "Late Cancel Appointment (Override)",
                            string.Format("Appointment #{0} cancelled with override by {1}. Reason: {2}", selectedAppointmentId.Value, SessionContext.CurrentAccount?.Username, reason));
                        MessageBox.Show(string.Format("Appointment #{0} marked as LateCancelled with override.", selectedAppointmentId.Value), "Late Cancellation Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadAppointmentsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to cancel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // Standard cancellation before deadline
                var confirm = MessageBox.Show(
                    string.Format("Cancel Appointment #{0}?\n\nScheduled: {1:yyyy-MM-dd HH:mm}\nCancellation Deadline: {2:yyyy-MM-dd HH:mm}\n(Within permitted cancellation window)",
                        selectedAppointmentId.Value, schedDate, deadline),
                    "Confirm Standard Cancellation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                string reason = UiTheme.ShowPrompt("Enter cancellation reason (optional):", "Cancellation Reason", "Customer requested cancellation") ?? "Customer requested";

                try
                {
                    await dbService.CancelAppointmentWithPolicyAsync(selectedAppointmentId.Value, reason, false, null);
                    await DatabaseService.LogSystemActivity(
                        SessionContext.CurrentAccount?.Username ?? "user",
                        SessionContext.CurrentAccount?.TenantName ?? "TenantA",
                        "Cancel Appointment",
                        string.Format("Appointment #{0} cancelled. Reason: {1}", selectedAppointmentId.Value, reason));
                    MessageBox.Show(string.Format("Appointment #{0} cancelled successfully.", selectedAppointmentId.Value), "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadAppointmentsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cancellation failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnCancelStale_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Apply 3-Day Inactivity Cancellation Policy?\n\nThis will automatically cancel all pending appointments where there has been no customer response for 3 or more days.",
                "Policy Enforcement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    int count = await dbService.CancelStaleAppointmentsAsync(3);
                    MessageBox.Show(
                        string.Format("3-Day Policy Applied: {0} inactive appointment(s) cancelled successfully.", count),
                        "Policy Enforcement Result",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadAppointmentsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to apply 3-day cancellation policy: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!selectedAppointmentId.HasValue)
            {
                MessageBox.Show("Select an appointment row to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete appointment #" + selectedAppointmentId.Value + "?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    await dbService.DeleteAppointmentAsync(selectedAppointmentId.Value);
                    MessageBox.Show("Appointment deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadAppointmentsAsync();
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

        private void ClearForm(int? keepCustomerId = null)
        {
            isBindingAppointments = true;
            try
            {
                selectedAppointmentId = null;
                if (keepCustomerId.HasValue && cboCustomer.Items.Count > 0)
                {
                    cboCustomer.SelectedValue = keepCustomerId.Value;
                }
                else if (cboCustomer.Items.Count > 0)
                {
                    cboCustomer.SelectedIndex = 0;
                }
                if (cboServiceType.Items.Count > 0) cboServiceType.SelectedIndex = 0;
                if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;

                // Reset MinDate first so transitioning from a past appointment date never throws ArgumentOutOfRangeException
                dtpScheduledDate.MinDate = DateTimePicker.MinimumDateTime;
                dtpScheduledDate.Value = DateTime.Now.AddHours(1).AddMinutes(15);
                dtpScheduledDate.MinDate = DateTime.Now.AddHours(1).AddMinutes(-5);

                txtNotes.Clear();
                if (dgvAppointments != null && !dgvAppointments.IsDisposed)
                {
                    dgvAppointments.ClearSelection();
                    dgvAppointments.CurrentCell = null;
                }
                UpdatePolicyNotice();
            }
            finally
            {
                isBindingAppointments = false;
            }

            // Refresh technician availability & customer loyalty AFTER isBindingAppointments is cleared
            if (!isDisposingForm && !this.IsDisposed && this.IsHandleCreated)
            {
                _ = UpdateTechnicianAvailabilityAsync(cboServiceType.Text, dtpScheduledDate.Value);
                _ = UpdateCustomerLoyaltyDisplayAsync();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadPolicySettingsAsync();
            await PopulateDropdownsAsync();
            await LoadAppointmentsAsync();
            btnRefresh.Enabled = true;
        }
    }
}

