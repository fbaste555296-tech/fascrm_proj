using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Net.Http;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;
using fas_final.UI;

namespace fas_final.Forms
{
    public partial class UseCasePlaceholderForm : Form
    {
        private readonly string moduleName;
        private readonly DatabaseService dbService = new DatabaseService();

        public UseCasePlaceholderForm() : this("Operational Module")
        {
        }

        public UseCasePlaceholderForm(string moduleName)
        {
            this.moduleName = moduleName;
            InitializeComponent();
            UiTheme.ApplyGridStyle(dgvDataPreview);
        }

        private async void UseCasePlaceholderForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            lblTitle.Text = moduleName;
            var acc = SessionContext.CurrentAccount;

            string requiredTier = GetRequiredTierForModule(moduleName);
            string actorRole = GetActorForModule(moduleName);
            string description = GetDescriptionForModule(moduleName);

            lblDescription.Text = string.Format("Actor: [{0}] \u2022 Use Case: {1}\n{2}", actorRole.ToUpperInvariant(), moduleName, description);

            if (acc != null)
            {
                lblScopeBody.Text = string.Format("Operator: {0} ({1}) \u2022 Active Tenant: {2} ({3} Tier \u2022 {4})",
                    acc.Username, acc.Role, acc.TenantName, acc.Tier, acc.DatabaseName);

                bool hasAccess = CheckTierAccess(acc.Tier, requiredTier);

                if (hasAccess)
                {
                    lblTierNotice.Text = string.Format("\u2713 Tier Authorization: GRANTED ({0} Tier active)", acc.Tier);
                    lblTierNotice.ForeColor = Color.FromArgb(22, 101, 52);
                    btnAction.Text = "Execute " + moduleName;
                    btnAction.Enabled = true;
                }
                else
                {
                    string tierRule = acc.Tier == "Basic" ? "TenantA Basic Tier has access to Admin and Receptionist modules." :
                                      acc.Tier == "Standard" ? "TenantB Standard Tier has access to Admin, Manager, Technician, and Receptionist modules." :
                                      "Enterprise Tier has full module access.";
                    lblTierNotice.Text = string.Format("X RESTRICTED: Tenant {0} has {1} Tier. Requires {2} Tier.\n({3})",
                        acc.TenantName, acc.Tier, requiredTier, tierRule);
                    lblTierNotice.ForeColor = Color.FromArgb(220, 38, 38);
                    btnAction.Text = "Requires " + requiredTier + " Tier";
                    btnAction.Enabled = false;
                }
            }

            await LoadRelatedDataAsync();
        }

        private static string GetRequiredTierForModule(string mod)
        {
            if (mod == "Manage Admin Accounts" || mod == "View System Logs" || mod == "Manage Subscription Plans/Tiers") return "Global";

            if (mod == "Manage Permissions for Manager" || mod == "Manage Loyalty Rewards" || mod == "Manage Technician Profiles")
                return "Basic";

            if (mod == "Manage Customer Records") return "Basic";

            if (mod.StartsWith("Receive") || mod.StartsWith("Book") || mod.StartsWith("Track Appointment") || 
                mod.StartsWith("Present") || mod.StartsWith("Notify") || mod.StartsWith("Record Customer Complaint") ||
                mod == "View Subscription")
                return "Basic";

            // Technician & Manager modules require Standard
            return "Standard";
        }

        private static string GetActorForModule(string mod)
        {
            if (mod == "Manage Admin Accounts" || mod == "View System Logs" || mod == "Manage Subscription Plans/Tiers")
                return "Super Admin";

            if (mod.StartsWith("View Assigned") || mod.StartsWith("Update Job") || mod.StartsWith("Log Parts") || mod.StartsWith("View Own Commissions"))
                return "Technician";

            if (mod == "Manage Customer Records" || mod == "Manage Loyalty Rewards" || mod == "Manage Technician Profiles" || mod == "Manage Permissions for Manager" || mod == "View Subscription") return "Admin";
            if (mod.StartsWith("Receive") || mod.StartsWith("Book") || mod.StartsWith("Track Appointment") || mod.StartsWith("Present") || mod.StartsWith("Notify") || mod.StartsWith("Record Customer Complaint")) return "Receptionist";
            return "Manager";
        }

        private static string GetDescriptionForModule(string mod)
        {
            var dict = new Dictionary<string, string>
            {
                { "Manage Admin Accounts", "Create, configure, and review multi-tenant administrator identity credentials." },
                { "View System Logs", "Monitor multi-tenant login events, token generations, and administrative security logs." },
                { "Manage Subscription Plans/Tiers", "Assign and modify tenant tier entitlements (Basic, Standard, Enterprise)." },
                { "Create and Assign Service Jobs", "Create field work orders and dispatch technician specialists to customer addresses." },
                { "Dispatch Technicians", "Assign scheduled service appointments to nearest available branch technicians." },
                { "Monitor Live Job Status", "Real-time visibility into technician job stages (En Route, In Progress, Completed)." },
                { "Generate Invoices and Receipts", "Compile completed service parts and labor into official customer receipts." },
                { "Record Payments", "Process GCash or Cash settlements for completed work orders." },
                { "Track Commissions", "Calculate and track technician service commissions based on job completion rates." },
                { "Inventory Restock", "Monitor aircon spare parts, refrigerants, and stock reorder levels." },
                { "Categorized Customer", "Segment customer accounts by Residence, Commercial, or Enterprise classification." },
                { "Classify Technician by Services", "Map technicians to certified service types (Inverter Split, VRF, Ducted, Commercial)." },
                { "Tag Service Job Priority", "Designate high-priority customer emergency cooling repairs and VIP dispatches." },
                { "View Analytics Dashboard", "Enterprise executive overview of service volume, technician utilization, and SLA." },
                { "View Service Demand Reports", "Analyze seasonal aircon servicing demand, repeat customers, and branch workload." },
                { "Track Customer Retention Metrics", "Track annual maintenance contract renewals and loyalty reward redemptions." },
                { "Generate Revenue Trend Report", "Quarterly and monthly revenue charts across branches and service categories." },
                { "Analyze Technician Performance", "Review jobs completed, average completion time, and customer feedback ratings." },
                { "View Assigned Jobs", "Technician view of daily scheduled work orders, addresses, and customer unit models." },
                { "Update Job Status", "Technician stage progression: En Route, On-Site, Servicing, Completed." },
                { "Log Parts Used on Job", "Stock out parts, copper tubes, freon R32/R410A, and capacitors consumed during service." },
                { "View Own Commissions Earnings", "Technician dashboard of earned commission points and bonus payouts." }
            };

            foreach (var kvp in dict)
            {
                if (mod.StartsWith(kvp.Key, StringComparison.OrdinalIgnoreCase))
                    return kvp.Value;
            }

            return "Operational workflow for " + mod + " in the Aircon Service Booking System.";
        }

        private static bool CheckTierAccess(string currentTier, string requiredTier)
        {
            if (currentTier == "Global") return true;
            if (requiredTier == "Global") return currentTier == "Global";

            var hierarchy = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "Basic", 1 },
                { "Standard", 2 },
                { "Enterprise", 3 }
            };

            int cur = hierarchy.ContainsKey(currentTier) ? hierarchy[currentTier] : 1;
            int req = hierarchy.ContainsKey(requiredTier) ? hierarchy[requiredTier] : 1;
            return cur >= req;
        }

        private async Task LoadRelatedDataAsync()
        {
            try
            {
                if (SessionContext.CurrentAccount?.Role == "Super Admin")
                {
                    string route = moduleName == "Manage Admin Accounts" ? "superadmin/accounts" :
                        moduleName == "View System Logs" ? "superadmin/logs" : "superadmin/subscriptions";
                    var rows = await SessionContext.Api.GetRowsAsync(route);
                    var masterTable = new DataTable();
                    foreach (var name in rows.SelectMany(x => x.Keys).Distinct()) masterTable.Columns.Add(name);
                    foreach (var row in rows)
                    {
                        var values = new object[masterTable.Columns.Count];
                        for (int i = 0; i < masterTable.Columns.Count; i++)
                        {
                            var columnName = masterTable.Columns[i].ColumnName;
                            values[i] = row.ContainsKey(columnName) ? row[columnName] ?? DBNull.Value : DBNull.Value;
                        }
                        masterTable.Rows.Add(values);
                    }
                    dgvDataPreview.DataSource = masterTable;
                    UiTheme.EnsureReadableColumnWidths(dgvDataPreview);
                    lblStatusBadge.Text = "\u25CF Connected";
                    lblGridTitle.Text = moduleName == "View System Logs" ? "Recent system audit records" : moduleName == "Manage Admin Accounts" ? "Tenant administrator accounts" : "Tenant subscription assignments";
                    return;
                }

                DataTable table = null;

                if (moduleName.Contains("Job") || moduleName.Contains("Assign") || moduleName.Contains("Dispatch"))
                {
                    lblGridTitle.Text = "Live Service Jobs Table";
                    table = await dbService.ExecuteQueryAsync(@"
                        SELECT TOP 20 
                            a.AppointmentId,
                            a.AppointmentCode,
                            c.CustomerName,
                            t.FullName AS TechnicianName,
                            a.ServiceType,
                            a.AppointmentDate AS ScheduledDate,
                            a.Status
                        FROM ServiceAppointments a
                        LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        ORDER BY a.AppointmentId DESC");
                }
                else if (moduleName.Contains("Inventory") || moduleName.Contains("Part") || moduleName.Contains("Restock"))
                {
                    lblGridTitle.Text = "Live Inventory Parts Table";
                    table = await dbService.ExecuteQueryAsync(@"
                        SELECT TOP 20 
                            p.ProductId,
                            p.ProductCode,
                            p.ProductName,
                            p.UnitPrice
                        FROM Products p
                        ORDER BY p.ProductId DESC");
                }
                else if (moduleName.Contains("Commission") || moduleName.Contains("Technician"))
                {
                    lblGridTitle.Text = "Live Technician Roster";
                    table = await dbService.GetTechniciansAsync();
                }
                else
                {
                    lblGridTitle.Text = "Customer Base & Service History";
                    table = await dbService.GetCustomersAsync();
                }

                if (table != null)
                {
                    dgvDataPreview.DataSource = table;
                    UiTheme.EnsureReadableColumnWidths(dgvDataPreview);
                    lblStatusBadge.Text = "\u25CF Connected";
                }
            }
            catch (Exception ex)
            {
                lblGridTitle.Text = "Preview: " + ex.Message;
                lblStatusBadge.Text = "\u25CF Data service unavailable";
                lblStatusBadge.BackColor = Color.FromArgb(254, 226, 226);
                lblStatusBadge.ForeColor = Color.FromArgb(153, 27, 27);
            }
        }

        private async void btnAction_Click(object sender, EventArgs e)
        {
            if (SessionContext.CurrentAccount?.Role == "Super Admin" && moduleName == "Manage Subscription Plans/Tiers")
            {
                btnAction.Enabled = false;
                try
                {
                string tenant = SelectValue("Tenant to update", new[] { "TenantA", "TenantB", "TenantC" });
                if (string.IsNullOrWhiteSpace(tenant)) return;
                string plan = SelectValue("Subscription plan", new[] { "Basic", "Standard", "Enterprise" });
                if (string.IsNullOrWhiteSpace(plan)) return;
                var plans = await SessionContext.Api.GetRowsAsync("superadmin/plans");
                var selected = plans.FirstOrDefault(x => x.TryGetValue("planName", out var value) && string.Equals(Convert.ToString(value), plan, StringComparison.OrdinalIgnoreCase));
                if (selected == null) { MessageBox.Show("Plan not found. Available plans: Basic, Standard, Enterprise."); return; }
                var planId = Convert.ToInt32(selected["subscriptionPlanId"]);
                await SessionContext.Api.SaveAsync(HttpMethod.Put, "superadmin/subscriptions/" + Uri.EscapeDataString(tenant) + "/plan?subscriptionPlanId=" + planId, null);
                await LoadRelatedDataAsync();
                MessageBox.Show(tenant + " assigned to " + plan + ".", "Plan Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Unable to update subscription", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { btnAction.Enabled = true; }
                return;
            }
            if (SessionContext.CurrentAccount?.Role == "Super Admin")
            {
                try
                {
                    if (moduleName == "Manage Admin Accounts")
                    {
                        string tenant = SelectValue("Tenant", new[] { "TenantA", "TenantB", "TenantC" });
                        if (string.IsNullOrWhiteSpace(tenant)) return;
                        string username = MicrosoftPrompt.Show("Admin username to add", "Create Admin Account");
                        if (string.IsNullOrWhiteSpace(username)) return;
                        var payload = new Dictionary<string, object> { { "username", username.Trim() }, { "tenantName", tenant }, { "role", "Admin" }, { "isActive", true } };
                        await SessionContext.Api.SaveAsync(HttpMethod.Post, "superadmin/accounts", payload);
                        await LoadRelatedDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("System log entries are recorded for subscription and account changes.", "System Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to complete action", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                return;
            }
            MessageBox.Show(
                string.Format("Use Case '{0}' successfully triggered in workspace.\nData operation executed.", moduleName),
                "Action Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string SelectValue(string prompt, string[] choices)
        {
            using (var dialog = new Form { Text = prompt, Width = 340, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false })
            using (var list = new ComboBox { Left = 18, Top = 16, Width = 285, DropDownStyle = ComboBoxStyle.DropDownList })
            using (var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 150, Top = 55, Width = 72 })
            using (var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 231, Top = 55, Width = 72 })
            {
                list.Items.AddRange(choices);
                list.SelectedIndex = 0;
                dialog.Controls.AddRange(new Control[] { list, ok, cancel });
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                return dialog.ShowDialog() == DialogResult.OK ? Convert.ToString(list.SelectedItem) : null;
            }
        }

        private static class MicrosoftPrompt
        {
            public static string Show(string prompt, string title)
            {
                using (var dialog = new Form { Text = title, Width = 390, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false })
                using (var label = new Label { Text = prompt, Left = 16, Top = 14, Width = 340 })
                using (var value = new TextBox { Left = 16, Top = 38, Width = 340 })
                using (var ok = new Button { Text = "Create", DialogResult = DialogResult.OK, Left = 204, Top = 70, Width = 72 })
                using (var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Left = 284, Top = 70, Width = 72 })
                {
                    dialog.Controls.AddRange(new Control[] { label, value, ok, cancel });
                    dialog.AcceptButton = ok;
                    dialog.CancelButton = cancel;
                    return dialog.ShowDialog() == DialogResult.OK ? value.Text : null;
                }
            }
        }
    }
}

