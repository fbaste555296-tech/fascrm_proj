using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;

namespace fas_final.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly MainDashboardForm parentDashboard;
        private readonly DatabaseService dbService = new DatabaseService();

        public DashboardForm() : this(null)
        {
        }

        public DashboardForm(MainDashboardForm parent)
        {
            this.parentDashboard = parent;
            InitializeComponent();
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            var acc = SessionContext.CurrentAccount;
            if (acc != null)
            {
                string displayTenant = string.Equals(acc.TenantName, "All tenants", StringComparison.OrdinalIgnoreCase) ? "All Tenants" : acc.TenantName;
                lblHeaderTitle.Text = string.Format("Welcome, {0} \u2022 {1} Dashboard", acc.Username, displayTenant);
                lblHeaderSubtitle.Text = string.Format("Active workspace for {0}. Current Role: {1} \u2022 Tier: {2}",
                    displayTenant, acc.Role, acc.Tier);
                lblDbStatusBadge.Text = "\u25CF Connected";

                lblDetailsBody.Text = string.Format(
                    "Account Username: {0}\n" +
                    "Assigned Role: {1}\n" +
                    "Tenant Scope: {2}\n" +
                    "Subscription Tier: {3} Tier\n" +
                    "Authentication Mode: Dual-Stack (Direct ADO.NET SQL Connection + API Token Client)",
                    acc.Username, acc.Role, displayTenant, acc.Tier);

                lblModulesSubtitle.Text = string.Format("{0} Active Access", displayTenant);
                lblCustomersSubtitle.Text = "Active Records";

                int moduleCount = MainDashboardForm.GetModuleCountForAccount(acc);
                lblModulesCount.Text = moduleCount.ToString("00");

                RenderQuickActions(acc.Role, acc.Tier, acc.TenantName);
            }

            await LoadMetricsAsync();
        }

        public async Task LoadMetricsAsync()
        {
            try
            {
                var (customers, appointments, invoices) = await dbService.GetDashboardMetricsAsync();
                lblCustomersCount.Text = customers.ToString("00");
                lblApptsCount.Text = appointments.ToString("00");
                lblInvoicesCount.Text = invoices.ToString("00");

                var acc = SessionContext.CurrentAccount;
                if (acc != null)
                {
                    string displayTenant = string.Equals(acc.TenantName, "All tenants", StringComparison.OrdinalIgnoreCase) ? "All Tenants" : acc.TenantName;
                    int moduleCount = MainDashboardForm.GetModuleCountForAccount(acc);
                    lblModulesCount.Text = moduleCount.ToString("00");
                    lblModulesSubtitle.Text = string.Format("{0} Active Access", displayTenant);
                    lblCustomersSubtitle.Text = "Active Records";
                }
            }
            catch (Exception ex)
            {
                lblCustomersCount.Text = "!";
                lblApptsCount.Text = "!";
                lblInvoicesCount.Text = "!";
                lblHeaderSubtitle.Text = "Warning loading live metrics: " + ex.Message;
            }
        }

        public void RenderQuickActions(string role, string tier, string tenant)
        {
            if (flpQuickButtons == null) return;

            flpQuickButtons.SuspendLayout();
            flpQuickButtons.Controls.Clear();

            var buttons = new List<(string Text, string ModuleKey, Color BgColor)>();

            if (string.Equals(role, "Technician", StringComparison.OrdinalIgnoreCase))
            {
                buttons.Add(("Assigned Jobs", "View Assigned Jobs", Color.FromArgb(26, 74, 122)));
                buttons.Add(("Update Job Status", "Update Job Status", Color.FromArgb(37, 99, 235)));
                buttons.Add(("Parts Used / Stock Out", "Log Parts Used on Job", Color.FromArgb(16, 149, 93)));
                buttons.Add(("My Commissions", "View Own Commissions Earnings", Color.FromArgb(217, 119, 6)));
            }
            else if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                buttons.Add(("Create & Assign Jobs", "Create and Assign Service Jobs", Color.FromArgb(26, 74, 122)));
                buttons.Add(("Dispatch Technicians", "Dispatch Technicians", Color.FromArgb(37, 99, 235)));
                buttons.Add(("Live Job Status", "Monitor Live Job Status", Color.FromArgb(99, 102, 241)));
                buttons.Add(("Invoices & Payments", "Invoices & Payments", Color.FromArgb(16, 149, 93)));
                buttons.Add(("Customer Categories", "Categorized Customer", Color.FromArgb(79, 70, 229)));
                buttons.Add(("Analytics Dashboard", "View Analytics Dashboard", Color.FromArgb(217, 119, 6)));
            }
            else if (string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                buttons.Add(("Manage Admin Accounts", "Manage Admin Accounts", Color.FromArgb(26, 74, 122)));
                buttons.Add(("Tenant & Subscription Plans", "Manage Subscription Plans/Tiers", Color.FromArgb(37, 99, 235)));
                buttons.Add(("View System Logs", "View System Logs", Color.FromArgb(16, 149, 93)));
                buttons.Add(("Cloud Sync & Backup", "Cloud Sync & Backup", Color.FromArgb(217, 119, 6)));
            }
            else if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                buttons.Add(("Manage Users & Technicians", "Manage Technician Profiles", Color.FromArgb(26, 74, 122)));
                buttons.Add(("Customer Records", "Manage Customer Records", Color.FromArgb(37, 99, 235)));
                buttons.Add(("Tenant & Subscription Plans", "View Subscription", Color.FromArgb(16, 149, 93)));
                bool isBasic = string.Equals(tenant, "TenantA", StringComparison.OrdinalIgnoreCase) || string.Equals(tier, "Basic", StringComparison.OrdinalIgnoreCase);
                if (isBasic)
                {
                    buttons.Add(("Inventory Restock", "Inventory Restock", Color.FromArgb(99, 102, 241)));
                }
                else
                {
                    buttons.Add(("Manager Permissions", "Manage Permissions for Manager", Color.FromArgb(99, 102, 241)));
                }
                buttons.Add(("Cloud Sync & Backup", "Cloud Sync & Backup", Color.FromArgb(217, 119, 6)));
            }
            else // Receptionist
            {
                buttons.Add(("Customer Inquiries", "Receive and Log Customer Inquiry", Color.FromArgb(26, 74, 122)));
                buttons.Add(("Book & Track Appointments", "Book & Track Appointments", Color.FromArgb(37, 99, 235)));
                buttons.Add(("Invoices & Payments", "Invoices & Payments", Color.FromArgb(16, 149, 93)));
                buttons.Add(("Notifications", "Notify Customer of Appointment", Color.FromArgb(99, 102, 241)));
            }

            foreach (var b in buttons)
            {
                var btn = new Button
                {
                    Text = b.Text,
                    Tag = b.ModuleKey,
                    AutoSize = true,
                    Height = 36,
                    Padding = new Padding(12, 0, 12, 0),
                    Margin = new Padding(0, 0, 10, 8),
                    BackColor = b.BgColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false,
                    UseMnemonic = false
                };
                btn.FlatAppearance.BorderSize = 0;
                string modKey = b.ModuleKey;
                btn.Click += (s, e) =>
                {
                    if (modKey == "Cloud Sync & Backup")
                    {
                        if (parentDashboard != null)
                            parentDashboard.TriggerCloudSync();
                        else
                            MessageBox.Show("Cloud Synchronization initiated.", "Cloud Sync", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        parentDashboard?.OpenModule(modKey);
                    }
                };
                flpQuickButtons.Controls.Add(btn);
            }

            // Always add Refresh Stats button
            var btnRefresh = new Button
            {
                Text = "Refresh Stats",
                AutoSize = true,
                Height = 36,
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 0, 10, 8),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                UseMnemonic = false
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnRefresh.Click += async (s, e) =>
            {
                btnRefresh.Enabled = false;
                await LoadMetricsAsync();
                btnRefresh.Enabled = true;
            };
            flpQuickButtons.Controls.Add(btnRefresh);

            flpQuickButtons.ResumeLayout(true);
        }
    }
}

