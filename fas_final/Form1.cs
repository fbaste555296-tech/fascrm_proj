using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fas_final
{
    public partial class Form1 : Form
    {
        private const string DemoPassword = "demo123";
        private readonly List<DemoAccount> accounts = CreateAccounts();
        private FlowLayoutPanel roleNavigation;
        private DemoAccount currentAccount;
        private readonly ApiClient api = new ApiClient();

        public Form1()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            LoadLogo();
            CenterLoginCard();
            HideFixedNavigation();
        }

        private void LoadLogo()
        {
            var logoPath = Path.Combine(Application.StartupPath, "Properties", "fas-logo.png");
            if (File.Exists(logoPath))
            {
                using (var source = Image.FromFile(logoPath))
                    picLogo.Image = new Bitmap(source);
            }
        }

        private static List<DemoAccount> CreateAccounts()
        {
            var result = new List<DemoAccount>
            {
                new DemoAccount("superadmin", "Super Admin", "All tenants", "System", "Global"),
                new DemoAccount("adminA", "Admin", "TenantA", "db80282", "Basic"),
                new DemoAccount("managerA", "Manager", "TenantA", "db80282", "Basic"),
                new DemoAccount("technicianA", "Technician", "TenantA", "db80282", "Basic"),
                new DemoAccount("receptionistA", "Receptionist", "TenantA", "db80282", "Basic"),
                new DemoAccount("adminB", "Admin", "TenantB", "db80281", "Standard"),
                new DemoAccount("managerB", "Manager", "TenantB", "db80281", "Standard"),
                new DemoAccount("technicianB", "Technician", "TenantB", "db80281", "Standard"),
                new DemoAccount("receptionistB", "Receptionist", "TenantB", "db80281", "Standard"),
                new DemoAccount("adminC", "Admin", "TenantC", "db80290", "Enterprise"),
                new DemoAccount("managerC", "Manager", "TenantC", "db80290", "Enterprise"),
                new DemoAccount("technicianC", "Technician", "TenantC", "db80290", "Enterprise"),
                new DemoAccount("receptionistC", "Receptionist", "TenantC", "db80290", "Enterprise")
            };
            return result;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var account = accounts.FirstOrDefault(item =>
                string.Equals(item.Username, username, StringComparison.OrdinalIgnoreCase));

            if (account == null)
            {
                ShowLoginError("Invalid account.");
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                if (!await api.LoginAsync(username, txtPassword.Text))
                {
                    ShowLoginError("Sign in failed. Check your credentials and API connection.");
                    return;
                }
            }
            catch (Exception ex) { ShowLoginError(ex.Message); return; }
            finally { btnLogin.Enabled = true; }

            currentAccount = account;
            lblUserSummary.Text = account.Username + "  \u2022  " + account.Role;
            lblTenantBadge.Text = account.TenantName + "  \u2022  " + account.DatabaseName;
            lblTierBadge.Text = account.Tier.ToUpperInvariant() + " TIER  \u2022  " + account.Role.ToUpperInvariant();
            pnlLogin.Visible = false;
            pnlDashboard.Visible = true;
            BuildRoleNavigation();
            ShowModule("Dashboard");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            api.ClearToken();
            currentAccount = null;
            pnlDashboard.Visible = false;
            pnlLogin.Visible = true;
            txtPassword.Clear();
            lblLoginError.Text = string.Empty;
            txtUsername.Focus();
        }

        private void ShowLoginError(string message)
        {
            lblLoginError.Text = message;
            lblLoginError.ForeColor = Color.Firebrick;
        }

        private void pnlLogin_Resize(object sender, EventArgs e)
        {
            CenterLoginCard();
        }

        private void CenterLoginCard()
        {
            if (pnlLoginCard == null || pnlLogin == null)
                return;

            pnlLoginCard.Left = Math.Max(0, (pnlLogin.ClientSize.Width - pnlLoginCard.Width) / 2);
            pnlLoginCard.Top = Math.Max(0, (pnlLogin.ClientSize.Height - pnlLoginCard.Height) / 2);
        }

        private void HideFixedNavigation()
        {
            btnDashboard.Visible = false;
            btnAppointments.Visible = false;
            btnCustomers.Visible = false;
            btnProducts.Visible = false;
            btnProfile.Visible = false;
        }

        private void BuildRoleNavigation()
        {
            HideFixedNavigation();
            if (roleNavigation != null)
                pnlSidebar.Controls.Remove(roleNavigation);

            roleNavigation = new FlowLayoutPanel();
            roleNavigation.BackColor = Color.FromArgb(20, 70, 107);
            roleNavigation.FlowDirection = FlowDirection.TopDown;
            roleNavigation.Location = new Point(15, 183);
            roleNavigation.Size = new Size(205, 445);
            roleNavigation.WrapContents = false;
            roleNavigation.AutoScroll = true;
            pnlSidebar.Controls.Add(roleNavigation);
            roleNavigation.BringToFront();

            AddNavigationButton("Dashboard", "Dashboard");
            foreach (var module in GetModulesForCurrentAccount())
                AddNavigationButton(module, module);
        }

        private void AddNavigationButton(string text, string moduleName)
        {
            var button = new Button();
            button.BackColor = Color.FromArgb(20, 70, 107);
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 9F);
            button.ForeColor = Color.White;
            button.Margin = new Padding(0, 0, 0, 4);
            button.Size = new Size(195, 36);
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
            button.Click += delegate { ShowModule(moduleName); };
            roleNavigation.Controls.Add(button);
        }

        private IEnumerable<string> GetModulesForCurrentAccount()
        {
            if (currentAccount == null)
                return new string[0];

            if (currentAccount.Role == "Super Admin")
                return SuperAdminModules;
            if (currentAccount.Role == "Admin")
                return AdminModules;
            if (currentAccount.Role == "Manager" && HasTier("Standard"))
                return ManagerModules;
            if (currentAccount.Role == "Technician" && HasTier("Standard"))
                return TechnicianModules;
            if (currentAccount.Role == "Receptionist")
                return ReceptionistModules;

            return currentAccount.Role == "Super Admin" ? SuperAdminModules : new string[0];
        }

        private bool HasTier(string requiredTier)
        {
            var levels = new Dictionary<string, int>
            {
                { "Basic", 1 }, { "Standard", 2 }, { "Enterprise", 3 }
            };
            return currentAccount != null && currentAccount.Tier != "Global" &&
                   levels[currentAccount.Tier] >= levels[requiredTier];
        }

        private void ShowModule(string moduleName)
        {
            lblCurrentModule.Text = moduleName;
            pnlContent.Controls.Clear();

            if (moduleName == "Dashboard")
                BuildDashboardModule();
            else if (moduleName == "My Profile")
                BuildProfileModule();
            else if (IsTenantCrudModule(moduleName))
                BuildCrudModule(moduleName);
            else
                BuildUseCaseModule(moduleName);
        }

        private static bool IsTenantCrudModule(string name)
        {
            return new[] { "View Subscription", "Manage Loyalty Rewards", "Manage Technician Profiles", "Manage Branches", "Manage Customer Records", "Manage Permissions for Manager", "Receive and Log Customer Inquiry", "Book Service Appointment", "Track Appointment Status", "Present and Process Invoice", "Notify Customer of Appointment", "Record Customer Complaint/Feedback" }.Contains(name);
        }

        private sealed class CrudSpec
        {
            public string Route; public string Id; public string[] Fields; public string[] Booleans; public string[] Dates;
        }

        private CrudSpec Spec(string name)
        {
            switch (name)
            {
                case "View Subscription": return new CrudSpec { Route = "subscription", Id = "SubscriptionId", Fields = new[] { "TenantName", "Tier", "Status", "BillingDate", "ExpiryDate" }, Dates = new[] { "BillingDate", "ExpiryDate" } };
                case "Manage Loyalty Rewards": return new CrudSpec { Route = "rewards", Id = "RewardId", Fields = new[] { "RewardName", "PointsRequired", "DiscountDescription", "IsActive" }, Booleans = new[] { "IsActive" } };
                case "Manage Technician Profiles": return new CrudSpec { Route = "technicians", Id = "TechnicianId", Fields = new[] { "FullName", "Specialization", "ContactNumber", "Email", "Status" } };
                case "Manage Branches": return new CrudSpec { Route = "branches", Id = "BranchId", Fields = new[] { "BranchName", "Address", "ContactNumber", "IsActive" }, Booleans = new[] { "IsActive" } };
                case "Manage Customer Records": return new CrudSpec { Route = "customers", Id = "CustomerId", Fields = new[] { "FullName", "Email", "Phone", "Address", "LoyaltyPoints", "IsActive" }, Booleans = new[] { "IsActive" } };
                case "Manage Permissions for Manager": return new CrudSpec { Route = "permissions", Id = "PermissionId", Fields = new[] { "ModuleName", "CanView", "CanCreate", "CanEdit", "CanDelete" }, Booleans = new[] { "CanView", "CanCreate", "CanEdit", "CanDelete" } };
                case "Receive and Log Customer Inquiry": return new CrudSpec { Route = "inquiries", Id = "InquiryId", Fields = new[] { "CustomerName", "ContactInfo", "ServiceConcern", "InquiryDate", "Status" }, Dates = new[] { "InquiryDate" } };
                case "Book Service Appointment": case "Track Appointment Status": return new CrudSpec { Route = "appointments", Id = "AppointmentId", Fields = new[] { "CustomerId", "BranchId", "TechnicianId", "ServiceType", "ScheduledDate", "Notes", "Status" }, Dates = new[] { "ScheduledDate" } };
                case "Present and Process Invoice": return new CrudSpec { Route = "invoices", Id = "InvoiceId", Fields = new[] { "AppointmentId", "CustomerId", "ServiceAmount", "Tax", "TotalAmount", "PaymentMethod", "PaymentStatus", "IssuedDate" }, Dates = new[] { "IssuedDate" } };
                case "Notify Customer of Appointment": return new CrudSpec { Route = "notifications", Id = "NotificationId", Fields = new[] { "AppointmentId", "CustomerId", "Channel", "Message", "SentAt", "Status" }, Dates = new[] { "SentAt" } };
                default: return new CrudSpec { Route = "feedback", Id = "FeedbackId", Fields = new[] { "CustomerId", "AppointmentId", "Rating", "Comments", "RecordedDate" }, Dates = new[] { "RecordedDate" } };
            }
        }

        private async void BuildCrudModule(string moduleName)
        {
            var spec = Spec(moduleName);
            AddIntro(moduleName, "TenantA records saved directly to the tenant database.");
            var grid = new DataGridView { Location = new Point(24, 95), Size = new Size(900, 245), ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            pnlContent.Controls.Add(grid);
            var editors = new Dictionary<string, Control>();
            int top = 355;
            foreach (var field in spec.Fields)
            {
                Control input;
                if ((spec.Booleans ?? new string[0]).Contains(field)) input = new CheckBox { Checked = true };
                else if ((spec.Dates ?? new string[0]).Contains(field)) input = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", Width = 220 };
                else if (field == "ServiceType")
                {
                    var combo = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
                    combo.Items.AddRange(new object[] { "Installation", "Maintenance", "Repair" });
                    input = combo;
                }
                else if (field == "Status" || field == "Tier" || field == "PaymentMethod" || field == "Channel")
                {
                    var combo = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDown };
                    if (field == "Tier") combo.Items.AddRange(new object[] { "Basic", "Standard", "Enterprise" });
                    else if (field == "PaymentMethod") combo.Items.AddRange(new object[] { "GCash", "Cash" });
                    else if (field == "Channel") combo.Items.AddRange(new object[] { "SMS", "Email" });
                    else combo.Items.AddRange(new object[] { "Pending", "In Progress", "Completed", "Cancelled", "Active", "Inactive", "New", "Confirmed", "Paid", "Queued", "Sent" });
                    input = combo;
                }
                else input = new TextBox { Width = 220 };
                var row = editors.Count / 3; var col = editors.Count % 3;
                var left = 28 + col * 295; var y = top + row * 55;
                AddLabel(field, left, y - 17, 9F, true, Color.FromArgb(26, 74, 122));
                input.Location = new Point(left, y); input.Width = 255; pnlContent.Controls.Add(input); editors[field] = input;
            }
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var buttonTop = top + (((spec.Fields.Length + 2) / 3) * 55) + 12;
            Button add = MakeCrudButton("Add", 28, buttonTop), update = MakeCrudButton("Update", 120, buttonTop), delete = MakeCrudButton("Delete", 212, buttonTop), refresh = MakeCrudButton("Refresh", 304, buttonTop);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            add.Click += async (s, e) => await SaveCrud(spec, editors, grid, null);
            update.Click += async (s, e) => { var id = SelectedId(grid, spec.Id); if (id != null && moduleName == "Track Appointment Status") { try { await api.SaveAsync(new HttpMethod("PATCH"), "api/tenant/appointments/" + id + "/status", new { status = editors["Status"].Text }); await RefreshCrud(spec, grid); } catch (Exception ex) { MessageBox.Show(ex.Message); } } else if (id != null) await SaveCrud(spec, editors, grid, id); };
            delete.Click += async (s, e) => { var id = SelectedId(grid, spec.Id); if (id != null && MessageBox.Show("Delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) { try { await api.DeleteAsync("api/tenant/" + spec.Route + "/" + id); await RefreshCrud(spec, grid); } catch (Exception ex) { MessageBox.Show(ex.Message); } } };
            refresh.Click += async (s, e) => await RefreshCrud(spec, grid);
            grid.SelectionChanged += (s, e) => { if (grid.CurrentRow != null) foreach (var field in spec.Fields) if (grid.Columns.Contains(field)) SetEditor(editors[field], grid.CurrentRow.Cells[field].Value); };
            await RefreshCrud(spec, grid);
        }

        private Button MakeCrudButton(string text, int x, int y) { var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(82, 30) }; pnlContent.Controls.Add(b); return b; }
        private static object SelectedId(DataGridView grid, string id) { return grid.CurrentRow == null || !grid.Columns.Contains(id) ? null : grid.CurrentRow.Cells[id].Value; }
        private static void SetEditor(Control control, object value) { if (control is CheckBox cb) cb.Checked = Convert.ToBoolean(value ?? false); else if (control is DateTimePicker dt) { DateTime d; if (DateTime.TryParse(Convert.ToString(value), out d)) dt.Value = d; } else if (control is ComboBox combo) combo.Text = Convert.ToString(value); else control.Text = Convert.ToString(value); }
        private static object EditorValue(string name, Control control, CrudSpec spec)
        {
            if ((spec.Booleans ?? new string[0]).Contains(name)) return ((CheckBox)control).Checked;
            if ((spec.Dates ?? new string[0]).Contains(name)) return ((DateTimePicker)control).Value;
            var text = control is ComboBox ? control.Text : control.Text;
            if (new[] { "CustomerId", "BranchId", "TechnicianId", "AppointmentId", "PointsRequired", "LoyaltyPoints", "Rating" }.Contains(name)) { int n; return int.TryParse(text, out n) ? (object)n : null; }
            if (new[] { "ServiceAmount", "Tax", "TotalAmount" }.Contains(name)) { decimal n; return decimal.TryParse(text, out n) ? (object)n : null; }
            return text;
        }
        private async Task SaveCrud(CrudSpec spec, Dictionary<string, Control> editors, DataGridView grid, object id)
        {
            try
            {
                var data = new Dictionary<string, object>(); foreach (var f in spec.Fields) data[f] = EditorValue(f, editors[f], spec);
                if (spec.Route == "appointments" && data.ContainsKey("BranchId") && data["BranchId"] == null) data["BranchId"] = null;
                await api.SaveAsync(id == null ? HttpMethod.Post : HttpMethod.Put, "api/tenant/" + spec.Route + (id == null ? "" : "/" + id), data);
                await RefreshCrud(spec, grid);
                MessageBox.Show(id == null ? "Record added." : "Record updated.", moduleTitle(spec), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private static string moduleTitle(CrudSpec spec) { return spec.Route; }
        private async Task RefreshCrud(CrudSpec spec, DataGridView grid)
        {
            try
            {
                var rows = await api.GetRowsAsync("api/tenant/" + spec.Route);
                var table = new DataTable();
                var columns = new[] { spec.Id }.Concat(spec.Fields).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                foreach (var column in columns)
                    table.Columns.Add(column, typeof(object));

                foreach (var item in rows)
                {
                    var row = table.NewRow();
                    foreach (var column in columns)
                    {
                        var value = item.FirstOrDefault(pair => string.Equals(pair.Key, column, StringComparison.OrdinalIgnoreCase));
                        row[column] = value.Key == null || value.Value == null ? DBNull.Value : value.Value;
                    }
                    table.Rows.Add(row);
                }

                grid.DataSource = table;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Load failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BuildDashboardModule()
        {
            AddIntro("Good morning, " + currentAccount.Username + ".", currentAccount.TenantName + " workspace \u2022 " + currentAccount.Role);
            AddStatCard("Enabled modules", GetModulesForCurrentAccount().Count().ToString("00"), "Based on role and tier", 0);
            AddStatCard("Subscription", currentAccount.Tier, currentAccount.TenantName, 1);
            AddStatCard("Account scope", currentAccount.Role == "Super Admin" ? "GLOBAL" : "TENANT", "Current access scope", 2);
            AddSectionTitle("Access summary", 245);
            AddBodyText(currentAccount.TenantName + "  \u2022  " + currentAccount.Tier + " tier", GetAccessSummary(), 30, 285);
            if (currentAccount.TenantName == "TenantA" && currentAccount.Role != "Super Admin") LoadDashboardCards();
        }

        private async void LoadDashboardCards()
        {
            try
            {
                var data = await api.GetObjectAsync("api/tenant/dashboard");
                var cards = pnlContent.Controls.OfType<Panel>().Take(3).ToList();
                var values = new[] { Convert.ToString(data["enabledModules"]), Convert.ToString(data["totalCustomers"]), Convert.ToString(data["activeAppointments"]), Convert.ToString(data["pendingInvoices"]) };
                if (cards.Count > 0) SetCardValue(cards[0], values[0]);
                if (cards.Count > 1) SetCardValue(cards[1], values[1]);
                if (cards.Count > 2) SetCardValue(cards[2], values[2] + " / " + values[3]);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Dashboard load failed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private static void SetCardValue(Control card, string value) { foreach (Control c in card.Controls) if (c is Label && ((Label)c).Font.Size >= 20) { c.Text = value; break; } }

        private string GetAccessSummary()
        {
            if (currentAccount.Role == "Super Admin")
                return "Global system access: manage admin accounts, subscription plans and tiers, and administrator login logs.";
            if (currentAccount.Role == "Admin")
                return "Tenant administration: view subscription, manage loyalty rewards, technicians, branches, customers, and manager permissions.";
            if (currentAccount.Role == "Manager" && HasTier("Standard"))
                return "Manager access: service jobs, dispatch, payments, inventory, customer classification, analytics, and performance reports.";
            if (currentAccount.Role == "Technician" && HasTier("Standard"))
                return "Technician access: assigned jobs, job status, parts used, and own commission earnings.";
            if (currentAccount.Role == "Receptionist")
                return "Receptionist access: inquiries, appointments, appointment status, invoices, notifications, and customer feedback.";
            return "This role exists in the tenant but is not enabled by the current subscription tier.";
        }

        private void BuildUseCaseModule(string moduleName)
        {
            var descriptions = new Dictionary<string, string>
            {
                { "Manage Admin Accounts", "Create, disable, and review tenant administrator accounts." },
                { "View System Logs", "Review administrator login activity and system events." },
                { "Manage Subscription Plans/Tiers", "Assign Basic, Standard, or Enterprise access to tenants." },
                { "View Subscription", "View the tenant's active subscription and included modules." },
                { "Manage Loyalty Rewards", "Configure customer loyalty points and reward rules." },
                { "Manage Technician Profiles", "Maintain technician profiles, skills, and service assignments." },
                { "Manage Branches", "Create and maintain tenant branches and service locations." },
                { "Manage Customer Records", "Review and maintain customer records for the tenant." },
                { "Manage Permissions for Manager", "Choose which manager capabilities are enabled." },
                { "Create and Assign Service Jobs", "Create service jobs and assign them to technicians." },
                { "Dispatch Technicians", "Dispatch technicians to scheduled service jobs." },
                { "Monitor Live Job Status", "Monitor active jobs and their current status." },
                { "Generate Invoices and Receipts", "Prepare invoices and receipts for completed service work." },
                { "Record Payments", "Record customer payments and payment status." },
                { "Track Commissions", "Review commission amounts from completed jobs." },
                { "Inventory Restock", "Review stock levels and record restock requests." },
                { "Categorized Customer", "Categorize customers by residence, commercial, or enterprise." },
                { "Classify Technician by Services", "Classify technician capability by supported services." },
                { "Tag Service Job Priority", "Set the priority of a service job." },
                { "View Analytics Dashboard", "View operational and revenue analytics." },
                { "View Service Demand Reports", "Review service demand and workload reports." },
                { "Track Customer Retention Metrics", "Review customer retention and repeat-service metrics." },
                { "Generate Revenue Trend Report", "Review revenue trends over time." },
                { "Analyze Technician Performance", "Review technician productivity and completion metrics." },
                { "View Assigned Jobs", "View jobs assigned to the current technician." },
                { "Update Job Status", "Update the status of an assigned service job." },
                { "Log Parts Used", "Record parts used on a service job." },
                { "View Own Commissions Earnings", "View commissions earned from completed work." },
                { "Receive and Log Customer Inquiry", "Record customer questions and service inquiries." },
                { "Book Service Appointment", "Book an appointment for a customer." },
                { "Track Appointment Status", "Track appointment status and schedule changes." },
                { "Present and Process Invoice", "Present and process an invoice for the customer." },
                { "Notify Customer of Appointment", "Send appointment confirmations and reminders." },
                { "Record Customer Complaint/Feedback", "Record customer complaints and feedback." }
            };

            AddIntro(moduleName, descriptions.ContainsKey(moduleName) ? descriptions[moduleName] : "Module access is available for this account.");
            AddActionButton("Open module", 30, 125, delegate
            {
                MessageBox.Show(moduleName + " is ready for API integration.", moduleName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            AddSectionTitle("Current scope", 205);
            AddBodyText("Account", currentAccount.Username + "  \u2022  " + currentAccount.Role, 30, 245);
            AddBodyText("Tenant", currentAccount.TenantName + "  \u2022  " + currentAccount.Tier, 30, 315);
            AddBodyText("Implementation status", "UI workflow is ready. Connect this module to the API for persistent records and actions.", 30, 385);
        }

        private async void BuildProfileModule()
        {
            AddIntro("My Profile", "Your account and tenant access details.");
            try
            {
                var profile = await api.GetObjectAsync("api/tenant/profile");
                var email = new TextBox { Text = Convert.ToString(profile["email"]), Location = new Point(150, 145), Width = 260 };
                var currentPassword = new TextBox { Location = new Point(150, 190), Width = 260, UseSystemPasswordChar = true };
                var newPassword = new TextBox { Location = new Point(150, 235), Width = 260, UseSystemPasswordChar = true };
                AddLabel("Email", 30, 150, 9, true, Color.Navy); AddLabel("Current password", 30, 195, 9, true, Color.Navy); AddLabel("New password", 30, 240, 9, true, Color.Navy);
                pnlContent.Controls.Add(email); pnlContent.Controls.Add(currentPassword); pnlContent.Controls.Add(newPassword);
                var save = MakeCrudButton("Save profile", 150, 285);
                save.Click += async (s, e) => { try { await api.SaveAsync(HttpMethod.Put, "api/tenant/profile", new { email = email.Text, currentPassword = currentPassword.Text, newPassword = newPassword.Text }); MessageBox.Show("Profile updated."); } catch (Exception ex) { MessageBox.Show(ex.Message, "Update failed", MessageBoxButtons.OK, MessageBoxIcon.Error); } };
                AddBodyText("Role / tenant", currentAccount.Role + " \u2022 " + currentAccount.TenantName + " \u2022 " + currentAccount.DatabaseName, 30, 340);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Profile load failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddIntro(string title, string subtitle)
        {
            AddLabel(title, 30, 25, 24F, true, Color.FromArgb(26, 74, 122));
            AddLabel(subtitle, 32, 66, 10F, false, Color.FromArgb(40, 128, 190));
        }

        private void AddStatCard(string title, string value, string caption, int index)
        {
            var card = new Panel();
            card.BackColor = Color.White;
            card.Location = new Point(30 + (index * 220), 105);
            card.Size = new Size(200, 112);
            card.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(card);
            AddLabelTo(card, title, 15, 14, 9F, false, Color.FromArgb(40, 128, 190));
            AddLabelTo(card, value, 15, 35, 25F, true, Color.FromArgb(26, 74, 122));
            AddLabelTo(card, caption, 15, 79, 8F, false, Color.FromArgb(106, 159, 207));
        }

        private void AddSectionTitle(string text, int top)
        {
            AddLabel(text, 30, top, 12F, true, Color.FromArgb(26, 74, 122));
        }

        private void AddBodyText(string title, string text, int left, int top)
        {
            AddLabel(title, left, top, 9F, true, Color.FromArgb(26, 74, 122));
            var label = new Label();
            label.AutoSize = true;
            label.MaximumSize = new Size(760, 0);
            label.Font = new Font("Segoe UI", 10F);
            label.ForeColor = Color.FromArgb(40, 128, 190);
            label.Location = new Point(left, top + 23);
            label.Text = text;
            pnlContent.Controls.Add(label);
        }

        private void AddActionButton(string text, int left, int top, EventHandler clickHandler)
        {
            var button = new Button();
            button.BackColor = Color.FromArgb(58, 154, 217);
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.Location = new Point(left, top);
            button.Size = new Size(155, 38);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.Click += clickHandler;
            pnlContent.Controls.Add(button);
        }

        private void AddLabel(string text, int left, int top, float fontSize, bool bold, Color color)
        {
            AddLabelTo(pnlContent, text, left, top, fontSize, bold, color);
        }

        private void AddLabelTo(Control parent, string text, int left, int top, float fontSize, bool bold, Color color)
        {
            var label = new Label();
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = color;
            label.Location = new Point(left, top);
            label.Text = text;
            parent.Controls.Add(label);
        }

        private void btnDashboard_Click(object sender, EventArgs e) { ShowModule("Dashboard"); }
        private void btnAppointments_Click(object sender, EventArgs e) { ShowModule("Book Service Appointment"); }
        private void btnCustomers_Click(object sender, EventArgs e) { ShowModule("Manage Customer Records"); }
        private void btnProducts_Click(object sender, EventArgs e) { ShowModule("View Subscription"); }
        private void btnProfile_Click(object sender, EventArgs e) { ShowModule("My Profile"); }

        private static readonly string[] SuperAdminModules =
        {
            "Manage Admin Accounts", "View System Logs", "Manage Subscription Plans/Tiers"
        };

        private static readonly string[] AdminModules =
        {
            "View Subscription", "Manage Loyalty Rewards", "Manage Technician Profiles", "Manage Branches",
            "Manage Customer Records", "Manage Permissions for Manager"
        };

        private static readonly string[] ManagerModules =
        {
            "Create and Assign Service Jobs", "Dispatch Technicians", "Monitor Live Job Status",
            "Generate Invoices and Receipts", "Record Payments", "Track Commissions", "Inventory Restock",
            "Categorized Customer", "Classify Technician by Services", "Tag Service Job Priority",
            "View Analytics Dashboard", "View Service Demand Reports", "Track Customer Retention Metrics",
            "Generate Revenue Trend Report", "Analyze Technician Performance"
        };

        private static readonly string[] TechnicianModules =
        {
            "View Assigned Jobs", "Update Job Status", "Log Parts Used", "View Own Commissions Earnings"
        };

        private static readonly string[] ReceptionistModules =
        {
            "Receive and Log Customer Inquiry", "Book Service Appointment", "Track Appointment Status",
            "Present and Process Invoice", "Notify Customer of Appointment", "Record Customer Complaint/Feedback"
        };

        private sealed class DemoAccount
        {
            public DemoAccount(string username, string role, string tenantName, string databaseName, string tier)
            {
                Username = username;
                Role = role;
                TenantName = tenantName;
                DatabaseName = databaseName;
                Tier = tier;
            }

            public string Username { get; private set; }
            public string Role { get; private set; }
            public string TenantName { get; private set; }
            public string DatabaseName { get; private set; }
            public string Tier { get; private set; }
        }
    }
}
