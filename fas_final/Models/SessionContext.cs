using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace fas_final.Models
{
    public static class SessionContext
    {
        public static Account CurrentAccount { get; set; }
        public static ApiClient Api { get; } = new ApiClient();
        public static string CurrentToken { get; set; }

        public static int? SelectedActiveBranchId { get; set; }
        public static string SelectedActiveBranchName { get; set; }

        /// <summary>
        /// Hybrid mode: false = Cloud DB (db8028x), true = Local DB ((localdb)\MSSQLLocalDB).
        /// Default is true so all operations save to local SQL Server instance first.
        /// </summary>
        public static bool IsLocalDbMode { get; set; } = true;

        public static async Task EnsureLocalDatabasesExistAsync()
        {
            try
            {
                const string masterConnStr = @"Server=(localdb)\MSSQLLocalDB; Database=master; Integrated Security=True; Connect Timeout=30; TrustServerCertificate=True;";
                using (var conn = new SqlConnection(masterConnStr))
                {
                    await conn.OpenAsync();
                    string[] databases = new[] { "MasterCRM", "TenantA", "TenantB", "TenantC" };
                    foreach (var db in databases)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = string.Format("IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{0}') CREATE DATABASE [{0}];", db);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                // Ensure TenantA has Users table and seeded staff
                try
                {
                    string tenantAConn = GetLocalConnectionString("TenantA");
                    using (var conn = new SqlConnection(tenantAConn))
                    {
                        await conn.OpenAsync();
                        const string initTenantASql = @"
                            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
                            BEGIN
                                CREATE TABLE Users (
                                    UserId INT IDENTITY(1,1) PRIMARY KEY,
                                    Username NVARCHAR(100) NOT NULL UNIQUE,
                                    Password NVARCHAR(255) NOT NULL,
                                    Role NVARCHAR(50) NOT NULL,
                                    TenantId NVARCHAR(50) NULL,
                                    TechnicianId INT NULL,
                                    FullName NVARCHAR(150) NULL,
                                    Email NVARCHAR(150) NULL,
                                    ContactNumber NVARCHAR(50) NULL,
                                    IsActive BIT NOT NULL DEFAULT 1,
                                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                                );
                            END;
                            IF COL_LENGTH('Users', 'Email') IS NULL ALTER TABLE Users ADD Email NVARCHAR(150) NULL;
                            IF COL_LENGTH('Users', 'ContactNumber') IS NULL ALTER TABLE Users ADD ContactNumber NVARCHAR(50) NULL;
                            IF COL_LENGTH('Users', 'FullName') IS NULL ALTER TABLE Users ADD FullName NVARCHAR(150) NULL;
                            IF COL_LENGTH('Users', 'CreatedAt') IS NULL ALTER TABLE Users ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'receptionista')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, FullName, IsActive, CreatedAt)
                                VALUES ('receptionistA', 'demo123', 'Receptionist', 'TenantA', 'Receptionist A', 1, GETDATE());
                            END;";
                        using (var cmd = new SqlCommand(initTenantASql, conn))
                        {
                            cmd.CommandTimeout = 15;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
                catch { }

                // Ensure TenantB has Users table and seeded staff (receptionistB, managerB, techB, tech_testing_b, technicianB)
                try
                {
                    string tenantBConn = GetLocalConnectionString("TenantB");
                    using (var conn = new SqlConnection(tenantBConn))
                    {
                        await conn.OpenAsync();
                        const string initTenantBSql = @"
                            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users')
                            BEGIN
                                CREATE TABLE Users (
                                    UserId INT IDENTITY(1,1) PRIMARY KEY,
                                    Username NVARCHAR(100) NOT NULL UNIQUE,
                                    Password NVARCHAR(255) NOT NULL,
                                    Role NVARCHAR(50) NOT NULL,
                                    TenantId NVARCHAR(50) NULL,
                                    TechnicianId INT NULL,
                                    FullName NVARCHAR(150) NULL,
                                    Email NVARCHAR(150) NULL,
                                    ContactNumber NVARCHAR(50) NULL,
                                    IsActive BIT NOT NULL DEFAULT 1,
                                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                                );
                            END;
                            IF COL_LENGTH('Users', 'Email') IS NULL ALTER TABLE Users ADD Email NVARCHAR(150) NULL;
                            IF COL_LENGTH('Users', 'ContactNumber') IS NULL ALTER TABLE Users ADD ContactNumber NVARCHAR(50) NULL;
                            IF COL_LENGTH('Users', 'FullName') IS NULL ALTER TABLE Users ADD FullName NVARCHAR(150) NULL;
                            IF COL_LENGTH('Users', 'CreatedAt') IS NULL ALTER TABLE Users ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'receptionistb')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, IsActive, CreatedAt)
                                VALUES ('receptionistB', 'demo123', 'Receptionist', 'TenantB', 1, GETDATE());
                            END;
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'managerb')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, IsActive, CreatedAt)
                                VALUES ('managerB', 'demo123', 'Manager', 'TenantB', 1, GETDATE());
                            END;
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'technicianb')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, IsActive, CreatedAt)
                                VALUES ('technicianB', 'demo123', 'Technician', 'TenantB', 1, GETDATE());
                            END;
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'techb')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, IsActive, CreatedAt)
                                VALUES ('techB', 'demo123', 'Technician', 'TenantB', 1, GETDATE());
                            END;
                            IF NOT EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = 'tech_testing_b')
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, IsActive, CreatedAt)
                                VALUES ('tech_testing_b', 'demo123', 'Technician', 'TenantB', 1, GETDATE());
                            END;";
                        using (var cmd = new SqlCommand(initTenantBSql, conn))
                        {
                            cmd.CommandTimeout = 15;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
                catch { }

                // Ensure Invoices and ServiceAppointments have LoyaltyRewardName across TenantA, TenantB, and TenantC
                foreach (var tenantName in new[] { "TenantA", "TenantB", "TenantC" })
                {
                    try
                    {
                        string tConnStr = GetLocalConnectionString(tenantName);
                        using (var conn = new SqlConnection(tConnStr))
                        {
                            await conn.OpenAsync();
                            const string initLoyaltyColsSql = @"
                                IF OBJECT_ID('Invoices', 'U') IS NOT NULL AND COL_LENGTH('Invoices', 'LoyaltyRewardName') IS NULL
                                    ALTER TABLE Invoices ADD LoyaltyRewardName NVARCHAR(150) NULL;
                                IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'LoyaltyRewardName') IS NULL
                                    ALTER TABLE ServiceAppointments ADD LoyaltyRewardName NVARCHAR(150) NULL;
                                IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'BookingPointsAwarded') IS NULL
                                    ALTER TABLE ServiceAppointments ADD BookingPointsAwarded BIT NOT NULL DEFAULT 0;";
                            using (var cmd = new SqlCommand(initLoyaltyColsSql, conn))
                            {
                                cmd.CommandTimeout = 15;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EnsureLocalDatabasesExistAsync: " + ex.Message);
            }
        }

        public static async Task EnsureTechnicianIdLoadedAsync()
        {
            if (CurrentAccount == null || !string.Equals(CurrentAccount.Role, "Technician", StringComparison.OrdinalIgnoreCase))
                return;

            if (CurrentAccount.TechnicianId.HasValue && CurrentAccount.TechnicianId.Value > 0)
                return;

            try
            {
                string connStr = GetConnectionStringForCurrentTenant();
                using (var conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT TechnicianId FROM Users WHERE Username = @U AND TechnicianId IS NOT NULL";
                        cmd.Parameters.AddWithValue("@U", CurrentAccount.Username);
                        var val = await cmd.ExecuteScalarAsync();
                        if (val != null && val != DBNull.Value)
                        {
                            CurrentAccount.TechnicianId = Convert.ToInt32(val);
                            return;
                        }

                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT TOP 1 TechnicianId FROM Technicians WHERE Status = 'Active' ORDER BY TechnicianId";
                        var firstTech = await cmd.ExecuteScalarAsync();
                        if (firstTech != null && firstTech != DBNull.Value)
                        {
                            CurrentAccount.TechnicianId = Convert.ToInt32(firstTech);
                            return;
                        }
                    }
                }
            }
            catch
            {
                CurrentAccount.TechnicianId = 1;
            }
        }

        public static async Task EnsureUserBranchLoadedAsync()
        {
            if (CurrentAccount == null) return;
            if (!string.Equals(CurrentAccount.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase)) return;
            if (CurrentAccount.BranchId.HasValue && !string.IsNullOrEmpty(CurrentAccount.BranchName)) return;

            try
            {
                string connStr = GetConnectionStringForCurrentTenant();
                using (var conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT BranchId, BranchName FROM Users WHERE Username = @U";
                        cmd.Parameters.AddWithValue("@U", CurrentAccount.Username);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                if (reader["BranchId"] != DBNull.Value && reader["BranchId"] != null)
                                    CurrentAccount.BranchId = Convert.ToInt32(reader["BranchId"]);
                                if (reader["BranchName"] != DBNull.Value && reader["BranchName"] != null)
                                    CurrentAccount.BranchName = reader["BranchName"]?.ToString();
                            }
                        }
                    }
                }
            }
            catch { }
        }

        public static string GetActiveDatabaseModeLabel()
        {
            return IsLocalDbMode ? "Local DB ((localdb)\\MSSQLLocalDB)" : "Cloud DB (databaseasp.net)";
        }

        public static string GetConnectionStringForCurrentTenant()
        {
            if (CurrentAccount == null)
                return GetConnectionString("TenantA");

            return GetConnectionString(CurrentAccount.TenantName);
        }

        public static string GetConnectionString(string tenantOrMaster)
        {
            if (IsLocalDbMode)
            {
                return GetLocalConnectionString(tenantOrMaster);
            }

            try
            {
                var setting = ConfigurationManager.ConnectionStrings[tenantOrMaster];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                    return setting.ConnectionString;
            }
            catch
            {
                // Fall back to built-in fallback credentials
            }

            return GetDefaultCloudConnectionString(tenantOrMaster);
        }

        public static string GetLocalConnectionString(string tenantOrMaster)
        {
            string dbName;
            switch (tenantOrMaster)
            {
                case "TenantA": dbName = "TenantA"; break;
                case "TenantB": dbName = "TenantB"; break;
                case "TenantC": dbName = "TenantC"; break;
                case "MasterCrm":
                default: dbName = "MasterCRM"; break;
            }
            return string.Format(@"Server=(localdb)\MSSQLLocalDB; Database={0}; Integrated Security=True; MultipleActiveResultSets=True; Connect Timeout=10; TrustServerCertificate=True;", dbName);
        }

        public static string GetCloudConnectionString(string tenantOrMaster)
        {
            try
            {
                var setting = ConfigurationManager.ConnectionStrings[tenantOrMaster];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    var builder = new SqlConnectionStringBuilder(setting.ConnectionString);
                    builder.ConnectTimeout = 10;
                    return builder.ConnectionString;
                }
            }
            catch { }

            return GetDefaultCloudConnectionString(tenantOrMaster);
        }

        public static string GetDefaultCloudConnectionString(string tenant)
        {
            var environmentVariable = tenant == "MasterCrm"
                ? "FAS_MASTERCRM_CONNECTION_STRING"
                : $"FAS_{tenant.ToUpperInvariant()}_CONNECTION_STRING";
            var connectionString = Environment.GetEnvironmentVariable(environmentVariable);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Cloud connection string is not configured. Set the {environmentVariable} environment variable or add it to App.config.");
            }

            return connectionString;
        }

        public static bool HasTier(string requiredTier)
        {
            if (CurrentAccount == null) return false;
            if (CurrentAccount.Tier == "Global") return true;

            var levels = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "Basic", 1 },
                { "Standard", 2 },
                { "Enterprise", 3 }
            };

            int currentLevel = levels.ContainsKey(CurrentAccount.Tier) ? levels[CurrentAccount.Tier] : 1;
            int reqLevel = levels.ContainsKey(requiredTier) ? levels[requiredTier] : 1;
            return currentLevel >= reqLevel;
        }

        public static List<Account> GetAvailableAccounts()
        {
            return new List<Account>
            {
                new Account("superadmin", "Super Admin", "All tenants", "System", "Global"),
                new Account("adminA", "Admin", "TenantA", "db80282", "Basic"),
                new Account("managerA", "Manager", "TenantA", "db80282", "Basic"),
                new Account("technicianA", "Technician", "TenantA", "db80282", "Basic"),
                new Account("receptionistA", "Receptionist", "TenantA", "db80282", "Basic"),
                new Account("adminB", "Admin", "TenantB", "db80281", "Standard"),
                new Account("managerB", "Manager", "TenantB", "db80281", "Standard"),
                new Account("technicianB", "Technician", "TenantB", "db80281", "Standard"),
                new Account("receptionistB", "Receptionist", "TenantB", "db80281", "Standard"),
                new Account("adminC", "Admin", "TenantC", "db80290", "Enterprise"),
                new Account("managerC", "Manager", "TenantC", "db80290", "Enterprise"),
                new Account("technicianC", "Technician", "TenantC", "db80290", "Enterprise"),
                new Account("receptionistC", "Receptionist", "TenantC", "db80290", "Enterprise")
            };
        }
    }
}
