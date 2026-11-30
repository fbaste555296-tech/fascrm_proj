using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;

namespace fas_final.Forms
{
    public partial class LoginForm : Form
    {
        private const string DefaultPassword = "demo123";
        private static bool _localDbInitialized = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            CenterLoginCard();
            LoadLogo();
            if (!_localDbInitialized)
            {
                _localDbInitialized = true;
                _ = SessionContext.EnsureLocalDatabasesExistAsync();
            }
            txtUsername.Focus();
        }

        private void LoadLogo()
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            try
            {
                var logoPath = Path.Combine(Application.StartupPath, "Properties", "fas-logo.png");
                if (File.Exists(logoPath))
                {
                    using (var source = Image.FromFile(logoPath))
                        picLogo.Image = new Bitmap(source);
                }
            }
            catch { }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Please enter a username.");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Please enter a password.");
                return;
            }

            btnLogin.Enabled = false;
            lblError.Text = "Authenticating...";
            lblError.ForeColor = Color.FromArgb(26, 74, 122);

            try
            {
                Account account = null;
                string activeTier = null;
                string subStatus = null;

                // 1. Check Master DB (AdminAccounts table for superadmin and admins)
                var masterResult = await CheckMasterDbAdminAsync(username, password);
                if (masterResult.Matched)
                {
                    if (!masterResult.PasswordValid)
                    {
                        await DatabaseService.LogSystemActivity(username, "MasterCrm", "Login Failed", "Invalid password entered for admin/master account");
                        ShowError("Invalid username or password.");
                        return;
                    }
                    if (!masterResult.IsActive)
                    {
                        await DatabaseService.LogSystemActivity(username, masterResult.TenantName ?? "MasterCrm", "Login Blocked - Deactivated", "Attempted login with deactivated account");
                        ShowError("Your account is deactivated. Please contact the administrator.");
                        return;
                    }

                    string tenant = masterResult.TenantName;
                    string role = masterResult.Role;
                    activeTier = masterResult.AssignedTier;
                    subStatus = masterResult.SubscriptionStatus ?? "Active";

                    if (tenant == "All tenants" || string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        activeTier = "Global";
                        subStatus = "Active";
                        account = new Account(masterResult.Username, role, "All tenants", "System", "Global");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(activeTier))
                        {
                            activeTier = tenant == "TenantA" ? "Basic" : (tenant == "TenantB" ? "Standard" : "Enterprise");
                        }
                        string dbName = tenant == "TenantA" ? "db80282" : (tenant == "TenantB" ? "db80281" : (tenant == "TenantC" ? "db80290" : "System"));
                        account = new Account(masterResult.Username, role, tenant, dbName, activeTier);
                    }
                }
                else
                {
                    // 2. Check Tenant Databases (Users table for Receptionist, Manager, Technician)
                    var tenantResult = await CheckTenantUsersAsync(username, password);
                    if (tenantResult.Matched)
                    {
                        if (!tenantResult.PasswordValid)
                        {
                            await DatabaseService.LogSystemActivity(username, tenantResult.TenantName ?? "Unknown", "Login Failed", "Invalid password entered for tenant user");
                            ShowError("Invalid username or password.");
                            return;
                        }
                        if (!tenantResult.IsActive)
                        {
                            await DatabaseService.LogSystemActivity(username, tenantResult.TenantName ?? "Unknown", "Login Blocked - Deactivated", "Attempted login with deactivated tenant account");
                            ShowError("Your account is deactivated. Please contact the administrator.");
                            return;
                        }

                        string tenant = tenantResult.TenantName;
                        string role = tenantResult.Role;

                        // Query MasterDB for tenant's assigned active plan and status
                        var subInfo = await GetTenantSubscriptionInfoAsync(tenant);
                        activeTier = !string.IsNullOrEmpty(subInfo.Item1) ? subInfo.Item1 : (tenant == "TenantA" ? "Basic" : (tenant == "TenantB" ? "Standard" : "Enterprise"));
                        subStatus = !string.IsNullOrEmpty(subInfo.Item2) ? subInfo.Item2 : "Active";

                        string dbName = tenant == "TenantA" ? "db80282" : (tenant == "TenantB" ? "db80281" : "db80290");
                        account = new Account(tenantResult.Username, role, tenant, dbName, activeTier, tenantResult.TechnicianId, tenantResult.BranchId, tenantResult.BranchName);
                    }
                    else
                    {
                        await DatabaseService.LogSystemActivity(username, "MasterCrm", "Login Failed", "Username not found in Master or Tenant databases");
                        ShowError("Invalid username or password.");
                        return;
                    }
                }

                // Verify Subscription Status
                if (!string.Equals(account.TenantName, "All tenants", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(account.Role, "Super Admin", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.Equals(subStatus, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        await DatabaseService.LogSystemActivity(account.Username, account.TenantName, "Login Blocked - Inactive Subscription", "Subscription status is: " + subStatus);
                        ShowError(string.Format("Login Restricted: {0} subscription is {1}. Please contact the administrator.", account.TenantName, subStatus));
                        return;
                    }
                }

                // Enforce Subscription Tier Access Rules
                // Basic Tier (Tenant A) supports Admin, Receptionist, and Technician roles; Manager requires Standard or Enterprise Tier
                bool isRestrictedRole = string.Equals(account.Role, "Manager", StringComparison.OrdinalIgnoreCase);

                bool isBasicTier = string.Equals(activeTier, "Basic", StringComparison.OrdinalIgnoreCase) ||
                                   string.Equals(activeTier, "Basic Tier", StringComparison.OrdinalIgnoreCase);

                if (isBasicTier && isRestrictedRole)
                {
                    string warningMessage = string.Format(
                        "Login Restricted: {0} is currently on the Basic Tier subscription plan, which does not include access for Manager accounts. Please upgrade to Standard or Enterprise Tier, or sign in using an Admin, Receptionist, or Technician account.",
                        account.TenantName);

                    await DatabaseService.LogSystemActivity(
                        account.Username,
                        account.TenantName,
                        "Login Blocked - Tier Restriction",
                        string.Format("Login blocked: {0} role is restricted under Basic Tier for {1}", account.Role, account.TenantName));

                    MessageBox.Show(warningMessage, "Subscription Tier Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ShowError(warningMessage);
                    SessionContext.CurrentAccount = null;
                    return;
                }

                account.Tier = activeTier;
                SessionContext.CurrentAccount = account;
                await SessionContext.EnsureTechnicianIdLoadedAsync();

                // Log successful login
                await DatabaseService.LogSystemActivity(
                    account.Username,
                    account.TenantName,
                    "Login Success",
                    string.Format("User signed in successfully with role '{0}' ({1} Tier)", account.Role, account.Tier));

                // Close login dialog with OK so Program.Main opens MainDashboardForm cleanly without leaking hidden forms
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError("Sign in error: " + ex.Message);
            }
            finally
            {
                if (!this.IsDisposed && btnLogin != null && !btnLogin.IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }

        private async Task<AdminAuthResult> CheckMasterDbAdminAsync(string username, string enteredPassword)
        {
            var res = new AdminAuthResult();
            try
            {
                string masterConn = SessionContext.GetConnectionString("MasterCrm");
                using (var conn = new SqlConnection(masterConn))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            SELECT TOP 1 a.Username, a.Password, a.TenantName, a.Role, a.IsActive,
                                         p.PlanName AS AssignedTier, s.Status AS SubscriptionStatus
                            FROM AdminAccounts a
                            LEFT JOIN TenantSubscriptions s ON a.TenantName = s.TenantName
                            LEFT JOIN SubscriptionPlans p ON s.SubscriptionPlanId = p.SubscriptionPlanId
                            WHERE LOWER(a.Username) = LOWER(@U)";
                        cmd.Parameters.AddWithValue("@U", username);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                res.Matched = true;
                                res.Username = reader["Username"]?.ToString() ?? username;
                                string dbPassword = reader["Password"]?.ToString();
                                if (string.IsNullOrEmpty(dbPassword)) dbPassword = DefaultPassword;
                                res.PasswordValid = SecurityHelper.VerifyPassword(enteredPassword, dbPassword);
                                res.IsActive = reader["IsActive"] == DBNull.Value || Convert.ToBoolean(reader["IsActive"]);
                                res.TenantName = reader["TenantName"]?.ToString() ?? "TenantA";
                                res.Role = reader["Role"]?.ToString() ?? "Admin";
                                res.AssignedTier = reader["AssignedTier"]?.ToString();
                                res.SubscriptionStatus = reader["SubscriptionStatus"]?.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CheckMasterDbAdminAsync error: " + ex.Message);
            }
            return res;
        }

        public async Task<TenantUserAuthResult> CheckTenantUsersAsync(string username, string enteredPassword)
        {
            var res = new TenantUserAuthResult();
            string[] tenants = new[] { "TenantA", "TenantB", "TenantC" };
            foreach (var t in tenants)
            {
                try
                {
                    string connStr = SessionContext.GetConnectionString(t);
                    using (var conn = new SqlConnection(connStr))
                    {
                        await conn.OpenAsync();
                        using (var cmd = conn.CreateCommand())
                        {
                            bool isTenantC = string.Equals(t, "TenantC", StringComparison.OrdinalIgnoreCase);
                            if (isTenantC)
                            {
                                cmd.CommandText = "SELECT TOP 1 UserId, Username, Password, Role, TenantId, TechnicianId, BranchId, BranchName, IsActive FROM Users WHERE LOWER(Username) = LOWER(@U)";
                            }
                            else
                            {
                                cmd.CommandText = "SELECT TOP 1 UserId, Username, Password, Role, TenantId, TechnicianId, IsActive FROM Users WHERE LOWER(Username) = LOWER(@U)";
                            }

                            cmd.Parameters.AddWithValue("@U", username);
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    res.Matched = true;
                                    res.Username = reader["Username"]?.ToString() ?? username;
                                    string dbPassword = reader["Password"]?.ToString();
                                    if (string.IsNullOrEmpty(dbPassword)) dbPassword = DefaultPassword;
                                    res.PasswordValid = SecurityHelper.VerifyPassword(enteredPassword, dbPassword);
                                    res.IsActive = reader["IsActive"] == DBNull.Value || Convert.ToBoolean(reader["IsActive"]);
                                    res.TenantName = t;
                                    res.Role = reader["Role"]?.ToString() ?? "Technician";
                                    if (reader["TechnicianId"] != DBNull.Value && reader["TechnicianId"] != null)
                                        res.TechnicianId = Convert.ToInt32(reader["TechnicianId"]);

                                    if (isTenantC)
                                    {
                                        if (reader["BranchId"] != DBNull.Value && reader["BranchId"] != null)
                                            res.BranchId = Convert.ToInt32(reader["BranchId"]);
                                        if (reader["BranchName"] != DBNull.Value && reader["BranchName"] != null)
                                            res.BranchName = reader["BranchName"]?.ToString();
                                    }
                                    return res;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("CheckTenantUsersAsync error: " + ex.Message);
                }
            }
            return res;
        }

        private async Task<Tuple<string, string>> GetTenantSubscriptionInfoAsync(string tenantName)
        {
            try
            {
                string masterConn = SessionContext.GetConnectionString("MasterCrm");
                using (var conn = new SqlConnection(masterConn))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            SELECT TOP 1 p.PlanName, s.Status
                            FROM TenantSubscriptions s
                            INNER JOIN SubscriptionPlans p ON s.SubscriptionPlanId = p.SubscriptionPlanId
                            WHERE s.TenantName = @Tenant
                            ORDER BY s.TenantSubscriptionId DESC";
                        cmd.Parameters.AddWithValue("@Tenant", tenantName);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                string plan = reader["PlanName"]?.ToString()?.Trim();
                                string status = reader["Status"]?.ToString()?.Trim();
                                return Tuple.Create(plan, status);
                            }
                        }
                    }
                }
            }
            catch { }

            return Tuple.Create((string)null, (string)null);
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.ForeColor = Color.Firebrick;
        }

        private void pnlBackground_Resize(object sender, EventArgs e)
        {
            CenterLoginCard();
        }

        private void CenterLoginCard()
        {
            if (pnlCard != null && pnlBackground != null)
            {
                pnlCard.Left = Math.Max(10, (pnlBackground.ClientSize.Width - pnlCard.Width) / 2);
                pnlCard.Top = Math.Max(10, (pnlBackground.ClientSize.Height - pnlCard.Height) / 2);
            }
        }

        private class AdminAuthResult
        {
            public bool Matched { get; set; }
            public bool PasswordValid { get; set; }
            public bool IsActive { get; set; }
            public string Username { get; set; }
            public string TenantName { get; set; }
            public string Role { get; set; }
            public string AssignedTier { get; set; }
            public string SubscriptionStatus { get; set; }
        }

        public class TenantUserAuthResult
        {
            public bool Matched { get; set; }
            public bool PasswordValid { get; set; }
            public bool IsActive { get; set; }
            public string Username { get; set; }
            public string TenantName { get; set; }
            public string Role { get; set; }
            public int? TechnicianId { get; set; }
            public int? BranchId { get; set; }
            public string BranchName { get; set; }
        }
    }
}

