using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;

namespace fas_final.Forms
{
    public partial class MainDashboardForm : Form
    {
        private Form currentModuleForm = null;
        private Button activeButton = null;
        private ComboBox cmbActiveBranch = null;
        private bool isPopulatingBranches = false;
        private readonly Dictionary<string, ManagerPermissionRule> managerPermissions = new Dictionary<string, ManagerPermissionRule>(StringComparer.OrdinalIgnoreCase);

        public bool IsSigningOut { get; private set; }

        private sealed class ManagerPermissionRule
        {
            public bool CanView { get; set; } = true;
            public bool CanCreate { get; set; } = true;
            public bool CanEdit { get; set; } = true;
            public bool CanDelete { get; set; } = true;
        }

        public MainDashboardForm()
        {
            InitializeComponent();
            if (pnlHeader != null)
            {
                pnlHeader.Resize += (s, e) => LayoutHeader();
                pnlHeader.SizeChanged += (s, e) => LayoutHeader();
            }
            this.Resize += (s, e) => LayoutHeader();
            this.SizeChanged += (s, e) => LayoutHeader();
            this.Shown += (s, e) => LayoutHeader();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            LayoutHeader();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutHeader();
        }

        private void LayoutHeader()
        {
            if (pnlHeader == null || btnLogout == null) return;

            pnlHeader.SuspendLayout();

            // 1. Position Brand container on far left
            if (pnlHeaderBrand != null)
            {
                pnlHeaderBrand.Location = new Point(0, 0);
                pnlHeaderBrand.Size = new Size(200, pnlHeader.ClientSize.Height);
            }

            // 2. Position Right-side controls starting from the rightmost edge of pnlHeader's visible client area
            int headerWidth = pnlHeader.ClientSize.Width > 0 ? pnlHeader.ClientSize.Width : this.ClientSize.Width;
            if (headerWidth <= 0) headerWidth = 1024;
            int curRight = headerWidth - 15; // 15px right margin

            // Sign Out Button (always rightmost and ALWAYS guaranteed visible)
            btnLogout.Anchor = AnchorStyles.None;
            btnLogout.Size = new Size(82, 28);
            btnLogout.Location = new Point(curRight - btnLogout.Width, (pnlHeader.ClientSize.Height - btnLogout.Height) / 2);
            btnLogout.Visible = true;
            btnLogout.BringToFront();
            curRight = btnLogout.Left - 10;

            // User Summary Label
            if (lblUserSummary != null && lblUserSummary.Visible)
            {
                lblUserSummary.Anchor = AnchorStyles.None;
                lblUserSummary.AutoSize = false;
                int measured = TextRenderer.MeasureText(lblUserSummary.Text, lblUserSummary.Font).Width;
                int userW = Math.Max(120, measured + 12);
                lblUserSummary.Size = new Size(userW, 28);
                lblUserSummary.Location = new Point(curRight - userW, (pnlHeader.ClientSize.Height - lblUserSummary.Height) / 2);
                curRight = lblUserSummary.Left - 10;
            }

            // Tier Badge (guarantee full text display e.g. "STANDARD TIER", "ENTERPRISE TIER")
            if (lblTierBadge != null && lblTierBadge.Visible)
            {
                lblTierBadge.Anchor = AnchorStyles.None;
                lblTierBadge.AutoSize = false;
                int measured = TextRenderer.MeasureText(lblTierBadge.Text, lblTierBadge.Font).Width;
                int tierW = Math.Max(125, measured + lblTierBadge.Padding.Horizontal + 14);
                lblTierBadge.Size = new Size(tierW, 26);
                lblTierBadge.Location = new Point(curRight - tierW, (pnlHeader.ClientSize.Height - lblTierBadge.Height) / 2);
                curRight = lblTierBadge.Left - 10;
            }

            // Tenant Badge (guarantee full text display e.g. "TenantC \u2022 Davao Main Branch")
            if (lblTenantBadge != null && lblTenantBadge.Visible)
            {
                lblTenantBadge.Anchor = AnchorStyles.None;
                lblTenantBadge.AutoSize = false;
                int measured = TextRenderer.MeasureText(lblTenantBadge.Text, lblTenantBadge.Font).Width;
                int tenantW = Math.Max(135, measured + lblTenantBadge.Padding.Horizontal + 14);
                lblTenantBadge.Size = new Size(tenantW, 26);
                lblTenantBadge.Location = new Point(curRight - tenantW, (pnlHeader.ClientSize.Height - lblTenantBadge.Height) / 2);
                curRight = lblTenantBadge.Left - 10;
            }

            // Branch Selector (Tenant C Admin only)
            if (cmbActiveBranch != null && cmbActiveBranch.Visible)
            {
                cmbActiveBranch.Anchor = AnchorStyles.None;
                int branchW = 195;
                cmbActiveBranch.Size = new Size(branchW, 26);
                cmbActiveBranch.Location = new Point(curRight - branchW, (pnlHeader.ClientSize.Height - cmbActiveBranch.Height) / 2);
                curRight = cmbActiveBranch.Left - 10;
            }

            // Sync Cloud Button (Admin / Super Admin only)
            if (btnSyncNow != null && btnSyncNow.Visible)
            {
                btnSyncNow.Anchor = AnchorStyles.None;
                btnSyncNow.AutoSize = true;
                int syncW = Math.Max(95, btnSyncNow.GetPreferredSize(Size.Empty).Width);
                btnSyncNow.Size = new Size(syncW, 28);
                btnSyncNow.Location = new Point(curRight - syncW, (pnlHeader.ClientSize.Height - 28) / 2);
                curRight = btnSyncNow.Left - 8;
            }

            // Toggle DB Mode Button (Admin / Super Admin only)
            if (btnToggleDbMode != null && btnToggleDbMode.Visible)
            {
                btnToggleDbMode.Anchor = AnchorStyles.None;
                btnToggleDbMode.AutoSize = true;
                int dbW = Math.Max(95, btnToggleDbMode.GetPreferredSize(Size.Empty).Width);
                btnToggleDbMode.Size = new Size(dbW, 28);
                btnToggleDbMode.Location = new Point(curRight - dbW, (pnlHeader.ClientSize.Height - 28) / 2);
                curRight = btnToggleDbMode.Left - 8;
            }

            // 3. Current Module Title takes all remaining middle space
            if (lblCurrentModule != null)
            {
                int titleLeft = pnlHeaderBrand != null ? pnlHeaderBrand.Right + 15 : 215;
                int titleWidth = curRight - titleLeft - 15;
                if (titleWidth > 30)
                {
                    lblCurrentModule.Visible = true;
                    lblCurrentModule.Location = new Point(titleLeft, 0);
                    lblCurrentModule.Size = new Size(titleWidth, pnlHeader.ClientSize.Height);
                    lblCurrentModule.AutoEllipsis = true;
                    lblCurrentModule.TextAlign = ContentAlignment.MiddleLeft;
                }
                else
                {
                    lblCurrentModule.Visible = false;
                }
            }

            pnlHeader.ResumeLayout(true);
        }

        private async void MainDashboardForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            LoadHeaderLogo();
            await SessionContext.EnsureUserBranchLoadedAsync();
            if (string.Equals(SessionContext.CurrentAccount?.Role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                await LoadManagerPermissionsAsync();
            }
            UpdateUserInfo();
            BuildNavigationMenu();
            if (SessionContext.CurrentAccount?.Role == "Super Admin") _ = LoadSuperAdminDataAsync();
            if (string.Equals(SessionContext.CurrentAccount?.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(SessionContext.CurrentAccount?.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                await PopulateActiveBranchesAsync();
            }
            OpenModule("Dashboard");
        }

        private async Task LoadManagerPermissionsAsync()
        {
            managerPermissions.Clear();
            try
            {
                var db = new DatabaseService();
                var dt = await db.GetManagerPermissionsAsync();
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    string modName = Convert.ToString(row["ModuleName"] ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(modName)) continue;

                    managerPermissions[modName] = new ManagerPermissionRule
                    {
                        CanView = row["CanView"] == DBNull.Value || Convert.ToBoolean(row["CanView"]),
                        CanCreate = row["CanCreate"] == DBNull.Value || Convert.ToBoolean(row["CanCreate"]),
                        CanEdit = row["CanEdit"] == DBNull.Value || Convert.ToBoolean(row["CanEdit"]),
                        CanDelete = row["CanDelete"] == DBNull.Value || Convert.ToBoolean(row["CanDelete"])
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadManagerPermissionsAsync: " + ex.Message);
            }
        }

        private ManagerPermissionRule GetManagerPermissionForModule(string moduleKey)
        {
            if (managerPermissions.Count == 0 || string.IsNullOrWhiteSpace(moduleKey))
                return new ManagerPermissionRule();

            if (managerPermissions.TryGetValue(moduleKey, out var exact))
                return exact;

            string displayName = GetModuleDisplayName(moduleKey);
            if (!string.IsNullOrEmpty(displayName) && managerPermissions.TryGetValue(displayName, out var byDisplay))
                return byDisplay;

            foreach (var kv in managerPermissions)
            {
                if (moduleKey.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    displayName.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    kv.Key.IndexOf(displayName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return kv.Value;
                }
            }

            return new ManagerPermissionRule();
        }

        private async Task LoadSuperAdminDataAsync()
        {
            var services = new[]
            {
                new { Route = "superadmin/accounts", Action = "Superadmin account data loaded" },
                new { Route = "superadmin/plans", Action = "Superadmin plans loaded" },
                new { Route = "superadmin/logs", Action = "Superadmin logs loaded" }
            };
            foreach (var service in services)
            {
                try { await SessionContext.Api.GetRowsAsync(service.Route); }
                catch (Exception ex) { System.Diagnostics.Debug.WriteLine(service.Action + ": " + ex.Message); }
            }
        }

        private void LoadHeaderLogo()
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            try
            {
                var logoPath = Path.Combine(Application.StartupPath, "Properties", "fas-logo.png");
                if (File.Exists(logoPath))
                {
                    using (var source = Image.FromFile(logoPath))
                        picHeaderLogo.Image = new Bitmap(source);
                }
            }
            catch { }
        }

        private void UpdateUserInfo()
        {
            var acc = SessionContext.CurrentAccount;
            if (acc != null)
            {
                lblUserSummary.Text = string.Format("{0} \u2022 {1}", acc.Username, acc.Role);
                if (string.Equals(acc.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(acc.Tier, "Enterprise", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        if (SessionContext.SelectedActiveBranchId.HasValue && SessionContext.SelectedActiveBranchId.Value > 0)
                        {
                            lblTenantBadge.Text = string.Format("TenantC \u2022 {0}", SessionContext.SelectedActiveBranchName ?? ("Branch #" + SessionContext.SelectedActiveBranchId.Value));
                        }
                        else
                        {
                            lblTenantBadge.Text = "TenantC \u2022 All Branches";
                        }
                    }
                    else if (acc.BranchId.HasValue && acc.BranchId.Value > 0)
                    {
                        lblTenantBadge.Text = string.Format("TenantC \u2022 {0}", acc.BranchName ?? ("Branch #" + acc.BranchId.Value));
                    }
                    else
                    {
                        lblTenantBadge.Text = "TenantC \u2022 Davao Main Branch";
                    }
                }
                else if (string.Equals(acc.TenantName, "All tenants", StringComparison.OrdinalIgnoreCase))
                {
                    lblTenantBadge.Text = "All Tenants";
                }
                else
                {
                    lblTenantBadge.Text = acc.TenantName ?? "FAS CRM";
                }

                lblTierBadge.Text = string.Format("{0} TIER", acc.Tier.ToUpperInvariant());
            }

            // Restrict Cloud DB and Sync Cloud controls strictly to Admin and Super Admin
            bool isAdmin = acc != null && (string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                                           string.Equals(acc.Role, "Super Admin", StringComparison.OrdinalIgnoreCase));

            bool isTenantCAdmin = isAdmin && acc != null &&
                                  string.Equals(acc.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase) &&
                                  string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase);

            if (isTenantCAdmin)
            {
                if (cmbActiveBranch == null)
                {
                    cmbActiveBranch = new ComboBox();
                    cmbActiveBranch.DropDownStyle = ComboBoxStyle.DropDownList;
                    cmbActiveBranch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                    cmbActiveBranch.BackColor = Color.White;
                    cmbActiveBranch.ForeColor = Color.FromArgb(15, 23, 42);
                    cmbActiveBranch.Size = new Size(195, 26);
                    cmbActiveBranch.Cursor = Cursors.Hand;
                    cmbActiveBranch.SelectedIndexChanged += CmbActiveBranch_SelectedIndexChanged;
                    pnlHeader.Controls.Add(cmbActiveBranch);
                }
                cmbActiveBranch.Visible = true;
            }
            else if (cmbActiveBranch != null)
            {
                cmbActiveBranch.Visible = false;
            }

            if (btnToggleDbMode != null)
            {
                btnToggleDbMode.Visible = isAdmin;
                if (isAdmin)
                {
                    if (SessionContext.IsLocalDbMode)
                    {
                        btnToggleDbMode.Text = "Local DB";
                        btnToggleDbMode.BackColor = Color.FromArgb(245, 158, 11);
                    }
                    else
                    {
                        btnToggleDbMode.Text = "Cloud DB";
                        btnToggleDbMode.BackColor = Color.FromArgb(59, 130, 246);
                    }
                }
            }

            if (btnSyncNow != null)
            {
                btnSyncNow.Visible = isAdmin;
            }

            LayoutHeader();
        }

        private void CmbActiveBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isPopulatingBranches) return;
            if (cmbActiveBranch != null && cmbActiveBranch.SelectedItem is BranchComboItem item)
            {
                SessionContext.SelectedActiveBranchId = item.BranchId;
                SessionContext.SelectedActiveBranchName = item.BranchName;
                UpdateUserInfo();
                if (!string.IsNullOrEmpty(lblCurrentModule.Text))
                {
                    OpenModule(lblCurrentModule.Text);
                }
            }
        }

        private class BranchComboItem
        {
            public int? BranchId { get; set; }
            public string BranchName { get; set; }
            public string DisplayText { get; set; }
            public override string ToString() => DisplayText ?? BranchName ?? "";
        }

        public async Task PopulateActiveBranchesAsync()
        {
            if (cmbActiveBranch == null) return;
            try
            {
                isPopulatingBranches = true;
                var currentSelectedId = SessionContext.SelectedActiveBranchId;
                cmbActiveBranch.Items.Clear();
                cmbActiveBranch.Items.Add(new BranchComboItem { BranchId = null, BranchName = "All Branches", DisplayText = "All Branches (Global)" });

                var db = new Services.DatabaseService();
                var dt = await db.GetBranchesAsync();
                int selectIdx = 0;
                int idx = 1;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    int bId = Convert.ToInt32(row["BranchId"]);
                    string code = row["BranchCode"]?.ToString();
                    string name = row["BranchName"]?.ToString();
                    var item = new BranchComboItem
                    {
                        BranchId = bId,
                        BranchName = name,
                        DisplayText = string.Format("{0} \u2022 {1}", code, name)
                    };
                    cmbActiveBranch.Items.Add(item);
                    if (currentSelectedId.HasValue && currentSelectedId.Value == bId)
                    {
                        selectIdx = idx;
                    }
                    idx++;
                }
                cmbActiveBranch.SelectedIndex = selectIdx;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("PopulateActiveBranchesAsync error: " + ex.Message);
            }
            finally
            {
                isPopulatingBranches = false;
                LayoutHeader();
            }
        }

        private void btnToggleDbMode_Click(object sender, EventArgs e)
        {
            var acc = SessionContext.CurrentAccount;
            if (acc == null || (!string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(acc.Role, "Super Admin", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Access Denied: Only Admin and Super Admin accounts can toggle database persistence mode.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SessionContext.IsLocalDbMode = !SessionContext.IsLocalDbMode;
            UpdateUserInfo();
            MessageBox.Show(
                string.Format("Database Mode switched to: {0}\n\nAll operations will now read and write to {1}.",
                    SessionContext.IsLocalDbMode ? "Local Database Mode" : "Cloud Database Mode",
                    SessionContext.IsLocalDbMode ? "local storage" : "cloud storage"),
                "Database Mode Switched",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            OpenModule(lblCurrentModule.Text);
        }

        private async void btnSyncNow_Click(object sender, EventArgs e)
        {
            var acc = SessionContext.CurrentAccount;
            if (acc == null || (!string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(acc.Role, "Super Admin", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Access Denied: Only Admin and Super Admin accounts can execute Cloud synchronization.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSyncNow.Enabled = false;
            btnSyncNow.Text = "Syncing...";
            try
            {
                var syncService = new fas_final.Services.HybridSyncService();
                var result = await Task.Run(async () => await syncService.SyncToCloudAsync());
                if (result.Success)
                {
                    OpenModule(lblCurrentModule.Text);
                    MessageBox.Show(result.Message, "Cloud Synchronization", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(result.Message, "Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sync error: " + ex.Message, "Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSyncNow.Text = "Sync Cloud";
                btnSyncNow.Enabled = true;
            }
        }

        private void BuildNavigationMenu()
        {
            pnlNavContainer.Controls.Clear();

            AddNavButton("Dashboard", "Dashboard");

            var acc = SessionContext.CurrentAccount;
            if (acc == null) return;

            var modules = GetModulesForRole(acc.Role, acc.Tier, acc.TenantName);
            bool isManager = string.Equals(acc.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            foreach (var mod in modules)
            {
                if (isManager && !GetManagerPermissionForModule(mod).CanView)
                    continue;
                AddNavButton(GetModuleDisplayName(mod), mod);
            }
        }

        private void AddNavButton(string text, string moduleKey)
        {
            var btn = new Button
            {
                Text = text,
                Tag = moduleKey,
                UseMnemonic = false,
                Size = new Size(215, 36),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 70, 107),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(0, 0, 0, 3),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 95, 142);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);

            btn.Click += (s, e) =>
            {
                HighlightButton(btn);
                OpenModule(moduleKey);
            };

            pnlNavContainer.Controls.Add(btn);
        }

        private void HighlightButton(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(20, 70, 107);
                activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
            activeButton = btn;
            activeButton.BackColor = Color.FromArgb(41, 128, 185);
            activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        public static string GetModuleDisplayName(string key)
        {
            switch (key)
            {
                // Invoices / Billing unified
                case "Invoices & Payments":
                case "Invoices & Billing":
                case "Billing & Payments":
                case "Present and Process Invoice":
                case "Generate Invoices and Receipts":
                case "Record Payments":
                    return "Invoices & Payments";

                // Receptionist modules
                case "Receive and Log Customer Inquiry": return "Customer Inquiries";
                case "Book & Track Appointments":
                case "Book Service Appointment": return "Book & Track Appointments";
                case "Track Appointment Status": return "Appointment Status";
                case "Notify Customer of Appointment": return "Notifications";
                case "Record Customer Complaint/Feedback": return "Customer Feedback";

                // Technician modules
                case "View Assigned Jobs": return "Assigned Jobs";
                case "Update Job Status": return "Update Job Status";
                case "Log Parts Used on Job": return "Parts Used / Stock Out";
                case "View Own Commissions Earnings": return "My Commissions";

                // Manager modules
                case "Create and Assign Service Jobs": return "Create & Assign Jobs";
                case "Dispatch Technicians": return "Dispatch Technicians";
                case "Monitor Live Job Status": return "Live Job Status";
                case "Track Commissions": return "Track Commissions";
                case "Inventory Restock": return "Inventory Restock";
                case "Categorized Customer": return "Customer Categories";
                case "Classify Technician by Services": return "Classify Technicians";
                case "Tag Service Job Priority": return "Tag Job Priority";
                case "View Analytics Dashboard": return "Analytics Dashboard";
                case "View Service Demand Reports": return "Service Demand";
                case "Track Customer Retention Metrics": return "Retention Metrics";
                case "Generate Revenue Trend Report": return "Revenue Trends";
                case "Analyze Technician Performance": return "Technician Stats";

                // Admin modules
                case "Manage Branches": return "Manage Branches";
                case "Manage Manager Profiles":
                case "Managers": return "Managers";
                case "Manage Receptionist Profiles":
                case "Receptionists": return "Receptionists";
                case "View Subscription": return "Subscription Tier";
                case "Manage Loyalty Rewards": return "Loyalty Rewards";
                case "Manage Technician Profiles": return "Technicians";
                case "Manage Customer Records": return "Customer Records";
                case "Manage Booking Cancellation Policy": return "Cancellation Policy";
                case "Manage Permissions for Manager": return "Manager Permissions";

                // Super Admin modules
                case "Manage Admin Accounts": return "Admin Accounts";
                case "View System Logs": return "System Logs";
                case "Manage Subscription Plans/Tiers": return "Plans & Tiers";

                default: return key;
            }
        }

        public static IEnumerable<string> GetModulesForRole(string role, string tier, string tenant)
        {
            if (string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                return new[] { "Manage Admin Accounts", "View System Logs", "Manage Subscription Plans/Tiers" };
            }

            // Tenant C (Enterprise): full access to ALL modules
            if (string.Equals(tier, "Enterprise", StringComparison.OrdinalIgnoreCase) || string.Equals(tenant, "TenantC", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return new[]
                    {
                        "Manage Branches", "Manage Customer Records", "Manage Manager Profiles", "Manage Receptionist Profiles", "Manage Technician Profiles", "Manage Loyalty Rewards",
                        "Manage Booking Cancellation Policy", "Manage Permissions for Manager", "View Subscription", "View System Logs"
                    };
                }
                if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
                {
                    return new[]
                    {
                        "Create and Assign Service Jobs", "Dispatch Technicians", "Monitor Live Job Status",
                        "Invoices & Payments", "Track Commissions", "Inventory Restock",
                        "Tag Service Job Priority", "Categorized Customer", "Classify Technician by Services",
                        "View Analytics Dashboard", "View Service Demand Reports", "Track Customer Retention Metrics",
                        "Generate Revenue Trend Report", "Analyze Technician Performance"
                    };
                }
                if (string.Equals(role, "Technician", StringComparison.OrdinalIgnoreCase))
                {
                    return new[]
                    {
                        "View Assigned Jobs", "Update Job Status", "Log Parts Used on Job",
                        "View Own Commissions Earnings"
                    };
                }
                // Receptionist in Tenant C
                return new[]
                {
                    "Receive and Log Customer Inquiry", "Book & Track Appointments",
                    "Invoices & Payments", "Notify Customer of Appointment", "Record Customer Complaint/Feedback",
                    "Manage Customer Records"
                };
            }

            // Tenant B (Standard): has Admin, Manager, Technician, and Receptionist modules
            if (string.Equals(tier, "Standard", StringComparison.OrdinalIgnoreCase) || string.Equals(tenant, "TenantB", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return new[]
                    {
                        "Manage Customer Records", "Manage Manager Profiles", "Manage Receptionist Profiles", "Manage Technician Profiles", "Manage Loyalty Rewards",
                        "Manage Booking Cancellation Policy", "Manage Permissions for Manager", "View Subscription", "View System Logs"
                    };
                }
                if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
                {
                    // Manager in Tenant B has full workspace modules (14 modules + Dashboard = 15) matching Tenant C
                    return new[]
                    {
                        "Create and Assign Service Jobs", "Dispatch Technicians", "Monitor Live Job Status",
                        "Invoices & Payments", "Track Commissions", "Inventory Restock",
                        "Tag Service Job Priority", "Categorized Customer", "Classify Technician by Services",
                        "View Analytics Dashboard", "View Service Demand Reports", "Track Customer Retention Metrics",
                        "Generate Revenue Trend Report", "Analyze Technician Performance"
                    };
                }
                if (string.Equals(role, "Technician", StringComparison.OrdinalIgnoreCase))
                {
                    return new[]
                    {
                        "View Assigned Jobs", "Update Job Status", "Log Parts Used on Job",
                        "View Own Commissions Earnings"
                    };
                }
                // Receptionist in Tenant B
                return new[]
                {
                    "Receive and Log Customer Inquiry", "Book & Track Appointments",
                    "Invoices & Payments", "Notify Customer of Appointment", "Record Customer Complaint/Feedback",
                    "Manage Customer Records"
                };
            }

            // Tenant A (Basic): Admin, Technician, and Receptionist modules (No Manager in Tenant A)
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Manage Customer Records", "Manage Receptionist Profiles", "Manage Technician Profiles",
                    "Inventory Restock", "Manage Loyalty Rewards",
                    "Manage Booking Cancellation Policy", "View Subscription", "View System Logs"
                };
            }
            if (string.Equals(role, "Technician", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "View Assigned Jobs", "Update Job Status", "Log Parts Used on Job",
                    "View Own Commissions Earnings"
                };
            }
            if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Create and Assign Service Jobs", "Dispatch Technicians", "Monitor Live Job Status",
                    "Invoices & Payments", "Track Commissions", "Inventory Restock",
                    "Tag Service Job Priority", "Categorized Customer", "Classify Technician by Services",
                    "View Analytics Dashboard", "View Service Demand Reports", "Track Customer Retention Metrics",
                    "Generate Revenue Trend Report", "Analyze Technician Performance"
                };
            }

            // Receptionist in Tenant A (Default)
            return new[]
            {
                "Receive and Log Customer Inquiry", "Book & Track Appointments",
                "Invoices & Payments", "Notify Customer of Appointment", "Record Customer Complaint/Feedback",
                "Manage Customer Records", "View Subscription"
            };
        }

        public static int GetModuleCountForAccount(Account acc)
        {
            if (acc == null) return 0;
            if (string.Equals(acc.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                return 15;
            return System.Linq.Enumerable.Count(GetModulesForRole(acc.Role, acc.Tier, acc.TenantName));
        }

        public void OpenModule(string moduleKey)
        {
            bool isManager = string.Equals(SessionContext.CurrentAccount?.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            ManagerPermissionRule activeRule = null;
            if (isManager && !string.Equals(moduleKey, "Dashboard", StringComparison.OrdinalIgnoreCase))
            {
                activeRule = GetManagerPermissionForModule(moduleKey);
                if (!activeRule.CanView)
                {
                    MessageBox.Show(
                        string.Format("Access Restricted: Your administrator has disabled View permission for '{0}'.", GetModuleDisplayName(moduleKey)),
                        "Permission Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            lblCurrentModule.Text = GetModuleDisplayName(moduleKey);
            LayoutHeader();

            // Highlight corresponding sidebar navigation button if present
            foreach (Control c in pnlNavContainer.Controls)
            {
                if (c is Button b && string.Equals(b.Tag as string, moduleKey, StringComparison.OrdinalIgnoreCase))
                {
                    HighlightButton(b);
                    break;
                }
            }

            Form formToLoad;
            switch (moduleKey)
            {
                case "Dashboard":
                    formToLoad = new DashboardForm(this);
                    break;
                case "Manage Admin Accounts":
                    formToLoad = new ManageAdminAccountsForm();
                    break;
                case "Manage Branches":
                    formToLoad = new BranchesForm();
                    break;
                case "View System Logs":
                    formToLoad = new SystemLogsForm();
                    break;
                case "Manage Subscription Plans/Tiers":
                    formToLoad = new ManageSubscriptionPlansForm();
                    break;
                case "Manage Customer Records":
                    formToLoad = new CustomerRecordsForm();
                    break;
                case "Book & Track Appointments":
                case "Book Service Appointment":
                case "Track Appointment Status":
                    formToLoad = new ServiceAppointmentsForm();
                    break;
                case "Invoices & Payments":
                case "Invoices & Billing":
                case "Billing & Payments":
                case "Present and Process Invoice":
                case "Generate Invoices and Receipts":
                case "Record Payments":
                    formToLoad = new InvoicesForm();
                    break;
                case "Manage Loyalty Rewards":
                    formToLoad = new LoyaltyRewardsForm();
                    break;
                case "Manage Receptionist Profiles":
                case "Receptionists":
                    formToLoad = new ManageStaffProfilesForm("Receptionist");
                    break;
                case "Manage Manager Profiles":
                case "Managers":
                    formToLoad = new ManageStaffProfilesForm("Manager");
                    break;
                case "Manage Users & Technicians":
                case "Manage Technician Profiles":
                case "Classify Technician by Services":
                    formToLoad = new TechniciansForm();
                    break;
                case "Receive and Log Customer Inquiry":
                    formToLoad = new CustomerInquiriesForm();
                    break;
                case "Record Customer Complaint/Feedback":
                    formToLoad = new CustomerFeedbackForm();
                    break;
                case "Notify Customer of Appointment":
                    formToLoad = new CustomerNotificationsForm();
                    break;
                case "Manage Permissions for Manager":
                    formToLoad = new ManagerPermissionsForm();
                    break;
                case "Manage Booking Cancellation Policy":
                    formToLoad = new CancellationPolicyForm();
                    break;
                case "Tenant & Subscription Plans":
                    if (string.Equals(SessionContext.CurrentAccount?.Role, "Super Admin", StringComparison.OrdinalIgnoreCase))
                        formToLoad = new ManageSubscriptionPlansForm();
                    else
                        formToLoad = new SubscriptionViewForm();
                    break;
                case "View Subscription":
                    formToLoad = new SubscriptionViewForm();
                    break;
                case "My Profile":
                    formToLoad = new UserProfileForm();
                    break;
                case "Generate Revenue Trend Report":
                case "View Service Demand Reports":
                case "Analyze Technician Performance":
                case "Track Customer Retention Metrics":
                case "View Analytics Dashboard":
                    formToLoad = new ReportingAnalyticsForm(moduleKey);
                    break;
                case "View Assigned Jobs":
                    formToLoad = new TechnicianAssignedJobsForm();
                    break;
                case "Update Job Status":
                    formToLoad = new TechnicianUpdateJobStatusForm();
                    break;
                case "Log Parts Used on Job":
                    formToLoad = new TechnicianLogPartsUsedForm();
                    break;
                case "View Own Commissions Earnings":
                    formToLoad = new TechnicianCommissionsForm();
                    break;
                case "Create and Assign Service Jobs":
                    formToLoad = new CreateAssignJobsForm();
                    break;
                case "Dispatch Technicians":
                    formToLoad = new DispatchTechniciansForm();
                    break;
                case "Monitor Live Job Status":
                    formToLoad = new MonitorLiveJobStatusForm();
                    break;
                case "Track Commissions":
                    formToLoad = new TrackCommissionsForm();
                    break;
                case "Inventory Restock":
                    formToLoad = new InventoryRestockForm();
                    break;
                case "Tag Service Job Priority":
                    formToLoad = new TagJobPriorityForm();
                    break;
                case "Categorized Customer":
                    formToLoad = new CategorizeCustomerForm();
                    break;
                default:
                    formToLoad = new UseCasePlaceholderForm(moduleKey);
                    break;
            }

            LoadModule(formToLoad);

            if (activeRule != null && (!activeRule.CanCreate || !activeRule.CanEdit || !activeRule.CanDelete))
            {
                ApplyManagerPermissionsToControls(formToLoad.Controls, activeRule);
            }
        }

        private static void ApplyManagerPermissionsToControls(Control.ControlCollection controls, ManagerPermissionRule rule)
        {
            foreach (Control c in controls)
            {
                if (c is Button btn)
                {
                    string name = (btn.Name ?? string.Empty).ToLowerInvariant();
                    string text = (btn.Text ?? string.Empty).Trim().ToLowerInvariant();

                    if (!rule.CanCreate && (name.Contains("add") || name.Contains("create") || text.StartsWith("+ ") || text.StartsWith("add ") || text.StartsWith("create ")))
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.FromArgb(203, 213, 225);
                    }
                    else if (!rule.CanEdit && (name.Contains("update") || name.Contains("edit") || name.Contains("save") || name.Contains("dispatch") || name.Contains("assign") || name.Contains("status") || text == "update" || text.StartsWith("save")))
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.FromArgb(203, 213, 225);
                    }
                    else if (!rule.CanDelete && (name.Contains("delete") || name.Contains("remove") || name.Contains("cancel") || text == "delete"))
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.FromArgb(203, 213, 225);
                    }
                }
                if (c.HasChildren)
                {
                    ApplyManagerPermissionsToControls(c.Controls, rule);
                }
            }
        }

        public void TriggerCloudSync()
        {
            btnSyncNow_Click(this, EventArgs.Empty);
        }

        public void LoadModule(Form form)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (currentModuleForm != null)
            {
                try { currentModuleForm.Close(); } catch { }
                pnlContent.Controls.Remove(currentModuleForm);
                currentModuleForm.Dispose();
            }

            currentModuleForm = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (SessionContext.CurrentAccount != null)
                {
                    DatabaseService.LogSystemActivitySync(SessionContext.CurrentAccount.Username, SessionContext.CurrentAccount.TenantName, "Logout", "User signed out of session");
                }
                SessionContext.CurrentAccount = null;
                SessionContext.SelectedActiveBranchId = null;
                SessionContext.SelectedActiveBranchName = null;
                SessionContext.Api.ClearToken();
                IsSigningOut = true;
                this.Close();
            }
        }
    }
}

