using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using fas_final.Models;

namespace fas_final.Services
{
    public class SyncResult
    {
        public int SyncedAppointments { get; set; }
        public int SyncedCustomers { get; set; }
        public int SyncedTechnicians { get; set; }
        public int SyncedInvoices { get; set; }
        public int SyncedInventoryParts { get; set; }
        public int SyncedFeedback { get; set; }
        public int SyncedNotifications { get; set; }
        public int SyncedLoyaltyRewards { get; set; }
        public int SyncedBranches { get; set; }
        public int SyncedStaffAccounts { get; set; }
        public int SyncedAdminAccounts { get; set; }
        public int SyncedSubscriptions { get; set; }
        public int SyncedSystemLogs { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class HybridSyncService
    {
        public async Task<SyncResult> SyncToCloudAsync()
        {
            var result = new SyncResult { Success = true };
            string tenant = SessionContext.CurrentAccount?.TenantName ?? "TenantA";
            string role = SessionContext.CurrentAccount?.Role ?? "";
            string actor = SessionContext.CurrentAccount?.Username ?? "admin";

            bool isSuperAdmin = string.Equals(tenant, "All tenants", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase);

            var syncErrors = new List<string>();

            try
            {
                // 1. Execute Global Master Sync (AdminAccounts, TenantSubscriptions, SystemLogs)
                try
                {
                    await SyncMasterTablesAsync(result);
                }
                catch (Exception exMaster)
                {
                    syncErrors.Add("Master DB: " + exMaster.Message);
                }

                // 2. Execute Tenant Data Sync
                string[] tenantsToSync = isSuperAdmin
                    ? new[] { "TenantA", "TenantB", "TenantC" }
                    : new[] { tenant };

                foreach (var t in tenantsToSync)
                {
                    try
                    {
                        await SyncTenantAsync(t, result);
                    }
                    catch (Exception exTenant)
                    {
                        syncErrors.Add(t + ": " + exTenant.Message);
                    }
                }

                if (syncErrors.Count > 0)
                {
                    result.Success = false;
                    result.Message = "Sync encountered error(s):\n\u2022 " + string.Join("\n\u2022 ", syncErrors);
                    await DatabaseService.LogSystemActivity(
                        actor,
                        isSuperAdmin ? "MasterCrm" : tenant,
                        "Sync Cloud Failed",
                        result.Message);
                    return result;
                }

                // Format confirmation summary
                string branchSummary = result.SyncedBranches > 0 || result.SyncedStaffAccounts > 0
                    ? string.Format("\u2022 Branches: {0} synced\n\u2022 Staff Accounts: {1} synced\n", result.SyncedBranches, result.SyncedStaffAccounts)
                    : string.Empty;

                result.Message = string.Format(
                    "Cloud Synchronization Completed Successfully!\n\n" +
                    "--- Global Master DB ---\n" +
                    "\u2022 Admin Accounts: {0} synced\n" +
                    "\u2022 Subscriptions: {1} synced\n" +
                    "\u2022 System Logs: {2} synced\n\n" +
                    "--- Tenant Databases ({3}) ---\n" +
                    "{4}" +
                    "\u2022 Appointments: {5} synced\n" +
                    "\u2022 Customers: {6} synced\n" +
                    "\u2022 Technicians: {7} synced\n" +
                    "\u2022 Invoices: {8} synced\n" +
                    "\u2022 Inventory Parts: {9} synced\n" +
                    "\u2022 Customer Feedback: {10} synced\n" +
                    "\u2022 Notifications: {11} synced\n" +
                    "\u2022 Loyalty Rewards: {12} synced\n\n" +
                    "All local records from (localdb)\\MSSQLLocalDB are now synchronized with remote Cloud DB.",
                    result.SyncedAdminAccounts,
                    result.SyncedSubscriptions,
                    result.SyncedSystemLogs,
                    string.Join(", ", tenantsToSync),
                    branchSummary,
                    result.SyncedAppointments,
                    result.SyncedCustomers,
                    result.SyncedTechnicians,
                    result.SyncedInvoices,
                    result.SyncedInventoryParts,
                    result.SyncedFeedback,
                    result.SyncedNotifications,
                    result.SyncedLoyaltyRewards);

                // Log sync result in MasterCRM SystemLogs
                await DatabaseService.LogSystemActivity(
                    actor,
                    isSuperAdmin ? "MasterCrm" : tenant,
                    "Sync Cloud",
                    string.Format("Cloud sync completed: {0} Admins, {1} Branches, {2} Staff, {3} Appts, {4} Custs, {5} Techs, {6} Invoices synced to Cloud DB",
                        result.SyncedAdminAccounts, result.SyncedBranches, result.SyncedStaffAccounts, result.SyncedAppointments,
                        result.SyncedCustomers, result.SyncedTechnicians, result.SyncedInvoices));
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Sync failed: " + ex.Message;
                await DatabaseService.LogSystemActivity(
                    actor,
                    tenant,
                    "Sync Cloud Failed",
                    "Error during synchronization: " + ex.Message);
            }

            return result;
        }

        private async Task SyncMasterTablesAsync(SyncResult result)
        {
            string localConnStr = SessionContext.GetLocalConnectionString("MasterCrm");
            string cloudConnStr = SessionContext.GetCloudConnectionString("MasterCrm");

            using (var localConn = new SqlConnection(localConnStr))
            using (var cloudConn = new SqlConnection(cloudConnStr))
            {
                await localConn.OpenAsync();
                await cloudConn.OpenAsync();

                // A. Pull missing cloud admin records down to local MasterCRM
                const string selectCloudAdmins = "SELECT Username, Password, TenantName, Role, IsActive, CreatedAt FROM AdminAccounts";
                var cloudAdminsTable = new DataTable();
                using (var cmd = new SqlCommand(selectCloudAdmins, cloudConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        cloudAdminsTable.Load(reader);
                    }
                }

                foreach (DataRow row in cloudAdminsTable.Rows)
                {
                    string username = row["Username"]?.ToString();
                    if (string.IsNullOrWhiteSpace(username)) continue;

                    const string checkLocalSql = "SELECT COUNT(*) FROM AdminAccounts WHERE Username = @U";
                    using (var checkCmd = new SqlCommand(checkLocalSql, localConn))
                    {
                        checkCmd.CommandTimeout = 15;
                        checkCmd.Parameters.AddWithValue("@U", username);
                        int count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                        if (count == 0)
                        {
                            const string insertLocalSql = @"
                                INSERT INTO AdminAccounts (Username, Password, TenantName, Role, IsActive, CreatedAt)
                                VALUES (@U, @P, @T, @R, @A, @C)";
                            using (var insCmd = new SqlCommand(insertLocalSql, localConn))
                            {
                                insCmd.CommandTimeout = 15;
                                insCmd.Parameters.AddWithValue("@U", username);
                                insCmd.Parameters.AddWithValue("@P", row["Password"] ?? "demo123");
                                insCmd.Parameters.AddWithValue("@T", row["TenantName"] ?? "TenantA");
                                insCmd.Parameters.AddWithValue("@R", row["Role"] ?? "Admin");
                                insCmd.Parameters.AddWithValue("@A", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                                insCmd.Parameters.AddWithValue("@C", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                                await insCmd.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }

                // B. Upsert all local AdminAccounts to Cloud MasterDB
                const string selectLocalAdmins = "SELECT Username, Password, TenantName, Role, IsActive, CreatedAt FROM AdminAccounts";
                var localAdminsTable = new DataTable();
                using (var cmd = new SqlCommand(selectLocalAdmins, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        localAdminsTable.Load(reader);
                    }
                }

                foreach (DataRow row in localAdminsTable.Rows)
                {
                    string username = row["Username"]?.ToString();
                    if (string.IsNullOrWhiteSpace(username)) continue;

                    const string upsertAdminSql = @"
                        IF EXISTS (SELECT 1 FROM AdminAccounts WHERE Username = @U)
                        BEGIN
                            UPDATE AdminAccounts
                            SET Password = @P, TenantName = @T, Role = @R, IsActive = @A
                            WHERE Username = @U
                        END
                        ELSE
                        BEGIN
                            INSERT INTO AdminAccounts (Username, Password, TenantName, Role, IsActive, CreatedAt)
                            VALUES (@U, @P, @T, @R, @A, @C)
                        END";

                    using (var upCmd = new SqlCommand(upsertAdminSql, cloudConn))
                    {
                        upCmd.CommandTimeout = 15;
                        upCmd.Parameters.AddWithValue("@U", username);
                        upCmd.Parameters.AddWithValue("@P", row["Password"] ?? "demo123");
                        upCmd.Parameters.AddWithValue("@T", row["TenantName"] ?? "TenantA");
                        upCmd.Parameters.AddWithValue("@R", row["Role"] ?? "Admin");
                        upCmd.Parameters.AddWithValue("@A", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                        upCmd.Parameters.AddWithValue("@C", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                        await upCmd.ExecuteNonQueryAsync();
                        result.SyncedAdminAccounts++;
                    }
                }

                // C. Upsert local TenantSubscriptions to Cloud MasterDB
                const string selectLocalSubs = "SELECT TenantName, SubscriptionPlanId, Status, AssignedAt, ExpiresAt FROM TenantSubscriptions";
                var localSubsTable = new DataTable();
                using (var cmd = new SqlCommand(selectLocalSubs, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        localSubsTable.Load(reader);
                    }
                }

                foreach (DataRow row in localSubsTable.Rows)
                {
                    string tenantName = row["TenantName"]?.ToString();
                    if (string.IsNullOrWhiteSpace(tenantName)) continue;

                    const string upsertSubSql = @"
                        IF EXISTS (SELECT 1 FROM TenantSubscriptions WHERE TenantName = @T)
                        BEGIN
                            UPDATE TenantSubscriptions
                            SET SubscriptionPlanId = @PlanId, Status = @Status, AssignedAt = @AssignedAt, ExpiresAt = @ExpiresAt
                            WHERE TenantName = @T
                        END
                        ELSE
                        BEGIN
                            INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt, ExpiresAt)
                            VALUES (@T, @PlanId, @Status, @AssignedAt, @ExpiresAt)
                        END";

                    using (var upCmd = new SqlCommand(upsertSubSql, cloudConn))
                    {
                        upCmd.CommandTimeout = 15;
                        upCmd.Parameters.AddWithValue("@T", tenantName);
                        upCmd.Parameters.AddWithValue("@PlanId", row["SubscriptionPlanId"]);
                        upCmd.Parameters.AddWithValue("@Status", row["Status"] ?? "Active");
                        upCmd.Parameters.AddWithValue("@AssignedAt", row["AssignedAt"] != DBNull.Value ? row["AssignedAt"] : DateTime.Now);
                        upCmd.Parameters.AddWithValue("@ExpiresAt", row["ExpiresAt"] != DBNull.Value ? row["ExpiresAt"] : (object)DBNull.Value);
                        await upCmd.ExecuteNonQueryAsync();
                        result.SyncedSubscriptions++;
                    }
                }

                // D. Upsert local SystemLogs to Cloud MasterDB (top 30 recent)
                const string selectLocalLogs = "SELECT TOP 30 ActorUsername, TenantName, Action, Details, OccurredAt FROM SystemLogs ORDER BY OccurredAt DESC";
                var localLogsTable = new DataTable();
                using (var cmd = new SqlCommand(selectLocalLogs, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        localLogsTable.Load(reader);
                    }
                }

                foreach (DataRow row in localLogsTable.Rows)
                {
                    const string insertLogSql = @"
                        IF NOT EXISTS (SELECT 1 FROM SystemLogs WHERE ActorUsername = @Actor AND Action = @Action AND OccurredAt = @OccurredAt)
                        BEGIN
                            INSERT INTO SystemLogs (ActorUsername, TenantName, Action, Details, OccurredAt)
                            VALUES (@Actor, @Tenant, @Action, @Details, @OccurredAt)
                        END";

                    using (var logCmd = new SqlCommand(insertLogSql, cloudConn))
                    {
                        logCmd.CommandTimeout = 15;
                        logCmd.Parameters.AddWithValue("@Actor", row["ActorUsername"] ?? "system");
                        logCmd.Parameters.AddWithValue("@Tenant", row["TenantName"] ?? "MasterCrm");
                        logCmd.Parameters.AddWithValue("@Action", row["Action"] ?? "General");
                        logCmd.Parameters.AddWithValue("@Details", row["Details"] ?? string.Empty);
                        logCmd.Parameters.AddWithValue("@OccurredAt", row["OccurredAt"]);
                        await logCmd.ExecuteNonQueryAsync();
                        result.SyncedSystemLogs++;
                    }
                }
            }
        }

        private async Task SyncTenantAsync(string tenant, SyncResult result)
        {
            string localConnStr = SessionContext.GetLocalConnectionString(tenant);
            string cloudConnStr = SessionContext.GetCloudConnectionString(tenant);

            using (var localConn = new SqlConnection(localConnStr))
            using (var cloudConn = new SqlConnection(cloudConnStr))
            {
                await localConn.OpenAsync();
                await cloudConn.OpenAsync();

                bool isTenantC = string.Equals(tenant, "TenantC", StringComparison.OrdinalIgnoreCase);

                // 0A. Sync Branches (Exclusively for Multi-Branch Tenants like TenantC)
                if (isTenantC)
                {
                    const string ensureBranchesSql = @"
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Branches')
                        BEGIN
                            CREATE TABLE Branches (
                                BranchId INT IDENTITY(1,1) PRIMARY KEY,
                                BranchCode NVARCHAR(50) NOT NULL UNIQUE,
                                BranchName NVARCHAR(150) NOT NULL,
                                Address NVARCHAR(250) NULL,
                                ContactNumber NVARCHAR(50) NULL,
                                IsActive BIT NOT NULL DEFAULT 1,
                                CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                            );
                        END;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Branches' AND COLUMN_NAME = 'BranchCode')
                            ALTER TABLE Branches ADD BranchCode NVARCHAR(50) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Branches' AND COLUMN_NAME = 'CreatedAt')
                            ALTER TABLE Branches ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();
                        UPDATE Branches SET BranchCode = 'BR-' + CAST(BranchId AS NVARCHAR(10)) WHERE BranchCode IS NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE Users ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE Users ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Technicians' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE Technicians ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Technicians' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE Technicians ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Customers' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE Customers ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Customers' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE Customers ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceAppointments' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE ServiceAppointments ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceAppointments' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE ServiceAppointments ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Invoices' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE Invoices ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Invoices' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE Invoices ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'InventoryParts' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE InventoryParts ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'InventoryParts' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE InventoryParts ADD BranchName NVARCHAR(150) NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CustomerFeedback' AND COLUMN_NAME = 'BranchId')
                            ALTER TABLE CustomerFeedback ADD BranchId INT NULL;
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CustomerFeedback' AND COLUMN_NAME = 'BranchName')
                            ALTER TABLE CustomerFeedback ADD BranchName NVARCHAR(150) NULL;";

                    using (var cmd = new SqlCommand(ensureBranchesSql, localConn))
                    {
                        cmd.CommandTimeout = 15;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    using (var cmd = new SqlCommand(ensureBranchesSql, cloudConn))
                    {
                        cmd.CommandTimeout = 15;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Sync Branches
                    const string selectBranches = "SELECT BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt FROM Branches";
                    var branchesTable = new DataTable();
                    using (var cmd = new SqlCommand(selectBranches, localConn))
                    {
                        cmd.CommandTimeout = 15;
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            branchesTable.Load(reader);
                        }
                    }

                    foreach (DataRow row in branchesTable.Rows)
                    {
                        const string upsertBranchSql = @"
                            IF EXISTS (SELECT 1 FROM Branches WHERE BranchCode = @Code)
                            BEGIN
                                UPDATE Branches
                                SET BranchName = @Name, Address = @Address, ContactNumber = @Phone, IsActive = @IsActive
                                WHERE BranchCode = @Code;
                            END
                            ELSE
                            BEGIN
                                INSERT INTO Branches (BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt)
                                VALUES (@Code, @Name, @Address, @Phone, @IsActive, @CreatedAt);
                            END";
                        using (var cmd = new SqlCommand(upsertBranchSql, cloudConn))
                        {
                            cmd.CommandTimeout = 15;
                            cmd.Parameters.AddWithValue("@Code", row["BranchCode"]);
                            cmd.Parameters.AddWithValue("@Name", row["BranchName"]);
                            cmd.Parameters.AddWithValue("@Address", row["Address"] ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Phone", row["ContactNumber"] ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@IsActive", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                            cmd.Parameters.AddWithValue("@CreatedAt", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                            await cmd.ExecuteNonQueryAsync();
                            result.SyncedBranches++;
                        }
                    }
                }

                // 0B. Sync Users (Staff Login Accounts)
                const string ensureUserColumns = @"
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Email')
                        ALTER TABLE Users ADD Email NVARCHAR(150) NULL;
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'ContactNumber')
                        ALTER TABLE Users ADD ContactNumber NVARCHAR(50) NULL;
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'FullName')
                        ALTER TABLE Users ADD FullName NVARCHAR(150) NULL;
                    IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'CreatedAt')
                        ALTER TABLE Users ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();";
                using (var cmd = new SqlCommand(ensureUserColumns, localConn))
                {
                    cmd.CommandTimeout = 15;
                    await cmd.ExecuteNonQueryAsync();
                }
                using (var cmd = new SqlCommand(ensureUserColumns, cloudConn))
                {
                    cmd.CommandTimeout = 15;
                    await cmd.ExecuteNonQueryAsync();
                }

                // Ensure Invoices & ServiceAppointments have LoyaltyRewardName and BookingPointsAwarded
                const string ensureInvoiceAndApptColumns = @"
                    IF OBJECT_ID('Invoices', 'U') IS NOT NULL AND COL_LENGTH('Invoices', 'LoyaltyRewardName') IS NULL
                        ALTER TABLE Invoices ADD LoyaltyRewardName NVARCHAR(150) NULL;
                    IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'LoyaltyRewardName') IS NULL
                        ALTER TABLE ServiceAppointments ADD LoyaltyRewardName NVARCHAR(150) NULL;
                    IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'BookingPointsAwarded') IS NULL
                        ALTER TABLE ServiceAppointments ADD BookingPointsAwarded BIT NOT NULL DEFAULT 0;";
                using (var cmd = new SqlCommand(ensureInvoiceAndApptColumns, localConn))
                {
                    cmd.CommandTimeout = 15;
                    await cmd.ExecuteNonQueryAsync();
                }
                using (var cmd = new SqlCommand(ensureInvoiceAndApptColumns, cloudConn))
                {
                    cmd.CommandTimeout = 15;
                    await cmd.ExecuteNonQueryAsync();
                }

                string selectUsers = isTenantC
                    ? "SELECT Username, Password, Role, TenantId, TechnicianId, BranchId, BranchName, FullName, Email, ContactNumber, IsActive, CreatedAt FROM Users"
                    : "SELECT Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, IsActive, CreatedAt FROM Users";

                var usersTable = new DataTable();
                using (var cmd = new SqlCommand(selectUsers, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        usersTable.Load(reader);
                    }
                }

                foreach (DataRow row in usersTable.Rows)
                {
                    string uname = row["Username"]?.ToString();
                    if (string.IsNullOrWhiteSpace(uname)) continue;

                    string upsertUserSql = isTenantC ? @"
                        DECLARE @TargetTechId INT = NULL;
                        IF @TechId IS NOT NULL
                        BEGIN
                            IF EXISTS (SELECT 1 FROM Technicians WHERE TechnicianId = @TechId)
                                SET @TargetTechId = @TechId;
                            ELSE
                                SET @TargetTechId = (SELECT TOP 1 TechnicianId FROM Technicians WHERE FullName = @U OR Email = @U);
                        END

                        IF EXISTS (SELECT 1 FROM Users WHERE Username = @U)
                        BEGIN
                            UPDATE Users
                            SET Password = @P, Role = @R, TenantId = @T, TechnicianId = @TargetTechId, FullName = @FullName, Email = @Email, ContactNumber = @Phone, BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                            WHERE Username = @U;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, BranchId, BranchName, IsActive, CreatedAt)
                            VALUES (@U, @P, @R, @T, @TargetTechId, @FullName, @Email, @Phone, @BId, @BName, @IsActive, @CreatedAt);
                        END"
                    : @"
                        DECLARE @TargetTechId INT = NULL;
                        IF @TechId IS NOT NULL
                        BEGIN
                            IF EXISTS (SELECT 1 FROM Technicians WHERE TechnicianId = @TechId)
                                SET @TargetTechId = @TechId;
                            ELSE
                                SET @TargetTechId = (SELECT TOP 1 TechnicianId FROM Technicians WHERE FullName = @U OR Email = @U);
                        END

                        IF EXISTS (SELECT 1 FROM Users WHERE Username = @U)
                        BEGIN
                            UPDATE Users
                            SET Password = @P, Role = @R, TenantId = @T, TechnicianId = @TargetTechId, FullName = @FullName, Email = @Email, ContactNumber = @Phone, IsActive = @IsActive
                            WHERE Username = @U;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, IsActive, CreatedAt)
                            VALUES (@U, @P, @R, @T, @TargetTechId, @FullName, @Email, @Phone, @IsActive, @CreatedAt);
                        END";

                    using (var cmd = new SqlCommand(upsertUserSql, cloudConn))
                    {
                        cmd.CommandTimeout = 15;
                        cmd.Parameters.AddWithValue("@U", uname);
                        cmd.Parameters.AddWithValue("@P", row["Password"] ?? "demo123");
                        cmd.Parameters.AddWithValue("@R", row["Role"] ?? "Technician");
                        cmd.Parameters.AddWithValue("@T", row["TenantId"] ?? tenant);
                        cmd.Parameters.AddWithValue("@TechId", row["TechnicianId"] != DBNull.Value ? row["TechnicianId"] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FullName", row["FullName"] != DBNull.Value ? row["FullName"] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", row["Email"] != DBNull.Value ? row["Email"] : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Phone", row["ContactNumber"] != DBNull.Value ? row["ContactNumber"] : (object)DBNull.Value);
                        if (isTenantC)
                        {
                            cmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@IsActive", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                        cmd.Parameters.AddWithValue("@CreatedAt", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                        await cmd.ExecuteNonQueryAsync();
                        result.SyncedStaffAccounts++;
                    }
                }

                // 1. Sync Customers (All PendingSync customers, or top 30 if none pending)
                string selectCustSql = isTenantC ? @"
                    IF EXISTS (SELECT 1 FROM Customers WHERE SyncStatus = 'PendingSync')
                        SELECT CustomerId, CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, ClientGeneratedId, CreatedAt, BranchId, BranchName
                        FROM Customers WHERE SyncStatus = 'PendingSync'
                    ELSE
                        SELECT TOP 30 CustomerId, CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, ClientGeneratedId, CreatedAt, BranchId, BranchName
                        FROM Customers ORDER BY CustomerId DESC"
                : @"
                    IF EXISTS (SELECT 1 FROM Customers WHERE SyncStatus = 'PendingSync')
                        SELECT CustomerId, CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, ClientGeneratedId, CreatedAt
                        FROM Customers WHERE SyncStatus = 'PendingSync'
                    ELSE
                        SELECT TOP 30 CustomerId, CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, ClientGeneratedId, CreatedAt
                        FROM Customers ORDER BY CustomerId DESC";

                var custTable = new DataTable();
                using (var cmd = new SqlCommand(selectCustSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        custTable.Load(reader);
                    }
                }

                foreach (DataRow row in custTable.Rows)
                {
                    object clientGuidObj = row["ClientGeneratedId"];
                    Guid clientGuid = clientGuidObj != DBNull.Value ? (Guid)clientGuidObj : Guid.NewGuid();

                    string upsertCustSql = isTenantC ? @"
                        IF EXISTS (SELECT 1 FROM Customers WHERE CustomerCode = @Code)
                        BEGIN
                            UPDATE Customers
                            SET CustomerName = @Name,
                                ContactNumber = @Phone,
                                EmailAddress = @Email,
                                Address = @Address,
                                LoyaltyPoints = @Points,
                                IsActive = @IsActive,
                                Category = @Category,
                                BranchId = @BId,
                                BranchName = @BName,
                                SyncStatus = 'Synced'
                            WHERE CustomerCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, BranchId, BranchName, SyncStatus, ClientGeneratedId, CreatedAt)
                            VALUES (@Code, @Name, @Phone, @Email, @Address, @Points, @IsActive, @Category, @BId, @BName, 'Synced', @ClientGuid, @CreatedAt)
                        END"
                    : @"
                        IF EXISTS (SELECT 1 FROM Customers WHERE CustomerCode = @Code)
                        BEGIN
                            UPDATE Customers
                            SET CustomerName = @Name,
                                ContactNumber = @Phone,
                                EmailAddress = @Email,
                                Address = @Address,
                                LoyaltyPoints = @Points,
                                IsActive = @IsActive,
                                Category = @Category,
                                SyncStatus = 'Synced'
                            WHERE CustomerCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, Category, SyncStatus, ClientGeneratedId, CreatedAt)
                            VALUES (@Code, @Name, @Phone, @Email, @Address, @Points, @IsActive, @Category, 'Synced', @ClientGuid, @CreatedAt)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertCustSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@ClientGuid", clientGuid);
                        cloudCmd.Parameters.AddWithValue("@Code", row["CustomerCode"]);
                        cloudCmd.Parameters.AddWithValue("@Name", row["CustomerName"]);
                        cloudCmd.Parameters.AddWithValue("@Phone", row["ContactNumber"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Email", row["EmailAddress"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Address", row["Address"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Points", row["LoyaltyPoints"] != DBNull.Value ? row["LoyaltyPoints"] : 0);
                        cloudCmd.Parameters.AddWithValue("@IsActive", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                        cloudCmd.Parameters.AddWithValue("@Category", row["Category"] ?? "Standard");
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        cloudCmd.Parameters.AddWithValue("@CreatedAt", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedCustomers++;
                    }
                }

                // Mark local customers as Synced
                const string markCustSynced = "UPDATE Customers SET SyncStatus = 'Synced' WHERE SyncStatus = 'PendingSync'";
                using (var markCmd = new SqlCommand(markCustSynced, localConn))
                {
                    markCmd.CommandTimeout = 15;
                    await markCmd.ExecuteNonQueryAsync();
                }

                // 2. Sync Technicians (All technicians - small table)
                string selectTechSql = isTenantC
                    ? "SELECT FullName, Specialization, ContactNumber, Email, Status, CommissionRate, BranchId, BranchName FROM Technicians"
                    : "SELECT FullName, Specialization, ContactNumber, Email, Status, CommissionRate FROM Technicians";

                var techTable = new DataTable();
                using (var cmd = new SqlCommand(selectTechSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        techTable.Load(reader);
                    }
                }

                foreach (DataRow row in techTable.Rows)
                {
                    string upsertTechSql = isTenantC ? @"
                        IF EXISTS (SELECT 1 FROM Technicians WHERE FullName = @Name AND Specialization = @Spec)
                        BEGIN
                            UPDATE Technicians
                            SET ContactNumber = @Phone, Email = @Email, Status = @Status, CommissionRate = @Rate,
                                BranchId = @BId, BranchName = @BName
                            WHERE FullName = @Name AND Specialization = @Spec
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status, CommissionRate, BranchId, BranchName)
                            VALUES (@Name, @Spec, @Phone, @Email, @Status, @Rate, @BId, @BName)
                        END"
                    : @"
                        IF EXISTS (SELECT 1 FROM Technicians WHERE FullName = @Name AND Specialization = @Spec)
                        BEGIN
                            UPDATE Technicians
                            SET ContactNumber = @Phone, Email = @Email, Status = @Status, CommissionRate = @Rate
                            WHERE FullName = @Name AND Specialization = @Spec
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status, CommissionRate)
                            VALUES (@Name, @Spec, @Phone, @Email, @Status, @Rate)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertTechSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@Name", row["FullName"]);
                        cloudCmd.Parameters.AddWithValue("@Spec", row["Specialization"]);
                        cloudCmd.Parameters.AddWithValue("@Phone", row["ContactNumber"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Email", row["Email"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Status", row["Status"] ?? "Active");
                        cloudCmd.Parameters.AddWithValue("@Rate", row["CommissionRate"] != DBNull.Value ? row["CommissionRate"] : 0.05m);
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedTechnicians++;
                    }
                }

                // 3. Sync Service Appointments (All PendingSync appointments, or top 30 if none pending)
                string selectApptSql = isTenantC ? @"
                    IF EXISTS (SELECT 1 FROM ServiceAppointments WHERE SyncStatus = 'PendingSync')
                        SELECT a.AppointmentId, a.AppointmentCode, a.CustomerId, c.CustomerCode, a.TechnicianId, t.FullName AS TechName,
                               a.ServiceType, a.AppointmentDate, a.Notes, a.Status, a.AirconBrand, a.AirconModel, a.AirconHorsePower, a.AirconType,
                               a.ServiceAddress, a.CreatedAt, a.CancellationCutoffHours, a.CancellationPolicyTerms, a.CancellationDeadline,
                               a.CancelledAt, a.CancellationReason, a.IsLateCancellation, a.ManagerOverrideBy, a.ClientGeneratedId,
                               a.AppliedRewardId, a.LoyaltyRewardName, a.DiscountAmount, a.BranchId, a.BranchName
                        FROM ServiceAppointments a
                        LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        WHERE a.SyncStatus = 'PendingSync'
                    ELSE
                        SELECT TOP 30 a.AppointmentId, a.AppointmentCode, a.CustomerId, c.CustomerCode, a.TechnicianId, t.FullName AS TechName,
                               a.ServiceType, a.AppointmentDate, a.Notes, a.Status, a.AirconBrand, a.AirconModel, a.AirconHorsePower, a.AirconType,
                               a.ServiceAddress, a.CreatedAt, a.CancellationCutoffHours, a.CancellationPolicyTerms, a.CancellationDeadline,
                               a.CancelledAt, a.CancellationReason, a.IsLateCancellation, a.ManagerOverrideBy, a.ClientGeneratedId,
                               a.AppliedRewardId, a.LoyaltyRewardName, a.DiscountAmount, a.BranchId, a.BranchName
                        FROM ServiceAppointments a
                        LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        ORDER BY a.AppointmentId DESC"
                : @"
                    IF EXISTS (SELECT 1 FROM ServiceAppointments WHERE SyncStatus = 'PendingSync')
                        SELECT a.AppointmentId, a.AppointmentCode, a.CustomerId, c.CustomerCode, a.TechnicianId, t.FullName AS TechName,
                               a.ServiceType, a.AppointmentDate, a.Notes, a.Status, a.AirconBrand, a.AirconModel, a.AirconHorsePower, a.AirconType,
                               a.ServiceAddress, a.CreatedAt, a.CancellationCutoffHours, a.CancellationPolicyTerms, a.CancellationDeadline,
                               a.CancelledAt, a.CancellationReason, a.IsLateCancellation, a.ManagerOverrideBy, a.ClientGeneratedId,
                               a.AppliedRewardId, a.LoyaltyRewardName, a.DiscountAmount
                        FROM ServiceAppointments a
                        LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        WHERE a.SyncStatus = 'PendingSync'
                    ELSE
                        SELECT TOP 30 a.AppointmentId, a.AppointmentCode, a.CustomerId, c.CustomerCode, a.TechnicianId, t.FullName AS TechName,
                               a.ServiceType, a.AppointmentDate, a.Notes, a.Status, a.AirconBrand, a.AirconModel, a.AirconHorsePower, a.AirconType,
                               a.ServiceAddress, a.CreatedAt, a.CancellationCutoffHours, a.CancellationPolicyTerms, a.CancellationDeadline,
                               a.CancelledAt, a.CancellationReason, a.IsLateCancellation, a.ManagerOverrideBy, a.ClientGeneratedId,
                               a.AppliedRewardId, a.LoyaltyRewardName, a.DiscountAmount
                        FROM ServiceAppointments a
                        LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        ORDER BY a.AppointmentId DESC";

                var apptTable = new DataTable();
                using (var cmd = new SqlCommand(selectApptSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        apptTable.Load(reader);
                    }
                }

                foreach (DataRow row in apptTable.Rows)
                {
                    object clientGuidObj = row["ClientGeneratedId"];
                    Guid clientGuid = clientGuidObj != DBNull.Value ? (Guid)clientGuidObj : Guid.NewGuid();

                    string upsertApptSql = isTenantC ? @"
                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        DECLARE @CloudTechId INT = (SELECT TOP 1 TechnicianId FROM Technicians WHERE FullName = @TechName AND Specialization = @ServiceType);
                        IF @CloudTechId IS NULL SET @CloudTechId = @LocalTechId;

                        IF EXISTS (SELECT 1 FROM ServiceAppointments WHERE AppointmentCode = @Code)
                        BEGIN
                            UPDATE ServiceAppointments
                            SET CustomerId = @CloudCustId,
                                TechnicianId = @CloudTechId,
                                ServiceType = @ServiceType,
                                AppointmentDate = @AppointmentDate,
                                Notes = @Notes,
                                Status = @Status,
                                AirconBrand = @AirconBrand,
                                AirconModel = @AirconModel,
                                AirconHorsePower = @AirconHP,
                                AirconType = @AirconType,
                                ServiceAddress = @ServiceAddress,
                                CancellationCutoffHours = @Cutoff,
                                CancellationPolicyTerms = @Terms,
                                CancellationDeadline = @Deadline,
                                CancelledAt = @CancelledAt,
                                CancellationReason = @Reason,
                                IsLateCancellation = @IsLate,
                                ManagerOverrideBy = @OverrideBy,
                                AppliedRewardId = @AppliedRewardId,
                                LoyaltyRewardName = @LoyaltyRewardName,
                                DiscountAmount = @DiscountAmount,
                                BranchId = @BId,
                                BranchName = @BName,
                                SyncStatus = 'Synced'
                            WHERE AppointmentCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO ServiceAppointments (AppointmentCode, CustomerId, TechnicianId, ServiceType, AppointmentDate, Notes, Status,
                                AirconBrand, AirconModel, AirconHorsePower, AirconType, ServiceAddress, CreatedAt, CancellationCutoffHours, CancellationPolicyTerms,
                                CancellationDeadline, CancelledAt, CancellationReason, IsLateCancellation, ManagerOverrideBy, SyncStatus, ClientGeneratedId, IsActive,
                                AppliedRewardId, LoyaltyRewardName, DiscountAmount, BranchId, BranchName)
                            VALUES (@Code, @CloudCustId, @CloudTechId, @ServiceType, @AppointmentDate, @Notes, @Status,
                                @AirconBrand, @AirconModel, @AirconHP, @AirconType, @ServiceAddress, @CreatedAt, @Cutoff, @Terms,
                                @Deadline, @CancelledAt, @Reason, @IsLate, @OverrideBy, 'Synced', @ClientGuid, 1,
                                @AppliedRewardId, @LoyaltyRewardName, @DiscountAmount, @BId, @BName)
                        END"
                    : @"
                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        DECLARE @CloudTechId INT = (SELECT TOP 1 TechnicianId FROM Technicians WHERE FullName = @TechName AND Specialization = @ServiceType);
                        IF @CloudTechId IS NULL SET @CloudTechId = @LocalTechId;

                        IF EXISTS (SELECT 1 FROM ServiceAppointments WHERE AppointmentCode = @Code)
                        BEGIN
                            UPDATE ServiceAppointments
                            SET CustomerId = @CloudCustId,
                                TechnicianId = @CloudTechId,
                                ServiceType = @ServiceType,
                                AppointmentDate = @AppointmentDate,
                                Notes = @Notes,
                                Status = @Status,
                                AirconBrand = @AirconBrand,
                                AirconModel = @AirconModel,
                                AirconHorsePower = @AirconHP,
                                AirconType = @AirconType,
                                ServiceAddress = @ServiceAddress,
                                CancellationCutoffHours = @Cutoff,
                                CancellationPolicyTerms = @Terms,
                                CancellationDeadline = @Deadline,
                                CancelledAt = @CancelledAt,
                                CancellationReason = @Reason,
                                IsLateCancellation = @IsLate,
                                ManagerOverrideBy = @OverrideBy,
                                AppliedRewardId = @AppliedRewardId,
                                LoyaltyRewardName = @LoyaltyRewardName,
                                DiscountAmount = @DiscountAmount,
                                SyncStatus = 'Synced'
                            WHERE AppointmentCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO ServiceAppointments (AppointmentCode, CustomerId, TechnicianId, ServiceType, AppointmentDate, Notes, Status,
                                AirconBrand, AirconModel, AirconHorsePower, AirconType, ServiceAddress, CreatedAt, CancellationCutoffHours, CancellationPolicyTerms,
                                CancellationDeadline, CancelledAt, CancellationReason, IsLateCancellation, ManagerOverrideBy, SyncStatus, ClientGeneratedId, IsActive,
                                AppliedRewardId, LoyaltyRewardName, DiscountAmount)
                            VALUES (@Code, @CloudCustId, @CloudTechId, @ServiceType, @AppointmentDate, @Notes, @Status,
                                @AirconBrand, @AirconModel, @AirconHP, @AirconType, @ServiceAddress, @CreatedAt, @Cutoff, @Terms,
                                @Deadline, @CancelledAt, @Reason, @IsLate, @OverrideBy, 'Synced', @ClientGuid, 1,
                                @AppliedRewardId, @LoyaltyRewardName, @DiscountAmount)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertApptSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@Code", row["AppointmentCode"]);
                        cloudCmd.Parameters.AddWithValue("@CustCode", row["CustomerCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalCustId", row["CustomerId"]);
                        cloudCmd.Parameters.AddWithValue("@TechName", row["TechName"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalTechId", row["TechnicianId"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@ServiceType", row["ServiceType"]);
                        cloudCmd.Parameters.AddWithValue("@AppointmentDate", row["AppointmentDate"]);
                        cloudCmd.Parameters.AddWithValue("@Notes", row["Notes"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Status", row["Status"]);
                        cloudCmd.Parameters.AddWithValue("@AirconBrand", row["AirconBrand"] ?? "Carrier");
                        cloudCmd.Parameters.AddWithValue("@AirconModel", row["AirconModel"] ?? "Inverter Split");
                        cloudCmd.Parameters.AddWithValue("@AirconHP", row["AirconHorsePower"] ?? "1.5 HP");
                        cloudCmd.Parameters.AddWithValue("@AirconType", row["AirconType"] ?? "Split");
                        cloudCmd.Parameters.AddWithValue("@ServiceAddress", row["ServiceAddress"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@CreatedAt", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                        cloudCmd.Parameters.AddWithValue("@Cutoff", row["CancellationCutoffHours"] != DBNull.Value ? row["CancellationCutoffHours"] : 24);
                        cloudCmd.Parameters.AddWithValue("@Terms", row["CancellationPolicyTerms"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Deadline", row["CancellationDeadline"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@CancelledAt", row["CancelledAt"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Reason", row["CancellationReason"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@IsLate", row["IsLateCancellation"] != DBNull.Value ? row["IsLateCancellation"] : false);
                        cloudCmd.Parameters.AddWithValue("@OverrideBy", row["ManagerOverrideBy"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@ClientGuid", clientGuid);
                        cloudCmd.Parameters.AddWithValue("@AppliedRewardId", row["AppliedRewardId"] != DBNull.Value ? row["AppliedRewardId"] : (object)DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LoyaltyRewardName", row["LoyaltyRewardName"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@DiscountAmount", row["DiscountAmount"] != DBNull.Value ? row["DiscountAmount"] : 0m);
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedAppointments++;
                    }
                }

                // Mark local appointments as Synced
                const string markApptSynced = "UPDATE ServiceAppointments SET SyncStatus = 'Synced' WHERE SyncStatus = 'PendingSync'";
                using (var markCmd = new SqlCommand(markApptSynced, localConn))
                {
                    markCmd.CommandTimeout = 15;
                    await markCmd.ExecuteNonQueryAsync();
                }

                // 4. Sync Invoices (Top 30 recent)
                string selectInvSql = isTenantC ? @"
                    SELECT TOP 30 i.AppointmentId, a.AppointmentCode, i.CustomerId, c.CustomerCode, i.ServiceAmount, i.DiscountAmount, i.Tax, i.TotalAmount, i.PaymentMethod, i.PaymentStatus, i.IssuedDate,
                           ISNULL(i.LoyaltyRewardName, ISNULL(a.LoyaltyRewardName, 'None')) AS LoyaltyRewardName, i.BranchId, i.BranchName
                    FROM Invoices i
                    LEFT JOIN ServiceAppointments a ON i.AppointmentId = a.AppointmentId
                    LEFT JOIN Customers c ON i.CustomerId = c.CustomerId
                    ORDER BY i.InvoiceId DESC"
                : @"
                    SELECT TOP 30 i.AppointmentId, a.AppointmentCode, i.CustomerId, c.CustomerCode, i.ServiceAmount, i.DiscountAmount, i.Tax, i.TotalAmount, i.PaymentMethod, i.PaymentStatus, i.IssuedDate,
                           ISNULL(i.LoyaltyRewardName, ISNULL(a.LoyaltyRewardName, 'None')) AS LoyaltyRewardName
                    FROM Invoices i
                    LEFT JOIN ServiceAppointments a ON i.AppointmentId = a.AppointmentId
                    LEFT JOIN Customers c ON i.CustomerId = c.CustomerId
                    ORDER BY i.InvoiceId DESC";

                var invTable = new DataTable();
                using (var cmd = new SqlCommand(selectInvSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        invTable.Load(reader);
                    }
                }

                foreach (DataRow row in invTable.Rows)
                {
                    string upsertInvSql = isTenantC ? @"
                        DECLARE @CloudAptId INT = (SELECT TOP 1 AppointmentId FROM ServiceAppointments WHERE AppointmentCode = @AptCode);
                        IF @CloudAptId IS NULL SET @CloudAptId = @LocalAptId;

                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        IF EXISTS (SELECT 1 FROM Invoices WHERE AppointmentId = @CloudAptId)
                        BEGIN
                            UPDATE Invoices
                            SET CustomerId = @CloudCustId, ServiceAmount = @ServAmt, DiscountAmount = @DiscAmt, Tax = @Tax, TotalAmount = @TotalAmt,
                                PaymentMethod = @Method, PaymentStatus = @Status, IssuedDate = @IssuedDate, LoyaltyRewardName = @RewardName,
                                BranchId = @BId, BranchName = @BName
                            WHERE AppointmentId = @CloudAptId
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Invoices (AppointmentId, CustomerId, ServiceAmount, DiscountAmount, Tax, TotalAmount, PaymentMethod, PaymentStatus, IssuedDate, LoyaltyRewardName, BranchId, BranchName)
                            VALUES (@CloudAptId, @CloudCustId, @ServAmt, @DiscAmt, @Tax, @TotalAmt, @Method, @Status, @IssuedDate, @RewardName, @BId, @BName)
                        END"
                    : @"
                        DECLARE @CloudAptId INT = (SELECT TOP 1 AppointmentId FROM ServiceAppointments WHERE AppointmentCode = @AptCode);
                        IF @CloudAptId IS NULL SET @CloudAptId = @LocalAptId;

                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        IF EXISTS (SELECT 1 FROM Invoices WHERE AppointmentId = @CloudAptId)
                        BEGIN
                            UPDATE Invoices
                            SET CustomerId = @CloudCustId, ServiceAmount = @ServAmt, DiscountAmount = @DiscAmt, Tax = @Tax, TotalAmount = @TotalAmt,
                                PaymentMethod = @Method, PaymentStatus = @Status, IssuedDate = @IssuedDate, LoyaltyRewardName = @RewardName
                            WHERE AppointmentId = @CloudAptId
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Invoices (AppointmentId, CustomerId, ServiceAmount, DiscountAmount, Tax, TotalAmount, PaymentMethod, PaymentStatus, IssuedDate, LoyaltyRewardName)
                            VALUES (@CloudAptId, @CloudCustId, @ServAmt, @DiscAmt, @Tax, @TotalAmt, @Method, @Status, @IssuedDate, @RewardName)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertInvSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@AptCode", row["AppointmentCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalAptId", row["AppointmentId"] != DBNull.Value ? row["AppointmentId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@CustCode", row["CustomerCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalCustId", row["CustomerId"] != DBNull.Value ? row["CustomerId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@ServAmt", row["ServiceAmount"] != DBNull.Value ? row["ServiceAmount"] : 0m);
                        cloudCmd.Parameters.AddWithValue("@DiscAmt", row["DiscountAmount"] != DBNull.Value ? row["DiscountAmount"] : 0m);
                        cloudCmd.Parameters.AddWithValue("@Tax", row["Tax"] != DBNull.Value ? row["Tax"] : 0m);
                        cloudCmd.Parameters.AddWithValue("@TotalAmt", row["TotalAmount"] != DBNull.Value ? row["TotalAmount"] : 0m);
                        cloudCmd.Parameters.AddWithValue("@Method", row["PaymentMethod"] ?? "Cash");
                        cloudCmd.Parameters.AddWithValue("@Status", row["PaymentStatus"] ?? "Paid");
                        cloudCmd.Parameters.AddWithValue("@IssuedDate", row["IssuedDate"] != DBNull.Value ? row["IssuedDate"] : DateTime.Now);
                        cloudCmd.Parameters.AddWithValue("@RewardName", row["LoyaltyRewardName"] ?? DBNull.Value);
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedInvoices++;
                    }
                }

                // 5. Sync Inventory Parts (All parts - small table)
                string selectPartsSql = isTenantC
                    ? @"IF OBJECT_ID('InventoryParts', 'U') IS NOT NULL
                        SELECT PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, CreatedAt, BranchId, BranchName FROM InventoryParts"
                    : @"IF OBJECT_ID('InventoryParts', 'U') IS NOT NULL
                        SELECT PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, CreatedAt FROM InventoryParts";

                var partsTable = new DataTable();
                using (var cmd = new SqlCommand(selectPartsSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        partsTable.Load(reader);
                    }
                }

                if (partsTable.Rows.Count > 0)
                {
                    const string ensurePartsSql = @"
                        IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'InventoryParts' AND COLUMN_NAME = 'CreatedAt')
                            ALTER TABLE InventoryParts ADD CreatedAt DATETIME NOT NULL DEFAULT GETDATE();";
                    using (var cmd = new SqlCommand(ensurePartsSql, cloudConn))
                    {
                        cmd.CommandTimeout = 15;
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                foreach (DataRow row in partsTable.Rows)
                {
                    string upsertPartSql = isTenantC ? @"
                        IF EXISTS (SELECT 1 FROM InventoryParts WHERE PartCode = @Code)
                        BEGIN
                            UPDATE InventoryParts
                            SET PartName = @Name, Category = @Category, UnitPrice = @Price, StockQuantity = @Qty,
                                ReorderPoint = @Reorder, IsActive = @Active,
                                BranchId = @BId, BranchName = @BName
                            WHERE PartCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO InventoryParts (PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, CreatedAt, BranchId, BranchName)
                            VALUES (@Code, @Name, @Category, @Price, @Qty, @Reorder, @Active, @CreatedAt, @BId, @BName)
                        END"
                    : @"
                        IF EXISTS (SELECT 1 FROM InventoryParts WHERE PartCode = @Code)
                        BEGIN
                            UPDATE InventoryParts
                            SET PartName = @Name, Category = @Category, UnitPrice = @Price, StockQuantity = @Qty,
                                ReorderPoint = @Reorder, IsActive = @Active
                            WHERE PartCode = @Code
                        END
                        ELSE
                        BEGIN
                            INSERT INTO InventoryParts (PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, CreatedAt)
                            VALUES (@Code, @Name, @Category, @Price, @Qty, @Reorder, @Active, @CreatedAt)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertPartSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@Code", row["PartCode"]);
                        cloudCmd.Parameters.AddWithValue("@Name", row["PartName"]);
                        cloudCmd.Parameters.AddWithValue("@Category", row["Category"] ?? "General");
                        cloudCmd.Parameters.AddWithValue("@Price", row["UnitPrice"] != DBNull.Value ? row["UnitPrice"] : 0m);
                        cloudCmd.Parameters.AddWithValue("@Qty", row["StockQuantity"] != DBNull.Value ? row["StockQuantity"] : 0);
                        cloudCmd.Parameters.AddWithValue("@Reorder", row["ReorderPoint"] != DBNull.Value ? row["ReorderPoint"] : 10);
                        cloudCmd.Parameters.AddWithValue("@Active", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                        cloudCmd.Parameters.AddWithValue("@CreatedAt", row["CreatedAt"] != DBNull.Value ? row["CreatedAt"] : DateTime.Now);
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedInventoryParts++;
                    }
                }

                // 6. Sync Customer Feedback (Top 30 recent)
                string selectFeedbackSql = isTenantC ? @"
                    IF OBJECT_ID('CustomerFeedback', 'U') IS NOT NULL
                        SELECT TOP 30 f.FeedbackId, f.CustomerId, c.CustomerCode, f.AppointmentId, a.AppointmentCode, f.Rating, f.Comments, f.RecordedDate, f.BranchId, f.BranchName
                        FROM CustomerFeedback f
                        LEFT JOIN Customers c ON f.CustomerId = c.CustomerId
                        LEFT JOIN ServiceAppointments a ON f.AppointmentId = a.AppointmentId
                        ORDER BY f.FeedbackId DESC"
                : @"
                    IF OBJECT_ID('CustomerFeedback', 'U') IS NOT NULL
                        SELECT TOP 30 f.FeedbackId, f.CustomerId, c.CustomerCode, f.AppointmentId, a.AppointmentCode, f.Rating, f.Comments, f.RecordedDate
                        FROM CustomerFeedback f
                        LEFT JOIN Customers c ON f.CustomerId = c.CustomerId
                        LEFT JOIN ServiceAppointments a ON f.AppointmentId = a.AppointmentId
                        ORDER BY f.FeedbackId DESC";

                var feedTable = new DataTable();
                using (var cmd = new SqlCommand(selectFeedbackSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        feedTable.Load(reader);
                    }
                }

                foreach (DataRow row in feedTable.Rows)
                {
                    string upsertFeedSql = isTenantC ? @"
                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        DECLARE @CloudAptId INT = (SELECT TOP 1 AppointmentId FROM ServiceAppointments WHERE AppointmentCode = @AptCode);
                        IF @CloudAptId IS NULL SET @CloudAptId = @LocalAptId;

                        IF EXISTS (SELECT 1 FROM CustomerFeedback WHERE AppointmentId = @CloudAptId AND CustomerId = @CloudCustId)
                        BEGIN
                            UPDATE CustomerFeedback
                            SET Rating = @Rating, Comments = @Comments, RecordedDate = @RecordedDate,
                                BranchId = @BId, BranchName = @BName
                            WHERE AppointmentId = @CloudAptId AND CustomerId = @CloudCustId
                        END
                        ELSE
                        BEGIN
                            INSERT INTO CustomerFeedback (CustomerId, AppointmentId, Rating, Comments, RecordedDate, BranchId, BranchName)
                            VALUES (@CloudCustId, @CloudAptId, @Rating, @Comments, @RecordedDate, @BId, @BName)
                        END"
                    : @"
                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        DECLARE @CloudAptId INT = (SELECT TOP 1 AppointmentId FROM ServiceAppointments WHERE AppointmentCode = @AptCode);
                        IF @CloudAptId IS NULL SET @CloudAptId = @LocalAptId;

                        IF EXISTS (SELECT 1 FROM CustomerFeedback WHERE AppointmentId = @CloudAptId AND CustomerId = @CloudCustId)
                        BEGIN
                            UPDATE CustomerFeedback
                            SET Rating = @Rating, Comments = @Comments, RecordedDate = @RecordedDate
                            WHERE AppointmentId = @CloudAptId AND CustomerId = @CloudCustId
                        END
                        ELSE
                        BEGIN
                            INSERT INTO CustomerFeedback (CustomerId, AppointmentId, Rating, Comments, RecordedDate)
                            VALUES (@CloudCustId, @CloudAptId, @Rating, @Comments, @RecordedDate)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertFeedSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@CustCode", row["CustomerCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalCustId", row["CustomerId"] != DBNull.Value ? row["CustomerId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@AptCode", row["AppointmentCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalAptId", row["AppointmentId"] != DBNull.Value ? row["AppointmentId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@Rating", row["Rating"] != DBNull.Value ? row["Rating"] : 5);
                        cloudCmd.Parameters.AddWithValue("@Comments", row["Comments"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@RecordedDate", row["RecordedDate"] != DBNull.Value ? row["RecordedDate"] : DateTime.Now);
                        if (isTenantC)
                        {
                            cloudCmd.Parameters.AddWithValue("@BId", row["BranchId"] != DBNull.Value ? row["BranchId"] : (object)DBNull.Value);
                            cloudCmd.Parameters.AddWithValue("@BName", row["BranchName"] ?? DBNull.Value);
                        }
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedFeedback++;
                    }
                }

                // 7. Sync Customer Notifications (Top 30 recent)
                const string selectNotifSql = @"
                    IF OBJECT_ID('CustomerNotifications', 'U') IS NOT NULL
                        SELECT TOP 30 n.NotificationId, n.AppointmentId, a.AppointmentCode, n.CustomerId, c.CustomerCode, n.Channel, n.Message, n.SentAt, n.Status
                        FROM CustomerNotifications n
                        LEFT JOIN ServiceAppointments a ON n.AppointmentId = a.AppointmentId
                        LEFT JOIN Customers c ON n.CustomerId = c.CustomerId
                        ORDER BY n.NotificationId DESC";

                var notifTable = new DataTable();
                using (var cmd = new SqlCommand(selectNotifSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        notifTable.Load(reader);
                    }
                }

                foreach (DataRow row in notifTable.Rows)
                {
                    const string upsertNotifSql = @"
                        DECLARE @CloudAptId INT = (SELECT TOP 1 AppointmentId FROM ServiceAppointments WHERE AppointmentCode = @AptCode);
                        IF @CloudAptId IS NULL SET @CloudAptId = @LocalAptId;

                        DECLARE @CloudCustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE CustomerCode = @CustCode);
                        IF @CloudCustId IS NULL SET @CloudCustId = @LocalCustId;

                        IF NOT EXISTS (SELECT 1 FROM CustomerNotifications WHERE AppointmentId = @CloudAptId AND SentAt = @SentAt)
                        BEGIN
                            INSERT INTO CustomerNotifications (AppointmentId, CustomerId, Channel, Message, SentAt, Status)
                            VALUES (@CloudAptId, @CloudCustId, @Channel, @Message, @SentAt, @Status)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertNotifSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@AptCode", row["AppointmentCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalAptId", row["AppointmentId"] != DBNull.Value ? row["AppointmentId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@CustCode", row["CustomerCode"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@LocalCustId", row["CustomerId"] != DBNull.Value ? row["CustomerId"] : 1);
                        cloudCmd.Parameters.AddWithValue("@Channel", row["Channel"] ?? "SMS");
                        cloudCmd.Parameters.AddWithValue("@Message", row["Message"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@SentAt", row["SentAt"] != DBNull.Value ? row["SentAt"] : DateTime.Now);
                        cloudCmd.Parameters.AddWithValue("@Status", row["Status"] ?? "Sent");
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedNotifications++;
                    }
                }

                // 8. Sync Loyalty Rewards (Top 30 recent)
                const string selectRewardsSql = @"
                    IF OBJECT_ID('LoyaltyRewards', 'U') IS NOT NULL
                        SELECT TOP 30 RewardName, PointsRequired, DiscountDescription, IsActive FROM LoyaltyRewards ORDER BY RewardId DESC";
                var rewardsTable = new DataTable();
                using (var cmd = new SqlCommand(selectRewardsSql, localConn))
                {
                    cmd.CommandTimeout = 15;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        rewardsTable.Load(reader);
                    }
                }

                foreach (DataRow row in rewardsTable.Rows)
                {
                    const string upsertRewardSql = @"
                        IF EXISTS (SELECT 1 FROM LoyaltyRewards WHERE RewardName = @Name)
                        BEGIN
                            UPDATE LoyaltyRewards
                            SET PointsRequired = @Points, DiscountDescription = @Desc, IsActive = @Active
                            WHERE RewardName = @Name
                        END
                        ELSE
                        BEGIN
                            INSERT INTO LoyaltyRewards (RewardName, PointsRequired, DiscountDescription, IsActive)
                            VALUES (@Name, @Points, @Desc, @Active)
                        END";

                    using (var cloudCmd = new SqlCommand(upsertRewardSql, cloudConn))
                    {
                        cloudCmd.CommandTimeout = 15;
                        cloudCmd.Parameters.AddWithValue("@Name", row["RewardName"]);
                        cloudCmd.Parameters.AddWithValue("@Points", row["PointsRequired"] != DBNull.Value ? row["PointsRequired"] : 100);
                        cloudCmd.Parameters.AddWithValue("@Desc", row["DiscountDescription"] ?? DBNull.Value);
                        cloudCmd.Parameters.AddWithValue("@Active", row["IsActive"] != DBNull.Value ? row["IsActive"] : true);
                        await cloudCmd.ExecuteNonQueryAsync();
                        result.SyncedLoyaltyRewards++;
                    }
                }
            }
        }
    }
}
