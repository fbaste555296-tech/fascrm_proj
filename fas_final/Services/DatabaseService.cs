using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using fas_final.Models;

namespace fas_final.Services
{
    public class DatabaseService
    {
        private readonly string connectionString;

        public DatabaseService(string connString = null)
        {
            this.connectionString = string.IsNullOrWhiteSpace(connString)
                ? SessionContext.GetConnectionStringForCurrentTenant()
                : connString;
        }

        public string ConnectionString => connectionString;

        public async Task<DataTable> ExecuteQueryAsync(string query, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;
                    cmd.CommandTimeout = 60;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.CommandTimeout = 60;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.CommandTimeout = 60;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return await cmd.ExecuteScalarAsync();
                }
            }
        }

        // ==========================================
        // Multi-Branch Helpers & CRUD (Tenant C Only)
        // ==========================================
        public static bool IsTenantC()
        {
            var acc = SessionContext.CurrentAccount;
            return acc != null && string.Equals(acc.TenantName, "TenantC", StringComparison.OrdinalIgnoreCase);
        }

        public static int? GetEffectiveBranchFilter(int? explicitBranchId = null)
        {
            if (!IsTenantC()) return null;
            if (explicitBranchId.HasValue) return explicitBranchId.Value;
            var acc = SessionContext.CurrentAccount;
            if (acc == null) return null;
            if (string.Equals(acc.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return SessionContext.SelectedActiveBranchId;
            }
            if (string.Equals(acc.Role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return acc.BranchId;
        }

        public static Tuple<int?, string> GetEffectiveBranchForInsert(int? explicitBranchId = null, string explicitBranchName = null)
        {
            if (!IsTenantC()) return Tuple.Create<int?, string>(null, null);

            if (explicitBranchId.HasValue)
                return Tuple.Create(explicitBranchId, explicitBranchName ?? ("Branch #" + explicitBranchId.Value));

            var acc = SessionContext.CurrentAccount;
            if (acc == null) return Tuple.Create<int?, string>(null, null);

            if (acc.BranchId.HasValue)
                return Tuple.Create(acc.BranchId, acc.BranchName ?? "Davao Main Branch");

            if (SessionContext.SelectedActiveBranchId.HasValue)
                return Tuple.Create(SessionContext.SelectedActiveBranchId, SessionContext.SelectedActiveBranchName ?? "Davao Main Branch");

            return Tuple.Create<int?, string>(1, "Davao Main Branch");
        }

        public async Task<DataTable> GetBranchesAsync()
        {
            if (!IsTenantC())
            {
                var dt = new DataTable();
                dt.Columns.Add("BranchId", typeof(int));
                dt.Columns.Add("BranchCode", typeof(string));
                dt.Columns.Add("BranchName", typeof(string));
                dt.Columns.Add("Address", typeof(string));
                dt.Columns.Add("ContactNumber", typeof(string));
                dt.Columns.Add("IsActive", typeof(bool));
                dt.Columns.Add("StaffCount", typeof(int));
                dt.Columns.Add("CreatedAt", typeof(DateTime));
                return dt;
            }

            const string sql = @"
                SELECT 
                    b.BranchId,
                    b.BranchCode,
                    b.BranchName,
                    b.Address,
                    b.ContactNumber,
                    b.IsActive,
                    (SELECT COUNT(*) FROM Users u WHERE u.BranchId = b.BranchId) AS StaffCount,
                    b.CreatedAt
                FROM Branches b
                ORDER BY b.BranchId ASC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task<int> SaveBranchAsync(int? branchId, string branchCode, string branchName, string address, string contactNumber, bool isActive)
        {
            if (branchId.HasValue && branchId.Value > 0)
            {
                const string sql = @"
                    UPDATE Branches
                    SET BranchCode = @Code,
                        BranchName = @Name,
                        Address = @Address,
                        ContactNumber = @Phone,
                        IsActive = @IsActive
                    WHERE BranchId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", branchId.Value),
                    new SqlParameter("@Code", branchCode.Trim()),
                    new SqlParameter("@Name", branchName.Trim()),
                    new SqlParameter("@Address", (object)address ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                    new SqlParameter("@IsActive", isActive));
                return branchId.Value;
            }
            else
            {
                const string sql = @"
                    INSERT INTO Branches (BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt)
                    VALUES (@Code, @Name, @Address, @Phone, @IsActive, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                var res = await ExecuteScalarAsync(sql,
                    new SqlParameter("@Code", branchCode.Trim()),
                    new SqlParameter("@Name", branchName.Trim()),
                    new SqlParameter("@Address", (object)address ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                    new SqlParameter("@IsActive", isActive));
                return Convert.ToInt32(res);
            }
        }

        public async Task DeleteBranchAsync(int branchId)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM ServiceAppointments WHERE BranchId = @Id) OR
                   EXISTS (SELECT 1 FROM Users WHERE BranchId = @Id)
                BEGIN
                    UPDATE Branches SET IsActive = 0 WHERE BranchId = @Id;
                END
                ELSE
                BEGIN
                    DELETE FROM Branches WHERE BranchId = @Id;
                END";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", branchId));
        }

        public async Task GenerateStarterBranchDataAsync(int branchId, string branchCode, string branchName)
        {
            // 1. Add 5 Starter Customers
            string[] names = new[] { "Michael Tan", "Maria Kristina Santos", "Robert Lim", "Angela Mae Garcia", "Kenneth Dizon" };
            for (int i = 0; i < names.Length; i++)
            {
                string custCode = "CUST-" + branchCode + "-" + (101 + i);
                string phone = "0917" + (8000000 + (branchId * 10000) + i);
                string email = names[i].ToLower().Replace(" ", ".") + "@example.com";
                string addr = branchName + " Area, Davao City";
                int points = 250 * (i + 1);

                const string custSql = @"
                    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerCode = @Code)
                    BEGIN
                        INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive, BranchId, BranchName, Category, CreatedAt)
                        VALUES (@Code, @Name, @Phone, @Email, @Addr, @Points, 1, @BId, @BName, 'Standard', GETDATE());
                    END";
                await ExecuteNonQueryAsync(custSql,
                    new SqlParameter("@Code", custCode),
                    new SqlParameter("@Name", names[i]),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Addr", addr),
                    new SqlParameter("@Points", points),
                    new SqlParameter("@BId", branchId),
                    new SqlParameter("@BName", branchName));
            }

            // 2. Add 5 Starter Inventory Parts
            var parts = new[]
            {
                new { Code = "SKU-" + branchCode + "-01", Name = "Split Aircon Filter Mesh", Cat = "Filter", Price = 350.00m, Qty = 30, Reorder = 10 },
                new { Code = "SKU-" + branchCode + "-02", Name = "R410A Refrigerant Tank 11.3kg", Cat = "Refrigerant", Price = 4200.00m, Qty = 8, Reorder = 3 },
                new { Code = "SKU-" + branchCode + "-03", Name = "Dual Run Capacitor 35+5 uF", Cat = "Electrical", Price = 480.00m, Qty = 20, Reorder = 5 },
                new { Code = "SKU-" + branchCode + "-04", Name = "Universal Aircon Remote Control", Cat = "Accessories", Price = 450.00m, Qty = 25, Reorder = 5 },
                new { Code = "SKU-" + branchCode + "-05", Name = "Blower Fan Motor 30W", Cat = "Motors", Price = 1850.00m, Qty = 12, Reorder = 4 }
            };

            foreach (var p in parts)
            {
                const string partSql = @"
                    IF NOT EXISTS (SELECT 1 FROM InventoryParts WHERE PartCode = @Code)
                    BEGIN
                        INSERT INTO InventoryParts (PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, BranchId, BranchName, CreatedAt)
                        VALUES (@Code, @Name, @Cat, @Price, @Qty, @Reorder, 1, @BId, @BName, GETDATE());
                    END";
                await ExecuteNonQueryAsync(partSql,
                    new SqlParameter("@Code", p.Code),
                    new SqlParameter("@Name", p.Name),
                    new SqlParameter("@Cat", p.Cat),
                    new SqlParameter("@Price", p.Price),
                    new SqlParameter("@Qty", p.Qty),
                    new SqlParameter("@Reorder", p.Reorder),
                    new SqlParameter("@BId", branchId),
                    new SqlParameter("@BName", branchName));
            }

            // 3. Add 3 Sample Service Appointments and Jobs
            var sampleAppts = new[]
            {
                new { Type = "Installation", Sched = DateTime.Today.AddDays(1).AddHours(9), Status = "Pending", Notes = "New inverter aircon installation" },
                new { Type = "Maintenance", Sched = DateTime.Today.AddDays(2).AddHours(14), Status = "Confirmed", Notes = "Routine deep cleaning and coil flush" },
                new { Type = "Repair", Sched = DateTime.Today.AddDays(-1).AddHours(11), Status = "Completed", Notes = "Compressor starter capacitor replacement" }
            };

            for (int i = 0; i < sampleAppts.Length; i++)
            {
                var a = sampleAppts[i];
                string aptCode = "APT-" + branchCode + "-" + (2001 + i);
                string jobCode = "JOB-" + branchCode + "-" + (2001 + i);

                const string insertAptSql = @"
                    IF NOT EXISTS (SELECT 1 FROM ServiceAppointments WHERE AppointmentCode = @AptCode)
                    BEGIN
                        DECLARE @CustId INT = (SELECT TOP 1 CustomerId FROM Customers WHERE BranchId = @BId ORDER BY CustomerId ASC);
                        DECLARE @TechId INT = (SELECT TOP 1 TechnicianId FROM Technicians WHERE BranchId = @BId ORDER BY TechnicianId ASC);

                        INSERT INTO ServiceAppointments (AppointmentCode, CustomerId, TechnicianId, ServiceType, AppointmentDate, Status, Notes, AirconBrand, AirconModel, AirconHorsePower, AirconType, BranchId, BranchName, IsActive, CreatedAt)
                        VALUES (@AptCode, @CustId, @TechId, @ServiceType, @Sched, @Status, @Notes, 'Carrier', 'Inverter Split', '1.5 HP', 'Wall Mounted', @BId, @BName, 1, GETDATE());

                        DECLARE @NewAptId INT = SCOPE_IDENTITY();

                        INSERT INTO ServiceJobs (JobCode, AppointmentId, TechnicianId, JobStatus, Priority, LaborCost, CommissionAmount, Remarks, BranchId, BranchName, IsActive, CreatedAt)
                        VALUES (@JobCode, @NewAptId, @TechId, @Status, 'Normal', 2500.00, 125.00, @Notes, @BId, @BName, 1, GETDATE());
                    END";

                await ExecuteNonQueryAsync(insertAptSql,
                    new SqlParameter("@AptCode", aptCode),
                    new SqlParameter("@JobCode", jobCode),
                    new SqlParameter("@ServiceType", a.Type),
                    new SqlParameter("@Sched", a.Sched),
                    new SqlParameter("@Status", a.Status),
                    new SqlParameter("@Notes", a.Notes),
                    new SqlParameter("@BId", branchId),
                    new SqlParameter("@BName", branchName));
            }
        }

        public static async Task EnsureTenantCBranchSeedingAsync()
        {
            try
            {
                string connStr = SessionContext.GetConnectionString("TenantC");
                using (var conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    const string createBranchesSql = @"
                        IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Branches')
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
                        END";
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = createBranchesSql;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string[] tables = new[] { "Users", "Technicians", "Customers", "CustomerInquiries", "ServiceAppointments", "ServiceJobs", "Invoices", "CustomerFeedback", "InventoryParts" };
                    foreach (var tbl in tables)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = string.Format(@"
                                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = 'BranchId')
                                    ALTER TABLE [{0}] ADD BranchId INT NULL;
                                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = 'BranchName')
                                    ALTER TABLE [{0}] ADD BranchName NVARCHAR(150) NULL;", tbl);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }

                    const string seedBranchesSql = @"
                        IF NOT EXISTS (SELECT 1 FROM Branches WHERE BranchCode = 'BR-01')
                            INSERT INTO Branches (BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt)
                            VALUES ('BR-01', 'Davao Main Branch', 'Poblacion District, Davao City', '082-221-1001', 1, GETDATE());
                        ELSE
                            UPDATE Branches SET BranchName = 'Davao Main Branch', Address = 'Poblacion District, Davao City', ContactNumber = '082-221-1001', IsActive = 1 WHERE BranchCode = 'BR-01';

                        IF NOT EXISTS (SELECT 1 FROM Branches WHERE BranchCode = 'BR-02')
                            INSERT INTO Branches (BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt)
                            VALUES ('BR-02', 'Toril Branch', 'Toril District, Davao City', '082-291-2002', 1, GETDATE());
                        ELSE
                            UPDATE Branches SET BranchName = 'Toril Branch', Address = 'Toril District, Davao City', ContactNumber = '082-291-2002', IsActive = 1 WHERE BranchCode = 'BR-02';

                        IF NOT EXISTS (SELECT 1 FROM Branches WHERE BranchCode = 'BR-03')
                            INSERT INTO Branches (BranchCode, BranchName, Address, ContactNumber, IsActive, CreatedAt)
                            VALUES ('BR-03', 'Buhangin Branch', 'Buhangin District, Davao City', '082-241-3003', 1, GETDATE());
                        ELSE
                            UPDATE Branches SET BranchName = 'Buhangin Branch', Address = 'Buhangin District, Davao City', ContactNumber = '082-241-3003', IsActive = 1 WHERE BranchCode = 'BR-03';";
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = seedBranchesSql;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    const string backfillJobBranchesSql = @"
                        IF COL_LENGTH('ServiceJobs', 'BranchId') IS NOT NULL AND COL_LENGTH('ServiceAppointments', 'BranchId') IS NOT NULL
                        BEGIN
                            UPDATE j
                            SET j.BranchId = ISNULL(a.BranchId, 1),
                                j.BranchName = ISNULL(a.BranchName, 'Davao Main Branch')
                            FROM ServiceJobs j
                            INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                            WHERE j.BranchId IS NULL;
                        END";
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = backfillJobBranchesSql;
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EnsureTenantCBranchSeedingAsync error: " + ex.Message);
            }
        }

        // ==========================================
        // Customers CRUD
        // ==========================================
        public async Task<DataTable> GetCustomersAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sql = @"
                    SELECT 
                        CustomerId,
                        CustomerCode,
                        CustomerName,
                        CustomerName AS FullName,
                        EmailAddress,
                        EmailAddress AS Email,
                        ContactNumber,
                        ContactNumber AS Phone,
                        Address,
                        LoyaltyPoints,
                        IsActive,
                        CreatedAt
                    FROM Customers
                    ORDER BY CustomerId DESC";
                return await ExecuteQueryAsync(sql);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sqlC = @"
                SELECT 
                    CustomerId,
                    CustomerCode,
                    CustomerName,
                    CustomerName AS FullName,
                    EmailAddress,
                    EmailAddress AS Email,
                    ContactNumber,
                    ContactNumber AS Phone,
                    Address,
                    LoyaltyPoints,
                    IsActive,
                    BranchId,
                    BranchName,
                    CreatedAt
                FROM Customers "
                + (filterBranch.HasValue ? "WHERE BranchId = @BId " : "")
                + "ORDER BY CustomerId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sqlC);
        }

        public async Task SaveCustomerAsync(int? id, string fullName, string email, string phone, string address, int points, bool isActive, int? branchId = null, string branchName = null)
        {
            if (!IsTenantC())
            {
                if (id.HasValue && id.Value > 0)
                {
                    const string sql = @"
                        UPDATE Customers
                        SET CustomerName = @FullName,
                            EmailAddress = @Email,
                            ContactNumber = @Phone,
                            Address = @Address,
                            LoyaltyPoints = @Points,
                            IsActive = @IsActive
                        WHERE CustomerId = @Id";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Id", id.Value),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                        new SqlParameter("@Address", (object)address ?? DBNull.Value),
                        new SqlParameter("@Points", points),
                        new SqlParameter("@IsActive", isActive));
                }
                else
                {
                    string code = "C-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
                    const string sql = @"
                        INSERT INTO Customers (CustomerCode, CustomerName, EmailAddress, ContactNumber, Address, LoyaltyPoints, IsActive, CreatedAt)
                        VALUES (@Code, @FullName, @Email, @Phone, @Address, @Points, @IsActive, GETDATE())";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Code", code),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                        new SqlParameter("@Address", (object)address ?? DBNull.Value),
                        new SqlParameter("@Points", points),
                        new SqlParameter("@IsActive", isActive));
                }
                return;
            }

            var branchInfo = GetEffectiveBranchForInsert(branchId, branchName);
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE Customers
                    SET CustomerName = @FullName,
                        EmailAddress = @Email,
                        ContactNumber = @Phone,
                        Address = @Address,
                        LoyaltyPoints = @Points,
                        IsActive = @IsActive,
                        BranchId = ISNULL(BranchId, @BId),
                        BranchName = ISNULL(BranchName, @BName)
                    WHERE CustomerId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                    new SqlParameter("@Email", (object)email ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                    new SqlParameter("@Address", (object)address ?? DBNull.Value),
                    new SqlParameter("@Points", points),
                    new SqlParameter("@IsActive", isActive),
                    new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                    new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));
            }
            else
            {
                string code = "C-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
                const string sql = @"
                    INSERT INTO Customers (CustomerCode, CustomerName, EmailAddress, ContactNumber, Address, LoyaltyPoints, IsActive, BranchId, BranchName, CreatedAt)
                    VALUES (@Code, @FullName, @Email, @Phone, @Address, @Points, @IsActive, @BId, @BName, GETDATE())";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Code", code),
                    new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                    new SqlParameter("@Email", (object)email ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                    new SqlParameter("@Address", (object)address ?? DBNull.Value),
                    new SqlParameter("@Points", points),
                    new SqlParameter("@IsActive", isActive),
                    new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                    new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));
            }
        }

        public async Task DeleteCustomerAsync(int id)
        {
            const string sql = "DELETE FROM Customers WHERE CustomerId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Service Appointments CRUD
        // ==========================================
        public async Task<DataTable> GetAppointmentsAsync(int? branchId = null)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();
            if (!IsTenantC())
            {
                const string sql = @"
                    SELECT 
                        a.AppointmentId,
                        a.AppointmentCode,
                        a.CustomerId,
                        c.CustomerName,
                        a.TechnicianId,
                        t.FullName AS TechnicianName,
                        a.ServiceType,
                        a.AppointmentDate AS ScheduledDate,
                        a.Status,
                        a.Notes,
                        a.CancellationCutoffHours,
                        a.CancellationPolicyTerms,
                        a.CancellationDeadline,
                        a.CancelledAt,
                        a.CancellationReason,
                        a.IsLateCancellation,
                        a.ManagerOverrideBy,
                        a.SyncStatus,
                        a.ClientGeneratedId,
                        a.AppliedRewardId,
                        a.LoyaltyRewardName,
                        a.DiscountAmount,
                        a.CreatedAt
                    FROM ServiceAppointments a
                    LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                    LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                    ORDER BY a.AppointmentId DESC";
                return await ExecuteQueryAsync(sql);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sqlC = @"
                SELECT 
                    a.AppointmentId,
                    a.AppointmentCode,
                    a.CustomerId,
                    c.CustomerName,
                    a.TechnicianId,
                    t.FullName AS TechnicianName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    a.Status,
                    a.Notes,
                    a.BranchId,
                    a.BranchName,
                    a.CancellationCutoffHours,
                    a.CancellationPolicyTerms,
                    a.CancellationDeadline,
                    a.CancelledAt,
                    a.CancellationReason,
                    a.IsLateCancellation,
                    a.ManagerOverrideBy,
                    a.SyncStatus,
                    a.ClientGeneratedId,
                    a.AppliedRewardId,
                    a.LoyaltyRewardName,
                    a.DiscountAmount,
                    a.CreatedAt
                FROM ServiceAppointments a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId "
                + (filterBranch.HasValue ? "WHERE a.BranchId = @BId " : "")
                + "ORDER BY a.AppointmentId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sqlC);
        }

        public async Task<List<int>> GetBookedTechnicianIdsAsync(DateTime scheduledDate, int? currentAppointmentId = null)
        {
            const string sql = @"
                SELECT DISTINCT a.TechnicianId
                FROM ServiceAppointments a
                WHERE a.TechnicianId IS NOT NULL
                  AND a.Status NOT IN ('Cancelled', 'LateCancelled', 'Completed')
                  AND (@CurrentId IS NULL OR a.AppointmentId <> @CurrentId)
                  AND ABS(DATEDIFF(minute, a.AppointmentDate, @SchedDate)) < 60
                UNION
                SELECT DISTINCT j.TechnicianId
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                WHERE j.TechnicianId IS NOT NULL
                  AND j.JobStatus NOT IN ('Cancelled', 'Completed')
                  AND (@CurrentId IS NULL OR a.AppointmentId <> @CurrentId)
                  AND ABS(DATEDIFF(minute, a.AppointmentDate, @SchedDate)) < 60";

            var dt = await ExecuteQueryAsync(sql,
                new SqlParameter("@SchedDate", scheduledDate),
                new SqlParameter("@CurrentId", (object)currentAppointmentId ?? DBNull.Value));

            var bookedIds = new List<int>();
            foreach (DataRow row in dt.Rows)
            {
                if (row["TechnicianId"] != DBNull.Value)
                {
                    bookedIds.Add(Convert.ToInt32(row["TechnicianId"]));
                }
            }
            return bookedIds;
        }

        public async Task ValidateAppointmentBookingAsync(int? appointmentId, int customerId, int? technicianId, string serviceType, DateTime scheduledDate, string status)
        {
            // 0. Validate Service Type (Strictly 3 Core Options: Installation, Maintenance, Repair)
            string cleanServiceType = (serviceType ?? string.Empty).Trim();
            if (!string.Equals(cleanServiceType, "Installation", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(cleanServiceType, "Maintenance", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(cleanServiceType, "Repair", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(string.Format("Invalid Service Type '{0}'. Only 'Installation', 'Maintenance', and 'Repair' are supported.", serviceType));
            }

            // 0b. Validate Technician Specialty & Status (Must match Service Type and belong to active tenant)
            if (technicianId.HasValue && technicianId.Value > 0)
            {
                const string techSql = "SELECT TOP 1 TechnicianId, FullName, Specialization, Status FROM Technicians WHERE TechnicianId = @TechId";
                var techDt = await ExecuteQueryAsync(techSql, new SqlParameter("@TechId", technicianId.Value));
                if (techDt.Rows.Count == 0)
                {
                    throw new InvalidOperationException(string.Format("Selected technician (ID #{0}) does not exist in the active tenant database.", technicianId.Value));
                }

                string techStatus = Convert.ToString(techDt.Rows[0]["Status"]);
                if (!string.Equals(techStatus, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(string.Format("Technician '{0}' is not currently active.", techDt.Rows[0]["FullName"]));
                }

                string techSpecialty = Convert.ToString(techDt.Rows[0]["Specialization"]).Trim();
                if (!string.Equals(techSpecialty, cleanServiceType, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(string.Format(
                        "Technician specialty mismatch! Technician '{0}' specializes in '{1}', but the selected Service Type is '{2}'.\n\nPlease select a technician certified in {2}.",
                        techDt.Rows[0]["FullName"], techSpecialty, cleanServiceType));
                }
            }

            // Allow historical editing of Completed/Cancelled records without lead time error
            bool isActiveBooking = !string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(status, "LateCancelled", StringComparison.OrdinalIgnoreCase) &&
                                   !string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase);

            if (isActiveBooking || !appointmentId.HasValue)
            {
                // 1. No Past Bookings
                if (scheduledDate < DateTime.Now)
                {
                    throw new InvalidOperationException("Past booking rejected: Appointments cannot be backdated or booked in the past.");
                }

                // 2. 1-Hour Minimum Lead Time
                DateTime minAllowed = DateTime.Now.AddHours(1);
                if (scheduledDate < minAllowed)
                {
                    throw new InvalidOperationException(string.Format("Lead time policy violation: Appointments must be scheduled at least 1 hour in advance from the current time.\n\nCurrent Time: {0:yyyy-MM-dd HH:mm}\nMinimum Allowed: {1:yyyy-MM-dd HH:mm}", DateTime.Now, minAllowed));
                }
            }

            // 3. Double Booking Checks (only active appointments)
            if (!string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(status, "LateCancelled", StringComparison.OrdinalIgnoreCase))
            {
                // A. Technician double booking check (60-minute window)
                if (technicianId.HasValue && technicianId.Value > 0)
                {
                    const string techCheckSql = @"
                        SELECT TOP 1 a.AppointmentId, a.AppointmentDate, ISNULL(t.FullName, 'Technician') AS TechName
                        FROM ServiceAppointments a
                        LEFT JOIN Technicians t ON a.TechnicianId = t.TechnicianId
                        WHERE a.TechnicianId = @TechId
                          AND a.Status NOT IN ('Cancelled', 'LateCancelled', 'Completed')
                          AND (@CurrentId IS NULL OR a.AppointmentId <> @CurrentId)
                          AND ABS(DATEDIFF(minute, a.AppointmentDate, @SchedDate)) < 60";
                    var techDt = await ExecuteQueryAsync(techCheckSql,
                        new SqlParameter("@TechId", technicianId.Value),
                        new SqlParameter("@CurrentId", (object)appointmentId ?? DBNull.Value),
                        new SqlParameter("@SchedDate", scheduledDate));

                    if (techDt.Rows.Count > 0)
                    {
                        DateTime existingTime = Convert.ToDateTime(techDt.Rows[0]["AppointmentDate"]);
                        string techName = Convert.ToString(techDt.Rows[0]["TechName"]);
                        throw new InvalidOperationException(string.Format("Double booking prevented! Technician '{0}' already has an active appointment scheduled at {1:yyyy-MM-dd HH:mm}.\n\nPlease choose a different technician or a time slot at least 1 hour apart.", techName, existingTime));
                    }
                }

                // B. Customer double booking check (60-minute window)
                const string custCheckSql = @"
                    SELECT TOP 1 a.AppointmentId, a.AppointmentDate, ISNULL(c.CustomerName, 'Customer') AS CustName
                    FROM ServiceAppointments a
                    LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                    WHERE a.CustomerId = @CustId
                      AND a.Status NOT IN ('Cancelled', 'LateCancelled', 'Completed')
                      AND (@CurrentId IS NULL OR a.AppointmentId <> @CurrentId)
                      AND ABS(DATEDIFF(minute, a.AppointmentDate, @SchedDate)) < 60";
                var custDt = await ExecuteQueryAsync(custCheckSql,
                    new SqlParameter("@CustId", customerId),
                    new SqlParameter("@CurrentId", (object)appointmentId ?? DBNull.Value),
                    new SqlParameter("@SchedDate", scheduledDate));

                if (custDt.Rows.Count > 0)
                {
                    DateTime existingTime = Convert.ToDateTime(custDt.Rows[0]["AppointmentDate"]);
                    string custName = Convert.ToString(custDt.Rows[0]["CustName"]);
                    throw new InvalidOperationException(string.Format("Double booking prevented! Customer '{0}' already has an active appointment scheduled at {1:yyyy-MM-dd HH:mm}.\n\nPlease select a different time slot.", custName, existingTime));
                }
            }
        }

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _ensuredBookingPointsDbs =
            new System.Collections.Concurrent.ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        public async Task EnsureAppointmentLoyaltyColumnsAsync()
        {
            if (_ensuredBookingPointsDbs.ContainsKey(connectionString)) return;
            try
            {
                const string sql = @"
                    IF OBJECT_ID('ServiceAppointments', 'U') IS NOT NULL
                    BEGIN
                        IF COL_LENGTH('ServiceAppointments', 'LoyaltyRewardName') IS NULL
                            ALTER TABLE ServiceAppointments ADD LoyaltyRewardName NVARCHAR(150) NULL;
                        IF COL_LENGTH('ServiceAppointments', 'BookingPointsAwarded') IS NULL
                            ALTER TABLE ServiceAppointments ADD BookingPointsAwarded BIT NOT NULL DEFAULT 0;
                    END
                    IF OBJECT_ID('Invoices', 'U') IS NOT NULL AND COL_LENGTH('Invoices', 'LoyaltyRewardName') IS NULL
                    BEGIN
                        ALTER TABLE Invoices ADD LoyaltyRewardName NVARCHAR(150) NULL;
                    END";
                await ExecuteNonQueryAsync(sql);
                _ensuredBookingPointsDbs[connectionString] = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EnsureAppointmentLoyaltyColumnsAsync: " + ex.Message);
            }
        }

        public async Task<bool> SaveAppointmentAsync(int? id, int customerId, int? technicianId, string serviceType, DateTime scheduledDate, string notes, string status, int? cutoffHours = null, string policyTerms = null, int? appliedRewardId = null, string loyaltyRewardName = null, decimal discountAmount = 0m, int pointsToDeduct = 0)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();

            // Enforce validation rules
            await ValidateAppointmentBookingAsync(id, customerId, technicianId, serviceType, scheduledDate, status);

            int cutoff = cutoffHours ?? 24;
            string terms = policyTerms ?? "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";
            DateTime deadline = scheduledDate.AddHours(-cutoff);
            string syncStatus = SessionContext.IsLocalDbMode ? "PendingSync" : "Synced";
            string cleanStatus = string.IsNullOrWhiteSpace(status) ? "Pending" : status.Trim();
            bool isCancelledStatus = cleanStatus.StartsWith("Cancelled", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(cleanStatus, "LateCancelled", StringComparison.OrdinalIgnoreCase);

            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        bool pointsAwarded = false;

                        if (id.HasValue && id.Value > 0)
                        {
                            bool alreadyAwarded = false;
                            using (var checkCmd = conn.CreateCommand())
                            {
                                checkCmd.Transaction = tx;
                                checkCmd.CommandText = "SELECT ISNULL(BookingPointsAwarded, 0) FROM ServiceAppointments WITH (UPDLOCK, ROWLOCK) WHERE AppointmentId = @Id";
                                checkCmd.Parameters.AddWithValue("@Id", id.Value);
                                var res = await checkCmd.ExecuteScalarAsync();
                                if (res != null && res != DBNull.Value)
                                    alreadyAwarded = Convert.ToBoolean(res);
                            }

                            bool qualifiesOnUpdate = string.Equals(cleanStatus, "Confirmed", StringComparison.OrdinalIgnoreCase) ||
                                                     string.Equals(cleanStatus, "Completed", StringComparison.OrdinalIgnoreCase);
                            pointsAwarded = !alreadyAwarded && qualifiesOnUpdate;

                            const string sql = @"
                                UPDATE ServiceAppointments
                                SET CustomerId = @CustomerId,
                                    TechnicianId = @TechnicianId,
                                    ServiceType = @ServiceType,
                                    AppointmentDate = @ScheduledDate,
                                    Notes = @Notes,
                                    Status = @Status,
                                    AppliedRewardId = ISNULL(@AppliedRewardId, AppliedRewardId),
                                    LoyaltyRewardName = ISNULL(@LoyaltyRewardName, LoyaltyRewardName),
                                    DiscountAmount = CASE WHEN @DiscountAmount > 0 THEN @DiscountAmount ELSE DiscountAmount END,
                                    CancellationCutoffHours = @Cutoff,
                                    CancellationPolicyTerms = @Terms,
                                    CancellationDeadline = @Deadline,
                                    SyncStatus = @SyncStatus,
                                    BookingPointsAwarded = CASE WHEN @AwardNow = 1 THEN 1 ELSE ISNULL(BookingPointsAwarded, 0) END
                                WHERE AppointmentId = @Id;

                                IF @AwardNow = 1
                                BEGIN
                                    UPDATE Customers
                                    SET LoyaltyPoints = ISNULL(LoyaltyPoints, 0) + 5
                                    WHERE CustomerId = @CustomerId;
                                END";

                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tx;
                                cmd.CommandText = sql;
                                cmd.CommandTimeout = 60;
                                cmd.Parameters.AddWithValue("@Id", id.Value);
                                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                                cmd.Parameters.AddWithValue("@TechnicianId", (object)technicianId ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ServiceType", (object)serviceType ?? "Installation");
                                cmd.Parameters.AddWithValue("@ScheduledDate", scheduledDate);
                                cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@Status", cleanStatus);
                                cmd.Parameters.AddWithValue("@AppliedRewardId", (object)appliedRewardId ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                                cmd.Parameters.AddWithValue("@Cutoff", cutoff);
                                cmd.Parameters.AddWithValue("@Terms", terms);
                                cmd.Parameters.AddWithValue("@Deadline", deadline);
                                cmd.Parameters.AddWithValue("@SyncStatus", syncStatus);
                                cmd.Parameters.AddWithValue("@AwardNow", pointsAwarded ? 1 : 0);
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {
                            Guid clientGuid = Guid.NewGuid();
                            string code = "A-" + clientGuid.ToString("N").Substring(0, 8).ToUpperInvariant();
                            pointsAwarded = !isCancelledStatus;

                            if (!IsTenantC())
                            {
                                const string sql = @"
                                    INSERT INTO ServiceAppointments (AppointmentCode, CustomerId, TechnicianId, ServiceType, AppointmentDate, Notes, Status, AirconBrand, AirconModel, AirconHorsePower, AirconType, CreatedAt, CancellationCutoffHours, CancellationPolicyTerms, CancellationDeadline, IsLateCancellation, SyncStatus, ClientGeneratedId, IsActive, AppliedRewardId, LoyaltyRewardName, DiscountAmount, BookingPointsAwarded)
                                    VALUES (@Code, @CustomerId, @TechnicianId, @ServiceType, @ScheduledDate, @Notes, @Status, 'Carrier', 'Inverter Split', '1.5 HP', 'Wall Mounted', GETDATE(), @Cutoff, @Terms, @Deadline, 0, @SyncStatus, @ClientGuid, 1, @AppliedRewardId, @LoyaltyRewardName, @DiscountAmount, @AwardNow);

                                    IF @PointsToDeduct > 0
                                    BEGIN
                                        UPDATE Customers
                                        SET LoyaltyPoints = CASE WHEN ISNULL(LoyaltyPoints, 0) >= @PointsToDeduct THEN ISNULL(LoyaltyPoints, 0) - @PointsToDeduct ELSE 0 END
                                        WHERE CustomerId = @CustomerId;
                                    END

                                    IF @AwardNow = 1
                                    BEGIN
                                        UPDATE Customers
                                        SET LoyaltyPoints = ISNULL(LoyaltyPoints, 0) + 5
                                        WHERE CustomerId = @CustomerId;
                                    END";

                                using (var cmd = conn.CreateCommand())
                                {
                                    cmd.Transaction = tx;
                                    cmd.CommandText = sql;
                                    cmd.CommandTimeout = 60;
                                    cmd.Parameters.AddWithValue("@Code", code);
                                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                                    cmd.Parameters.AddWithValue("@TechnicianId", (object)technicianId ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@ServiceType", (object)serviceType ?? "Installation");
                                    cmd.Parameters.AddWithValue("@ScheduledDate", scheduledDate);
                                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Status", cleanStatus);
                                    cmd.Parameters.AddWithValue("@Cutoff", cutoff);
                                    cmd.Parameters.AddWithValue("@Terms", terms);
                                    cmd.Parameters.AddWithValue("@Deadline", deadline);
                                    cmd.Parameters.AddWithValue("@SyncStatus", syncStatus);
                                    cmd.Parameters.AddWithValue("@ClientGuid", clientGuid);
                                    cmd.Parameters.AddWithValue("@AppliedRewardId", (object)appliedRewardId ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                                    cmd.Parameters.AddWithValue("@PointsToDeduct", pointsToDeduct);
                                    cmd.Parameters.AddWithValue("@AwardNow", pointsAwarded ? 1 : 0);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                            }
                            else
                            {
                                var branchInfo = GetEffectiveBranchForInsert();
                                const string sql = @"
                                    INSERT INTO ServiceAppointments (AppointmentCode, CustomerId, TechnicianId, ServiceType, AppointmentDate, Notes, Status, AirconBrand, AirconModel, AirconHorsePower, AirconType, CreatedAt, CancellationCutoffHours, CancellationPolicyTerms, CancellationDeadline, IsLateCancellation, SyncStatus, ClientGeneratedId, IsActive, AppliedRewardId, LoyaltyRewardName, DiscountAmount, BookingPointsAwarded, BranchId, BranchName)
                                    VALUES (@Code, @CustomerId, @TechnicianId, @ServiceType, @ScheduledDate, @Notes, @Status, 'Carrier', 'Inverter Split', '1.5 HP', 'Wall Mounted', GETDATE(), @Cutoff, @Terms, @Deadline, 0, @SyncStatus, @ClientGuid, 1, @AppliedRewardId, @LoyaltyRewardName, @DiscountAmount, @AwardNow, @BId, @BName);

                                    IF @PointsToDeduct > 0
                                    BEGIN
                                        UPDATE Customers
                                        SET LoyaltyPoints = CASE WHEN ISNULL(LoyaltyPoints, 0) >= @PointsToDeduct THEN ISNULL(LoyaltyPoints, 0) - @PointsToDeduct ELSE 0 END
                                        WHERE CustomerId = @CustomerId;
                                    END

                                    IF @AwardNow = 1
                                    BEGIN
                                        UPDATE Customers
                                        SET LoyaltyPoints = ISNULL(LoyaltyPoints, 0) + 5
                                        WHERE CustomerId = @CustomerId;
                                    END";

                                using (var cmd = conn.CreateCommand())
                                {
                                    cmd.Transaction = tx;
                                    cmd.CommandText = sql;
                                    cmd.CommandTimeout = 60;
                                    cmd.Parameters.AddWithValue("@Code", code);
                                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                                    cmd.Parameters.AddWithValue("@TechnicianId", (object)technicianId ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@ServiceType", (object)serviceType ?? "Installation");
                                    cmd.Parameters.AddWithValue("@ScheduledDate", scheduledDate);
                                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Status", cleanStatus);
                                    cmd.Parameters.AddWithValue("@Cutoff", cutoff);
                                    cmd.Parameters.AddWithValue("@Terms", terms);
                                    cmd.Parameters.AddWithValue("@Deadline", deadline);
                                    cmd.Parameters.AddWithValue("@SyncStatus", syncStatus);
                                    cmd.Parameters.AddWithValue("@ClientGuid", clientGuid);
                                    cmd.Parameters.AddWithValue("@AppliedRewardId", (object)appliedRewardId ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                                    cmd.Parameters.AddWithValue("@PointsToDeduct", pointsToDeduct);
                                    cmd.Parameters.AddWithValue("@AwardNow", pointsAwarded ? 1 : 0);
                                    cmd.Parameters.AddWithValue("@BId", (object)branchInfo.Item1 ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@BName", (object)branchInfo.Item2 ?? DBNull.Value);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                            }
                        }

                        tx.Commit();
                        return pointsAwarded;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public async Task CancelAppointmentWithPolicyAsync(int id, string reason, bool allowOverride, string overrideUser)
        {
            var dt = await ExecuteQueryAsync("SELECT AppointmentDate, CancellationCutoffHours, CancellationDeadline FROM ServiceAppointments WHERE AppointmentId = @Id", new SqlParameter("@Id", id));
            if (dt.Rows.Count == 0) throw new InvalidOperationException("Appointment not found.");

            var row = dt.Rows[0];
            DateTime schedDate = Convert.ToDateTime(row["AppointmentDate"]);
            int cutoff = row["CancellationCutoffHours"] != DBNull.Value ? Convert.ToInt32(row["CancellationCutoffHours"]) : 24;
            DateTime deadline = row["CancellationDeadline"] != DBNull.Value ? Convert.ToDateTime(row["CancellationDeadline"]) : schedDate.AddHours(-cutoff);

            bool isPastDeadline = DateTime.Now > deadline;
            string syncStatus = SessionContext.IsLocalDbMode ? "PendingSync" : "Synced";

            if (isPastDeadline)
            {
                if (!allowOverride)
                {
                    throw new InvalidOperationException(string.Format("Cancellation deadline passed on {0:yyyy-MM-dd HH:mm}. Standard cancellation is blocked. A Manager or Admin override is required.", deadline));
                }

                const string sql = @"
                    UPDATE ServiceAppointments
                    SET Status = 'LateCancelled',
                        IsLateCancellation = 1,
                        ManagerOverrideBy = @OverrideUser,
                        CancelledAt = GETDATE(),
                        CancellationReason = @Reason,
                        SyncStatus = @SyncStatus
                    WHERE AppointmentId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id),
                    new SqlParameter("@OverrideUser", string.IsNullOrWhiteSpace(overrideUser) ? "ManagerOverride" : (object)overrideUser),
                    new SqlParameter("@Reason", string.IsNullOrWhiteSpace(reason) ? "Late cancellation override" : (object)reason),
                    new SqlParameter("@SyncStatus", syncStatus));
            }
            else
            {
                const string sql = @"
                    UPDATE ServiceAppointments
                    SET Status = 'Cancelled',
                        IsLateCancellation = 0,
                        CancelledAt = GETDATE(),
                        CancellationReason = @Reason,
                        SyncStatus = @SyncStatus
                    WHERE AppointmentId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Reason", string.IsNullOrWhiteSpace(reason) ? "Standard cancellation" : (object)reason),
                    new SqlParameter("@SyncStatus", syncStatus));
            }
        }

        public async Task<DataRow> GetCancellationPolicyAsync()
        {
            string masterConn = SessionContext.GetConnectionString("MasterCrm");
            using (var conn = new SqlConnection(masterConn))
            {
                await conn.OpenAsync();
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "TenantA";
                string sql = @"
                    SELECT TOP 1 c.CancellationCutoffHours, c.AllowLateCancellationWithOverride, c.CancellationPolicyTerms
                    FROM Companies c
                    INNER JOIN CompanyDatabases cd ON c.CompanyId = cd.CompanyId
                    WHERE cd.CredentialKey = @Tenant OR cd.DatabaseName = @Tenant OR c.CompanyCode = @Tenant";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Tenant", tenant);
                    var table = new DataTable();
                    using (var adapter = new SqlDataAdapter(cmd)) { adapter.Fill(table); }
                    if (table.Rows.Count > 0) return table.Rows[0];
                }
            }
            return null;
        }

        public async Task UpdateCancellationPolicyAsync(int cutoffHours, bool allowOverride, string terms)
        {
            string masterConn = SessionContext.GetConnectionString("MasterCrm");
            using (var conn = new SqlConnection(masterConn))
            {
                await conn.OpenAsync();
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "TenantA";
                string sql = @"
                    UPDATE c
                    SET c.CancellationCutoffHours = @Cutoff,
                        c.AllowLateCancellationWithOverride = @AllowOverride,
                        c.CancellationPolicyTerms = @Terms
                    FROM Companies c
                    INNER JOIN CompanyDatabases cd ON c.CompanyId = cd.CompanyId
                    WHERE cd.CredentialKey = @Tenant OR cd.DatabaseName = @Tenant OR c.CompanyCode = @Tenant";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Tenant", tenant);
                    cmd.Parameters.AddWithValue("@Cutoff", cutoffHours);
                    cmd.Parameters.AddWithValue("@AllowOverride", allowOverride);
                    cmd.Parameters.AddWithValue("@Terms", terms);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<int> GetPendingSyncCountAsync()
        {
            if (!SessionContext.IsLocalDbMode) return 0;
            try
            {
                const string sql = @"
                    SELECT 
                        (SELECT COUNT(*) FROM ServiceAppointments WHERE SyncStatus = 'PendingSync') +
                        (SELECT COUNT(*) FROM Customers WHERE SyncStatus = 'PendingSync')";
                object res = await ExecuteScalarAsync(sql);
                return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> CancelStaleAppointmentsAsync(int daysInactive = 3)
        {
            const string sql = @"
                UPDATE ServiceAppointments
                SET Status = 'Cancelled (3 Days No Response)'
                WHERE Status IN ('Pending', 'Awaiting Confirmation', 'New')
                  AND CreatedAt <= DATEADD(day, -@Days, GETDATE())";
            return await ExecuteNonQueryAsync(sql, new SqlParameter("@Days", daysInactive));
        }

        public async Task<int> GetStaleAppointmentsCountAsync(int daysInactive = 3)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM ServiceAppointments
                WHERE Status IN ('Pending', 'Awaiting Confirmation', 'New')
                  AND CreatedAt <= DATEADD(day, -@Days, GETDATE())";
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Days", daysInactive);
                    object result = await cmd.ExecuteScalarAsync();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public async Task<bool> UpdateAppointmentStatusAsync(int id, string status)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();
            string cleanStatus = string.IsNullOrWhiteSpace(status) ? "Pending" : status.Trim();
            string syncStatus = SessionContext.IsLocalDbMode ? "PendingSync" : "Synced";

            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int customerId = 0;
                        bool alreadyAwarded = false;
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.Transaction = tx;
                            checkCmd.CommandText = "SELECT CustomerId, ISNULL(BookingPointsAwarded, 0) AS BookingPointsAwarded FROM ServiceAppointments WITH (UPDLOCK, ROWLOCK) WHERE AppointmentId = @Id";
                            checkCmd.Parameters.AddWithValue("@Id", id);
                            using (var reader = await checkCmd.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    if (!reader.IsDBNull(0)) customerId = reader.GetInt32(0);
                                    if (!reader.IsDBNull(1)) alreadyAwarded = Convert.ToBoolean(reader.GetValue(1));
                                }
                            }
                        }

                        bool qualifiesForAward = string.Equals(cleanStatus, "Confirmed", StringComparison.OrdinalIgnoreCase) ||
                                                 string.Equals(cleanStatus, "Completed", StringComparison.OrdinalIgnoreCase);
                        bool awardNow = !alreadyAwarded && qualifiesForAward && customerId > 0;

                        const string sql = @"
                            UPDATE ServiceAppointments
                            SET Status = @Status,
                                SyncStatus = @SyncStatus,
                                BookingPointsAwarded = CASE WHEN @AwardNow = 1 THEN 1 ELSE ISNULL(BookingPointsAwarded, 0) END
                            WHERE AppointmentId = @Id;

                            IF @AwardNow = 1
                            BEGIN
                                UPDATE Customers
                                SET LoyaltyPoints = ISNULL(LoyaltyPoints, 0) + 5
                                WHERE CustomerId = @CustomerId;
                            END";

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = sql;
                            cmd.CommandTimeout = 60;
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.Parameters.AddWithValue("@Status", cleanStatus);
                            cmd.Parameters.AddWithValue("@SyncStatus", syncStatus);
                            cmd.Parameters.AddWithValue("@AwardNow", awardNow ? 1 : 0);
                            cmd.Parameters.AddWithValue("@CustomerId", customerId);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        tx.Commit();
                        return awardNow;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            const string sql = "DELETE FROM ServiceAppointments WHERE AppointmentId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Invoices CRUD
        // ==========================================
        public async Task<DataTable> GetInvoicesAsync(int? branchId = null)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();
            if (!IsTenantC())
            {
                const string sql = @"
                    SELECT 
                        i.InvoiceId,
                        i.AppointmentId,
                        i.CustomerId,
                        c.CustomerName,
                        i.ServiceAmount,
                        i.DiscountAmount,
                        i.Tax,
                        i.TotalAmount,
                        i.PaymentMethod,
                        i.PaymentStatus,
                        i.IssuedDate,
                        ISNULL(i.LoyaltyRewardName, ISNULL(a.LoyaltyRewardName, 'None')) AS LoyaltyRewardName
                    FROM Invoices i
                    LEFT JOIN Customers c ON i.CustomerId = c.CustomerId
                    LEFT JOIN ServiceAppointments a ON i.AppointmentId = a.AppointmentId
                    ORDER BY i.InvoiceId DESC";
                return await ExecuteQueryAsync(sql);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sqlC = @"
                SELECT 
                    i.InvoiceId,
                    i.AppointmentId,
                    i.CustomerId,
                    c.CustomerName,
                    i.ServiceAmount,
                    i.DiscountAmount,
                    i.Tax,
                    i.TotalAmount,
                    i.PaymentMethod,
                    i.PaymentStatus,
                    i.IssuedDate,
                    ISNULL(i.LoyaltyRewardName, ISNULL(a.LoyaltyRewardName, 'None')) AS LoyaltyRewardName,
                    i.BranchId,
                    i.BranchName
                FROM Invoices i
                LEFT JOIN Customers c ON i.CustomerId = c.CustomerId
                LEFT JOIN ServiceAppointments a ON i.AppointmentId = a.AppointmentId "
                + (filterBranch.HasValue ? "WHERE i.BranchId = @BId " : "")
                + "ORDER BY i.InvoiceId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sqlC);
        }

        public async Task SaveInvoiceAsync(int? id, int appointmentId, int customerId, decimal serviceAmount, decimal discountAmount, decimal tax, decimal totalAmount, string paymentMethod, string paymentStatus, DateTime issuedDate, string loyaltyRewardName = null)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();
            string cleanPaymentMethod = (paymentMethod ?? "GCash").Trim();
            if (cleanPaymentMethod != "GCash" && cleanPaymentMethod != "Cash") cleanPaymentMethod = "GCash";

            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE Invoices
                    SET AppointmentId = @AppointmentId,
                        CustomerId = @CustomerId,
                        ServiceAmount = @ServiceAmount,
                        DiscountAmount = @DiscountAmount,
                        Tax = @Tax,
                        TotalAmount = @TotalAmount,
                        PaymentMethod = @PaymentMethod,
                        PaymentStatus = @PaymentStatus,
                        IssuedDate = @IssuedDate,
                        LoyaltyRewardName = @LoyaltyRewardName
                    WHERE InvoiceId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@AppointmentId", appointmentId),
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@ServiceAmount", serviceAmount),
                    new SqlParameter("@DiscountAmount", discountAmount),
                    new SqlParameter("@Tax", tax),
                    new SqlParameter("@TotalAmount", totalAmount),
                    new SqlParameter("@PaymentMethod", cleanPaymentMethod),
                    new SqlParameter("@PaymentStatus", (object)paymentStatus ?? "Pending"),
                    new SqlParameter("@IssuedDate", issuedDate),
                    new SqlParameter("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value));
            }
            else
            {
                if (!IsTenantC())
                {
                    const string sql = @"
                        INSERT INTO Invoices (AppointmentId, CustomerId, ServiceAmount, DiscountAmount, Tax, TotalAmount, PaymentMethod, PaymentStatus, IssuedDate, LoyaltyRewardName)
                        VALUES (@AppointmentId, @CustomerId, @ServiceAmount, @DiscountAmount, @Tax, @TotalAmount, @PaymentMethod, @PaymentStatus, @IssuedDate, @LoyaltyRewardName)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@AppointmentId", appointmentId),
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@ServiceAmount", serviceAmount),
                        new SqlParameter("@DiscountAmount", discountAmount),
                        new SqlParameter("@Tax", tax),
                        new SqlParameter("@TotalAmount", totalAmount),
                        new SqlParameter("@PaymentMethod", cleanPaymentMethod),
                        new SqlParameter("@PaymentStatus", (object)paymentStatus ?? "Pending"),
                        new SqlParameter("@IssuedDate", issuedDate),
                        new SqlParameter("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value));
                }
                else
                {
                    var branchInfo = GetEffectiveBranchForInsert();
                    const string sql = @"
                        INSERT INTO Invoices (AppointmentId, CustomerId, ServiceAmount, DiscountAmount, Tax, TotalAmount, PaymentMethod, PaymentStatus, IssuedDate, LoyaltyRewardName, BranchId, BranchName)
                        VALUES (@AppointmentId, @CustomerId, @ServiceAmount, @DiscountAmount, @Tax, @TotalAmount, @PaymentMethod, @PaymentStatus, @IssuedDate, @LoyaltyRewardName, @BId, @BName)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@AppointmentId", appointmentId),
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@ServiceAmount", serviceAmount),
                        new SqlParameter("@DiscountAmount", discountAmount),
                        new SqlParameter("@Tax", tax),
                        new SqlParameter("@TotalAmount", totalAmount),
                        new SqlParameter("@PaymentMethod", cleanPaymentMethod),
                        new SqlParameter("@PaymentStatus", (object)paymentStatus ?? "Pending"),
                        new SqlParameter("@IssuedDate", issuedDate),
                        new SqlParameter("@LoyaltyRewardName", (object)loyaltyRewardName ?? DBNull.Value),
                        new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));
                }
            }
        }

        public async Task DeleteInvoiceAsync(int id)
        {
            const string sql = "DELETE FROM Invoices WHERE InvoiceId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        public async Task<bool> AppointmentExistsAsync(int appointmentId)
        {
            const string sql = "SELECT COUNT(1) FROM ServiceAppointments WHERE AppointmentId = @Id";
            var val = await ExecuteScalarAsync(sql, new SqlParameter("@Id", appointmentId));
            return val != null && val != DBNull.Value && Convert.ToInt32(val) > 0;
        }

        public async Task<bool> InvoiceExistsForAppointmentAsync(int appointmentId, int? excludeInvoiceId = null)
        {
            const string sql = "SELECT COUNT(1) FROM Invoices WHERE AppointmentId = @ApptId AND (@ExcludeId IS NULL OR InvoiceId <> @ExcludeId)";
            var val = await ExecuteScalarAsync(sql,
                new SqlParameter("@ApptId", appointmentId),
                new SqlParameter("@ExcludeId", (object)excludeInvoiceId ?? DBNull.Value));
            return val != null && val != DBNull.Value && Convert.ToInt32(val) > 0;
        }

        public async Task DeactivateCustomerAsync(int customerId)
        {
            const string sql = "UPDATE Customers SET IsActive = 0 WHERE CustomerId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", customerId));
        }

        // ==========================================
        // Technicians CRUD
        // ==========================================
        public async Task<DataTable> GetTechniciansAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sql = @"
                    SELECT 
                        t.TechnicianId, 
                        t.FullName, 
                        ISNULL(u.Username, '') AS Username,
                        t.Specialization, 
                        t.ContactNumber, 
                        t.Email, 
                        t.Status, 
                        t.CommissionRate 
                    FROM Technicians t
                    LEFT JOIN Users u ON t.TechnicianId = u.TechnicianId
                    ORDER BY t.TechnicianId DESC";
                return await ExecuteQueryAsync(sql);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sqlC = @"
                SELECT 
                    t.TechnicianId, 
                    t.FullName, 
                    ISNULL(u.Username, '') AS Username,
                    t.Specialization, 
                    t.ContactNumber, 
                    t.Email, 
                    t.Status, 
                    t.CommissionRate, 
                    t.BranchId, 
                    t.BranchName 
                FROM Technicians t
                LEFT JOIN Users u ON t.TechnicianId = u.TechnicianId "
                + (filterBranch.HasValue ? "WHERE t.BranchId = @BId " : "")
                + "ORDER BY t.TechnicianId DESC";
            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sqlC);
        }

        public async Task<TechnicianAccountResult> SaveTechnicianAsync(
            int? id, 
            string fullName, 
            string specialization, 
            string contactNumber, 
            string email, 
            string status,
            string customUsername = null,
            string preferredPassword = null,
            int? branchId = null,
            string branchName = null)
        {
            string tenantCode = Models.SessionContext.CurrentAccount?.TenantName ?? "TenantA";
            string suffix = tenantCode == "TenantA" ? "a" : tenantCode == "TenantB" ? "b" : "c";
            string cleanName = System.Text.RegularExpressions.Regex.Replace((fullName ?? "").ToLowerInvariant(), @"[^a-z0-9]", "");
            if (cleanName.StartsWith("engr")) cleanName = cleanName.Substring(4);
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);

            if (id.HasValue && id.Value > 0)
            {
                // Update Technician Record
                if (!IsTenantC())
                {
                    const string sql = @"
                        UPDATE Technicians
                        SET FullName = @FullName, Specialization = @Spec, ContactNumber = @Phone, Email = @Email, Status = @Status
                        WHERE TechnicianId = @Id";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Id", id.Value),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Spec", (object)specialization ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Status", (object)status ?? "Active"));

                    // Upsert / update user login
                    string chosenUsername = !string.IsNullOrWhiteSpace(customUsername)
                        ? customUsername.Trim()
                        : (string.IsNullOrEmpty(cleanName) ? "tech" + id.Value : "tech_" + cleanName + "_" + suffix);

                    if (!string.IsNullOrWhiteSpace(preferredPassword))
                    {
                        const string updateUserSql = @"
                            IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                            BEGIN
                                UPDATE Users 
                                SET Username = @Username, Password = @Password, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', IsActive = @IsActive
                                WHERE TechnicianId = @TechId;
                            END
                            ELSE IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                            BEGIN
                                UPDATE Users 
                                SET TechnicianId = @TechId, Password = @Password, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', IsActive = @IsActive
                                WHERE LOWER(Username) = LOWER(@Username);
                            END
                            ELSE
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, IsActive, CreatedAt)
                                VALUES (@Username, @Password, 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @IsActive, GETDATE());
                            END";
                        await ExecuteNonQueryAsync(updateUserSql,
                            new SqlParameter("@Username", chosenUsername),
                            new SqlParameter("@Password", SecurityHelper.HashPassword(preferredPassword.Trim())),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@TenantId", tenantCode),
                            new SqlParameter("@TechId", id.Value));
                    }
                    else
                    {
                        const string updateUserSql = @"
                            IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                            BEGIN
                                UPDATE Users 
                                SET Username = @Username, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', IsActive = @IsActive
                                WHERE TechnicianId = @TechId;
                            END
                            ELSE IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                            BEGIN
                                UPDATE Users 
                                SET TechnicianId = @TechId, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', IsActive = @IsActive
                                WHERE LOWER(Username) = LOWER(@Username);
                            END
                            ELSE
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, IsActive, CreatedAt)
                                VALUES (@Username, 'demo123', 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @IsActive, GETDATE());
                            END";
                        await ExecuteNonQueryAsync(updateUserSql,
                            new SqlParameter("@Username", chosenUsername),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@TenantId", tenantCode),
                            new SqlParameter("@TechId", id.Value));
                    }
                }
                else
                {
                    // Tenant C update with branch
                    int? bId = branchId;
                    string bName = branchName;
                    if (!bId.HasValue)
                    {
                        var branchInfo = GetEffectiveBranchForInsert();
                        bId = branchInfo.Item1;
                        bName = branchInfo.Item2;
                    }

                    const string sql = @"
                        UPDATE Technicians
                        SET FullName = @FullName, Specialization = @Spec, ContactNumber = @Phone, Email = @Email, Status = @Status,
                            BranchId = @BId, BranchName = @BName
                        WHERE TechnicianId = @Id";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Id", id.Value),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Spec", (object)specialization ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Status", (object)status ?? "Active"),
                        new SqlParameter("@BId", (object)bId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)bName ?? DBNull.Value));

                    string chosenUsername = !string.IsNullOrWhiteSpace(customUsername)
                        ? customUsername.Trim()
                        : (string.IsNullOrEmpty(cleanName) ? "tech" + id.Value : "tech_" + cleanName + "_" + suffix);

                    if (!string.IsNullOrWhiteSpace(preferredPassword))
                    {
                        const string updateUserSql = @"
                            IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                            BEGIN
                                UPDATE Users 
                                SET Username = @Username, Password = @Password, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                                WHERE TechnicianId = @TechId;
                            END
                            ELSE IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                            BEGIN
                                UPDATE Users 
                                SET TechnicianId = @TechId, Password = @Password, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                                WHERE LOWER(Username) = LOWER(@Username);
                            END
                            ELSE
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, BranchId, BranchName, IsActive, CreatedAt)
                                VALUES (@Username, @Password, 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @BId, @BName, @IsActive, GETDATE());
                            END";
                        await ExecuteNonQueryAsync(updateUserSql,
                            new SqlParameter("@Username", chosenUsername),
                            new SqlParameter("@Password", SecurityHelper.HashPassword(preferredPassword.Trim())),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                            new SqlParameter("@BId", (object)bId ?? DBNull.Value),
                            new SqlParameter("@BName", (object)bName ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@TenantId", tenantCode),
                            new SqlParameter("@TechId", id.Value));
                    }
                    else
                    {
                        const string updateUserSql = @"
                            IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                            BEGIN
                                UPDATE Users 
                                SET Username = @Username, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                                WHERE TechnicianId = @TechId;
                            END
                            ELSE IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                            BEGIN
                                UPDATE Users 
                                SET TechnicianId = @TechId, FullName = @FullName, Email = @Email, ContactNumber = @Phone, Role = 'Technician', BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                                WHERE LOWER(Username) = LOWER(@Username);
                            END
                            ELSE
                            BEGIN
                                INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, BranchId, BranchName, IsActive, CreatedAt)
                                VALUES (@Username, 'demo123', 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @BId, @BName, @IsActive, GETDATE());
                            END";
                        await ExecuteNonQueryAsync(updateUserSql,
                            new SqlParameter("@Username", chosenUsername),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                            new SqlParameter("@BId", (object)bId ?? DBNull.Value),
                            new SqlParameter("@BName", (object)bName ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@TenantId", tenantCode),
                            new SqlParameter("@TechId", id.Value));
                    }
                }

                return new TechnicianAccountResult { TechnicianId = id.Value, Username = customUsername, Password = preferredPassword };
            }
            else
            {
                // Insert New Technician
                string defaultPassword = string.IsNullOrWhiteSpace(preferredPassword) ? "demo123" : preferredPassword.Trim();

                if (!IsTenantC())
                {
                    const string insertTechSql = @"
                        INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status, CommissionRate)
                        VALUES (@FullName, @Spec, @Phone, @Email, @Status, 5.00);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    var newTechIdObj = await ExecuteScalarAsync(insertTechSql,
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Spec", (object)specialization ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Status", (object)status ?? "Active"));

                    int newTechId = Convert.ToInt32(newTechIdObj);
                    string username = !string.IsNullOrWhiteSpace(customUsername)
                        ? customUsername.Trim()
                        : (string.IsNullOrEmpty(cleanName) ? "tech" + newTechId : "tech_" + cleanName + "_" + suffix);

                    const string insertUserSql = @"
                        IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                        BEGIN
                            UPDATE Users 
                            SET TechnicianId = @TechId, TenantId = @TenantId, Role = 'Technician', FullName = @FullName, Email = @Email, ContactNumber = @Phone, Password = @Password, IsActive = @IsActive
                            WHERE LOWER(Username) = LOWER(@Username);
                        END
                        ELSE IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                        BEGIN
                            UPDATE Users 
                            SET Username = @Username, TenantId = @TenantId, Role = 'Technician', FullName = @FullName, Email = @Email, ContactNumber = @Phone, Password = @Password, IsActive = @IsActive
                            WHERE TechnicianId = @TechId;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, IsActive, CreatedAt)
                            VALUES (@Username, @Password, 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @IsActive, GETDATE());
                        END";

                    await ExecuteNonQueryAsync(insertUserSql,
                        new SqlParameter("@Username", username),
                        new SqlParameter("@Password", SecurityHelper.HashPassword(defaultPassword)),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@IsActive", isActive),
                        new SqlParameter("@TenantId", tenantCode),
                        new SqlParameter("@TechId", newTechId));

                    return new TechnicianAccountResult { TechnicianId = newTechId, Username = username, Password = defaultPassword };
                }
                else
                {
                    int? bId = branchId;
                    string bName = branchName;
                    if (!bId.HasValue)
                    {
                        var branchInfo = GetEffectiveBranchForInsert();
                        bId = branchInfo.Item1;
                        bName = branchInfo.Item2;
                    }

                    const string insertTechSql = @"
                        INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status, CommissionRate, BranchId, BranchName)
                        VALUES (@FullName, @Spec, @Phone, @Email, @Status, 5.00, @BId, @BName);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    var newTechIdObj = await ExecuteScalarAsync(insertTechSql,
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Spec", (object)specialization ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Status", (object)status ?? "Active"),
                        new SqlParameter("@BId", (object)bId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)bName ?? DBNull.Value));

                    int newTechId = Convert.ToInt32(newTechIdObj);
                    string username = !string.IsNullOrWhiteSpace(customUsername)
                        ? customUsername.Trim()
                        : (string.IsNullOrEmpty(cleanName) ? "tech" + newTechId : "tech_" + cleanName + "_" + suffix);

                    const string insertUserSql = @"
                        IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                        BEGIN
                            UPDATE Users 
                            SET TechnicianId = @TechId, TenantId = @TenantId, Role = 'Technician', FullName = @FullName, Email = @Email, ContactNumber = @Phone, Password = @Password, BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                            WHERE LOWER(Username) = LOWER(@Username);
                        END
                        ELSE IF EXISTS (SELECT 1 FROM Users WHERE TechnicianId = @TechId)
                        BEGIN
                            UPDATE Users 
                            SET Username = @Username, TenantId = @TenantId, Role = 'Technician', FullName = @FullName, Email = @Email, ContactNumber = @Phone, Password = @Password, BranchId = @BId, BranchName = @BName, IsActive = @IsActive
                            WHERE TechnicianId = @TechId;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Users (Username, Password, Role, TenantId, TechnicianId, FullName, Email, ContactNumber, BranchId, BranchName, IsActive, CreatedAt)
                            VALUES (@Username, @Password, 'Technician', @TenantId, @TechId, @FullName, @Email, @Phone, @BId, @BName, @IsActive, GETDATE());
                        END";

                    await ExecuteNonQueryAsync(insertUserSql,
                        new SqlParameter("@Username", username),
                        new SqlParameter("@Password", SecurityHelper.HashPassword(defaultPassword)),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)contactNumber ?? DBNull.Value),
                        new SqlParameter("@BId", (object)bId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)bName ?? DBNull.Value),
                        new SqlParameter("@IsActive", isActive),
                        new SqlParameter("@TenantId", tenantCode),
                        new SqlParameter("@TechId", newTechId));

                    return new TechnicianAccountResult { TechnicianId = newTechId, Username = username, Password = defaultPassword };
                }
            }
        }

        // ==========================================
        // Technician Operational Methods
        // ==========================================
        public async Task<DataTable> GetTechnicianAssignedJobsAsync(int? technicianId = null)
        {
            string sql = @"
                SELECT 
                    j.ServiceJobId,
                    j.JobCode,
                    a.AppointmentCode,
                    c.CustomerName,
                    c.Address AS CustomerAddress,
                    c.ContactNumber AS CustomerPhone,
                    ISNULL(t.FullName, 'Unassigned') AS TechnicianName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    j.Priority,
                    j.JobStatus,
                    j.LaborCost,
                    j.CommissionAmount,
                    j.Remarks
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                WHERE ISNULL(j.IsActive, 1) = 1"
                + (technicianId.HasValue && technicianId.Value > 0 ? " AND j.TechnicianId = @TechId" : "")
                + " ORDER BY j.ServiceJobId DESC";

            if (technicianId.HasValue && technicianId.Value > 0)
                return await ExecuteQueryAsync(sql, new SqlParameter("@TechId", technicianId.Value));
            else
                return await ExecuteQueryAsync(sql);
        }

        public async Task UpdateTechnicianJobStatusAsync(int serviceJobId, int? technicianId, string newStatus, string remarks)
        {
            string sql = @"
                UPDATE ServiceJobs
                SET JobStatus = @Status, Remarks = @Remarks
                WHERE ServiceJobId = @JobId" + (technicianId.HasValue && technicianId.Value > 0 ? " AND TechnicianId = @TechId;" : ";") + @"

                IF @Status = 'Completed'
                BEGIN
                    UPDATE ServiceJobs
                    SET CommissionAmount = ROUND(ISNULL(LaborCost, 0) * 0.05, 2)
                    WHERE ServiceJobId = @JobId;

                    UPDATE ServiceAppointments
                    SET Status = 'Completed'
                    WHERE AppointmentId = (SELECT AppointmentId FROM ServiceJobs WHERE ServiceJobId = @JobId);

                    UPDATE Customers
                    SET LoyaltyPoints = LoyaltyPoints + 100
                    WHERE CustomerId = (SELECT CustomerId FROM ServiceAppointments WHERE AppointmentId = (SELECT AppointmentId FROM ServiceJobs WHERE ServiceJobId = @JobId));
                END
                ELSE IF @Status = 'Servicing'
                BEGIN
                    UPDATE ServiceAppointments
                    SET Status = 'InProgress'
                    WHERE AppointmentId = (SELECT AppointmentId FROM ServiceJobs WHERE ServiceJobId = @JobId);
                END";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@JobId", serviceJobId),
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@Remarks", (object)remarks ?? DBNull.Value)
            };
            if (technicianId.HasValue && technicianId.Value > 0)
            {
                parameters.Add(new SqlParameter("@TechId", technicianId.Value));
            }
            await ExecuteNonQueryAsync(sql, parameters.ToArray());

            if (string.Equals(newStatus, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "TenantA";
                string actor = SessionContext.CurrentAccount?.Username ?? "technician";
                await LogSystemActivity(actor, tenant, "Complete Job", string.Format("Completed Service Job #{0} (Tech ID: {1})", serviceJobId, technicianId));
            }
        }

        public async Task<DataTable> GetInventoryPartsAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sqlA = @"
                    SELECT PartId, PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint
                    FROM InventoryParts
                    WHERE IsActive = 1
                    ORDER BY PartName";
                return await ExecuteQueryAsync(sqlA);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sql = @"
                SELECT PartId, PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, BranchId, BranchName
                FROM InventoryParts
                WHERE IsActive = 1 "
                + (filterBranch.HasValue ? "AND BranchId = @BId " : "")
                + "ORDER BY PartName";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sql, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sql);
        }

        public async Task<bool> LogJobPartsUsedAsync(int serviceJobId, int technicianId, int partId, int quantityUsed)
        {
            if (quantityUsed <= 0)
                throw new ArgumentException("Quantity used must be greater than zero.");

            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int currentStock;
                        decimal unitPrice;
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.Transaction = tx;
                            checkCmd.CommandText = "SELECT StockQuantity, UnitPrice FROM InventoryParts WITH (UPDLOCK, ROWLOCK) WHERE PartId = @PartId AND ISNULL(IsActive, 1) = 1";
                            checkCmd.Parameters.Add(new SqlParameter("@PartId", partId));
                            using (var reader = await checkCmd.ExecuteReaderAsync())
                            {
                                if (!await reader.ReadAsync())
                                    throw new InvalidOperationException("Inventory part not found.");

                                currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                unitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                            }
                        }

                        if (currentStock < quantityUsed)
                        {
                            throw new InvalidOperationException(string.Format("Insufficient stock! Available: {0}, Requested: {1}", currentStock, quantityUsed));
                        }

                        using (var deductCmd = conn.CreateCommand())
                        {
                            deductCmd.Transaction = tx;
                            deductCmd.CommandText = @"
                                UPDATE InventoryParts
                                SET StockQuantity = StockQuantity - @Qty
                                WHERE PartId = @PartId AND StockQuantity >= @Qty;";
                            deductCmd.Parameters.Add(new SqlParameter("@Qty", quantityUsed));
                            deductCmd.Parameters.Add(new SqlParameter("@PartId", partId));
                            int updated = await deductCmd.ExecuteNonQueryAsync();
                            if (updated <= 0)
                                throw new InvalidOperationException("Insufficient stock to deduct requested quantity.");
                        }

                        using (var insertCmd = conn.CreateCommand())
                        {
                            insertCmd.Transaction = tx;
                            insertCmd.CommandText = @"
                                INSERT INTO JobPartsUsed (ServiceJobId, TechnicianId, PartId, QuantityUsed, UnitPrice, TotalCost, LoggedAt)
                                VALUES (@JobId, @TechId, @PartId, @Qty, @UnitPrice, (@Qty * @UnitPrice), GETDATE());";
                            insertCmd.Parameters.Add(new SqlParameter("@JobId", serviceJobId));
                            insertCmd.Parameters.Add(new SqlParameter("@TechId", technicianId));
                            insertCmd.Parameters.Add(new SqlParameter("@PartId", partId));
                            insertCmd.Parameters.Add(new SqlParameter("@Qty", quantityUsed));
                            insertCmd.Parameters.Add(new SqlParameter("@UnitPrice", unitPrice));
                            await insertCmd.ExecuteNonQueryAsync();
                        }

                        tx.Commit();
                        return true;
                    }
                    catch
                    {
                        try { tx.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public async Task<DataTable> GetJobPartsUsedHistoryAsync(int technicianId)
        {
            const string sql = @"
                SELECT 
                    u.UsageId,
                    j.JobCode,
                    p.PartCode,
                    p.PartName,
                    p.Category,
                    u.QuantityUsed,
                    u.UnitPrice,
                    u.TotalCost,
                    u.LoggedAt
                FROM JobPartsUsed u
                INNER JOIN ServiceJobs j ON u.ServiceJobId = j.ServiceJobId
                INNER JOIN InventoryParts p ON u.PartId = p.PartId
                WHERE u.TechnicianId = @TechId
                ORDER BY u.LoggedAt DESC";
            return await ExecuteQueryAsync(sql, new SqlParameter("@TechId", technicianId));
        }

        public async Task<DataTable> GetTechnicianCommissionsGridAsync(int technicianId)
        {
            const string sql = @"
                SELECT 
                    j.JobCode,
                    a.AppointmentCode,
                    c.CustomerName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    j.LaborCost,
                    j.CommissionAmount,
                    j.JobStatus,
                    j.Remarks
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                WHERE j.TechnicianId = @TechId
                ORDER BY a.AppointmentDate DESC";
            return await ExecuteQueryAsync(sql, new SqlParameter("@TechId", technicianId));
        }

        public async Task<(int CompletedCount, decimal TotalCommission, int ActiveCount)> GetTechnicianCommissionsSummaryAsync(int technicianId)
        {
            const string sql = @"
                SELECT 
                    ISNULL(SUM(CASE WHEN JobStatus = 'Completed' THEN 1 ELSE 0 END), 0) AS CompletedCount,
                    ISNULL(SUM(CASE WHEN JobStatus = 'Completed' THEN CommissionAmount ELSE 0 END), 0.0) AS TotalCommission,
                    ISNULL(SUM(CASE WHEN JobStatus != 'Completed' THEN 1 ELSE 0 END), 0) AS ActiveCount
                FROM ServiceJobs
                WHERE TechnicianId = @TechId";
            var table = await ExecuteQueryAsync(sql, new SqlParameter("@TechId", technicianId));
            if (table.Rows.Count > 0)
            {
                var row = table.Rows[0];
                return (Convert.ToInt32(row["CompletedCount"]), Convert.ToDecimal(row["TotalCommission"]), Convert.ToInt32(row["ActiveCount"]));
            }
            return (0, 0m, 0);
        }

        // ==========================================
        // Manager Operational Methods
        // ==========================================

        public async Task<DataTable> GetActiveCustomersListAsync()
        {
            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    const string sqlC = @"
                        SELECT CustomerId, CustomerCode, CustomerName, ContactNumber, Address, Category
                        FROM Customers
                        WHERE ISNULL(IsActive, 1) = 1 AND BranchId = @BId
                        ORDER BY CustomerName ASC";
                    return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
                }
            }

            const string sql = @"
                SELECT CustomerId, CustomerCode, CustomerName, ContactNumber, Address, Category
                FROM Customers
                WHERE ISNULL(IsActive, 1) = 1
                ORDER BY CustomerName ASC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task<DataTable> GetTechniciansBySpecialtyAsync(string specialty)
        {
            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    const string sqlC = @"
                        SELECT TechnicianId, FullName, Specialization, ContactNumber, Status
                        FROM Technicians
                        WHERE Specialization = @Spec AND Status = 'Active' AND BranchId = @BId
                        ORDER BY FullName ASC";
                    return await ExecuteQueryAsync(sqlC, new SqlParameter("@Spec", specialty), new SqlParameter("@BId", filterBranch.Value));
                }
            }

            const string sql = @"
                SELECT TechnicianId, FullName, Specialization, ContactNumber, Status
                FROM Technicians
                WHERE Specialization = @Spec AND Status = 'Active'
                ORDER BY FullName ASC";
            return await ExecuteQueryAsync(sql, new SqlParameter("@Spec", specialty));
        }

        public async Task<bool> IsTechnicianDoubleBookedAsync(int technicianId, DateTime scheduledDate, int? excludeAppointmentId = null)
        {
            DateTime windowStart = scheduledDate.AddMinutes(-59);
            DateTime windowEnd = scheduledDate.AddMinutes(59);

            string sql = @"
                SELECT COUNT(*) 
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                WHERE j.TechnicianId = @TechId 
                  AND a.AppointmentDate BETWEEN @Start AND @End
                  AND j.JobStatus NOT IN ('Completed', 'Cancelled')" +
                  (excludeAppointmentId.HasValue ? " AND j.AppointmentId <> @ExcludeAptId" : "");

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@TechId", technicianId),
                new SqlParameter("@Start", windowStart),
                new SqlParameter("@End", windowEnd)
            };
            if (excludeAppointmentId.HasValue)
            {
                parameters.Add(new SqlParameter("@ExcludeAptId", excludeAppointmentId.Value));
            }

            var count = await ExecuteScalarAsync(sql, parameters.ToArray());
            return Convert.ToInt32(count) > 0;
        }

        public async Task<DataTable> GetPendingBookedAppointmentsForJobsAsync()
        {
            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                string sqlC = @"
                    SELECT 
                        a.AppointmentId,
                        a.AppointmentCode,
                        a.CustomerId,
                        c.CustomerCode,
                        c.CustomerName,
                        c.Address,
                        a.ServiceType,
                        a.AppointmentDate,
                        a.TechnicianId,
                        a.Notes,
                        a.Status
                    FROM ServiceAppointments a
                    INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                    WHERE a.Status IN ('Pending', 'Confirmed', 'Awaiting Confirmation', 'New')
                      AND ISNULL(a.IsActive, 1) = 1
                      AND NOT EXISTS (
                          SELECT 1 FROM ServiceJobs j
                          WHERE j.AppointmentId = a.AppointmentId AND ISNULL(j.IsActive, 1) = 1
                      )"
                    + (filterBranch.HasValue ? " AND ISNULL(a.BranchId, c.BranchId) = @BId" : "")
                    + " ORDER BY a.AppointmentId DESC";

                if (filterBranch.HasValue)
                    return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
                return await ExecuteQueryAsync(sqlC);
            }

            const string sql = @"
                SELECT 
                    a.AppointmentId,
                    a.AppointmentCode,
                    a.CustomerId,
                    c.CustomerCode,
                    c.CustomerName,
                    c.Address,
                    a.ServiceType,
                    a.AppointmentDate,
                    a.TechnicianId,
                    a.Notes,
                    a.Status
                FROM ServiceAppointments a
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                WHERE a.Status IN ('Pending', 'Confirmed', 'Awaiting Confirmation', 'New')
                  AND ISNULL(a.IsActive, 1) = 1
                  AND NOT EXISTS (
                      SELECT 1 FROM ServiceJobs j
                      WHERE j.AppointmentId = a.AppointmentId AND ISNULL(j.IsActive, 1) = 1
                  )
                ORDER BY a.AppointmentId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task<string> AssignExistingAppointmentJobAsync(int appointmentId, int customerId, string serviceType, int technicianId, DateTime scheduledDate, string priority, string notes)
        {
            decimal laborCost = serviceType == "Installation" ? 3500.00m : serviceType == "Repair" ? 2500.00m : 1800.00m;
            decimal commission = Math.Round(laborCost * 0.05m, 2);
            string finalRemarks = string.IsNullOrWhiteSpace(notes) ? "Job scheduled and assigned by manager." : notes.Trim();

            if (IsTenantC())
            {
                var branchInfo = GetEffectiveBranchForInsert();
                int? branchId = branchInfo.Item1;
                string branchName = branchInfo.Item2;

                // Prefer the appointment's own BranchId/BranchName if already assigned, otherwise use current session branch
                var aptBranchDt = await ExecuteQueryAsync(
                    "SELECT BranchId, BranchName FROM ServiceAppointments WHERE AppointmentId = @AptId",
                    new SqlParameter("@AptId", appointmentId));
                if (aptBranchDt.Rows.Count > 0 && aptBranchDt.Rows[0]["BranchId"] != DBNull.Value)
                {
                    branchId = Convert.ToInt32(aptBranchDt.Rows[0]["BranchId"]);
                    if (aptBranchDt.Rows[0]["BranchName"] != DBNull.Value && !string.IsNullOrWhiteSpace(Convert.ToString(aptBranchDt.Rows[0]["BranchName"])))
                    {
                        branchName = Convert.ToString(aptBranchDt.Rows[0]["BranchName"]);
                    }
                }

                const string updateAptSqlC = @"
                    UPDATE ServiceAppointments
                    SET CustomerId = @CustomerId,
                        TechnicianId = @TechId,
                        ServiceType = @ServiceType,
                        AppointmentDate = @ScheduledDate,
                        Notes = @Notes,
                        Status = 'Confirmed',
                        BranchId = ISNULL(BranchId, @BId),
                        BranchName = ISNULL(BranchName, @BName)
                    WHERE AppointmentId = @AppointmentId;";

                int aptUpdated = await ExecuteNonQueryAsync(updateAptSqlC,
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@ServiceType", serviceType),
                    new SqlParameter("@ScheduledDate", scheduledDate),
                    new SqlParameter("@Notes", (object)notes ?? DBNull.Value),
                    new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                    new SqlParameter("@BName", (object)branchName ?? DBNull.Value),
                    new SqlParameter("@AppointmentId", appointmentId));

                if (aptUpdated <= 0)
                    throw new InvalidOperationException("Booked appointment #" + appointmentId + " could not be found in the database.");

                var existingJobObj = await ExecuteScalarAsync("SELECT JobCode FROM ServiceJobs WHERE AppointmentId = @AptId",
                    new SqlParameter("@AptId", appointmentId));

                string jobCode;
                if (existingJobObj != null && existingJobObj != DBNull.Value)
                {
                    jobCode = Convert.ToString(existingJobObj);
                    const string updateJobSqlC = @"
                        UPDATE ServiceJobs
                        SET TechnicianId = @TechId,
                            Priority = @Priority,
                            LaborCost = @LaborCost,
                            CommissionAmount = @Commission,
                            Remarks = @Remarks,
                            JobStatus = 'Assigned',
                            BranchId = ISNULL(BranchId, @BId),
                            BranchName = ISNULL(BranchName, @BName),
                            IsActive = 1
                        WHERE AppointmentId = @AptId;";

                    int updated = await ExecuteNonQueryAsync(updateJobSqlC,
                        new SqlParameter("@TechId", technicianId),
                        new SqlParameter("@Priority", priority),
                        new SqlParameter("@LaborCost", laborCost),
                        new SqlParameter("@Commission", commission),
                        new SqlParameter("@Remarks", finalRemarks),
                        new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchName ?? DBNull.Value),
                        new SqlParameter("@AptId", appointmentId));

                    if (updated <= 0)
                        throw new InvalidOperationException("Failed to update existing service job for appointment #" + appointmentId + ".");
                }
                else
                {
                    var aptCodeObj = await ExecuteScalarAsync("SELECT AppointmentCode FROM ServiceAppointments WHERE AppointmentId = @AptId",
                        new SqlParameter("@AptId", appointmentId));
                    string aptCode = Convert.ToString(aptCodeObj);
                    if (string.IsNullOrEmpty(aptCode))
                    {
                        var rnd = new Random();
                        aptCode = "APT-2026-" + rnd.Next(10000, 99999);
                    }
                    jobCode = aptCode.StartsWith("APT-") ? "JOB-" + aptCode.Substring(4) : ("JOB-2026-" + appointmentId);

                    const string insertJobSqlC = @"
                        INSERT INTO ServiceJobs (JobCode, AppointmentId, TechnicianId, JobStatus, Priority, LaborCost, CommissionAmount, Remarks, BranchId, BranchName, IsActive, CreatedAt)
                        VALUES (@JobCode, @AptId, @TechId, 'Assigned', @Priority, @LaborCost, @Commission, @Remarks, @BId, @BName, 1, GETDATE());";

                    int inserted = await ExecuteNonQueryAsync(insertJobSqlC,
                        new SqlParameter("@JobCode", jobCode),
                        new SqlParameter("@AptId", appointmentId),
                        new SqlParameter("@TechId", technicianId),
                        new SqlParameter("@Priority", priority),
                        new SqlParameter("@LaborCost", laborCost),
                        new SqlParameter("@Commission", commission),
                        new SqlParameter("@Remarks", finalRemarks),
                        new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchName ?? DBNull.Value));

                    if (inserted <= 0)
                        throw new InvalidOperationException("Failed to insert service job into ServiceJobs table.");
                }

                return jobCode;
            }
            else
            {
                const string updateAptSql = @"
                    UPDATE ServiceAppointments
                    SET CustomerId = @CustomerId,
                        TechnicianId = @TechId,
                        ServiceType = @ServiceType,
                        AppointmentDate = @ScheduledDate,
                        Notes = @Notes,
                        Status = 'Confirmed'
                    WHERE AppointmentId = @AppointmentId;";

                int aptUpdated = await ExecuteNonQueryAsync(updateAptSql,
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@ServiceType", serviceType),
                    new SqlParameter("@ScheduledDate", scheduledDate),
                    new SqlParameter("@Notes", (object)notes ?? DBNull.Value),
                    new SqlParameter("@AppointmentId", appointmentId));

                if (aptUpdated <= 0)
                    throw new InvalidOperationException("Booked appointment #" + appointmentId + " could not be found in the database.");

                var existingJobObj = await ExecuteScalarAsync("SELECT JobCode FROM ServiceJobs WHERE AppointmentId = @AptId",
                    new SqlParameter("@AptId", appointmentId));

                string jobCode;
                if (existingJobObj != null && existingJobObj != DBNull.Value)
                {
                    jobCode = Convert.ToString(existingJobObj);
                    const string updateJobSql = @"
                        UPDATE ServiceJobs
                        SET TechnicianId = @TechId,
                            Priority = @Priority,
                            LaborCost = @LaborCost,
                            CommissionAmount = @Commission,
                            Remarks = @Remarks,
                            JobStatus = 'Assigned',
                            IsActive = 1
                        WHERE AppointmentId = @AptId;";

                    int updated = await ExecuteNonQueryAsync(updateJobSql,
                        new SqlParameter("@TechId", technicianId),
                        new SqlParameter("@Priority", priority),
                        new SqlParameter("@LaborCost", laborCost),
                        new SqlParameter("@Commission", commission),
                        new SqlParameter("@Remarks", finalRemarks),
                        new SqlParameter("@AptId", appointmentId));

                    if (updated <= 0)
                        throw new InvalidOperationException("Failed to update existing service job for appointment #" + appointmentId + ".");
                }
                else
                {
                    var aptCodeObj = await ExecuteScalarAsync("SELECT AppointmentCode FROM ServiceAppointments WHERE AppointmentId = @AptId",
                        new SqlParameter("@AptId", appointmentId));
                    string aptCode = Convert.ToString(aptCodeObj);
                    if (string.IsNullOrEmpty(aptCode))
                    {
                        var rnd = new Random();
                        aptCode = "APT-2026-" + rnd.Next(10000, 99999);
                    }
                    jobCode = aptCode.StartsWith("APT-") ? "JOB-" + aptCode.Substring(4) : ("JOB-2026-" + appointmentId);

                    const string insertJobSql = @"
                        INSERT INTO ServiceJobs (JobCode, AppointmentId, TechnicianId, JobStatus, Priority, LaborCost, CommissionAmount, Remarks, IsActive, CreatedAt)
                        VALUES (@JobCode, @AptId, @TechId, 'Assigned', @Priority, @LaborCost, @Commission, @Remarks, 1, GETDATE());";

                    int inserted = await ExecuteNonQueryAsync(insertJobSql,
                        new SqlParameter("@JobCode", jobCode),
                        new SqlParameter("@AptId", appointmentId),
                        new SqlParameter("@TechId", technicianId),
                        new SqlParameter("@Priority", priority),
                        new SqlParameter("@LaborCost", laborCost),
                        new SqlParameter("@Commission", commission),
                        new SqlParameter("@Remarks", finalRemarks));

                    if (inserted <= 0)
                        throw new InvalidOperationException("Failed to insert service job into ServiceJobs table.");
                }

                return jobCode;
            }
        }

        public async Task<string> CreateAndAssignServiceJobAsync(int customerId, string serviceType, int technicianId, DateTime scheduledDate, string priority, string notes)
        {
            var rnd = new Random();
            int codeSuffix = rnd.Next(10000, 99999);
            string aptCode = "APT-2026-" + codeSuffix;
            string jobCode = "JOB-2026-" + codeSuffix;

            decimal laborCost = serviceType == "Installation" ? 3500.00m : serviceType == "Repair" ? 2500.00m : 1800.00m;
            decimal commission = Math.Round(laborCost * 0.05m, 2);
            string finalRemarks = string.IsNullOrWhiteSpace(notes) ? "Job scheduled and assigned by manager." : notes.Trim();

            int appointmentId;
            if (IsTenantC())
            {
                var branchInfo = GetEffectiveBranchForInsert();
                const string insertAptSql = @"
                    INSERT INTO ServiceAppointments (CustomerId, TechnicianId, AppointmentCode, ServiceType, AppointmentDate, Status, Notes, AirconBrand, AirconModel, AirconHorsePower, AirconType, BranchId, BranchName, IsActive, CreatedAt)
                    VALUES (@CustomerId, @TechId, @AptCode, @ServiceType, @ScheduledDate, 'Confirmed', @Notes, 'Carrier', 'Inverter Split', '1.5 HP', 'Split', @BId, @BName, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var aptIdObj = await ExecuteScalarAsync(insertAptSql,
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@AptCode", aptCode),
                    new SqlParameter("@ServiceType", serviceType),
                    new SqlParameter("@ScheduledDate", scheduledDate),
                    new SqlParameter("@Notes", (object)notes ?? DBNull.Value),
                    new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                    new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));

                appointmentId = Convert.ToInt32(aptIdObj);
                if (appointmentId <= 0)
                    throw new InvalidOperationException("Failed to create service appointment record.");

                const string insertJobSql = @"
                    INSERT INTO ServiceJobs (JobCode, AppointmentId, TechnicianId, JobStatus, Priority, LaborCost, CommissionAmount, Remarks, BranchId, BranchName, IsActive, CreatedAt)
                    VALUES (@JobCode, @AptId, @TechId, 'Assigned', @Priority, @LaborCost, @Commission, @Remarks, @BId, @BName, 1, GETDATE());";

                int inserted = await ExecuteNonQueryAsync(insertJobSql,
                    new SqlParameter("@JobCode", jobCode),
                    new SqlParameter("@AptId", appointmentId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@Priority", priority),
                    new SqlParameter("@LaborCost", laborCost),
                    new SqlParameter("@Commission", commission),
                    new SqlParameter("@Remarks", finalRemarks),
                    new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                    new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));

                if (inserted <= 0)
                    throw new InvalidOperationException("Failed to insert service job into ServiceJobs table.");
            }
            else
            {
                const string insertAptSql = @"
                    INSERT INTO ServiceAppointments (CustomerId, TechnicianId, AppointmentCode, ServiceType, AppointmentDate, Status, Notes, AirconBrand, AirconModel, AirconHorsePower, AirconType, IsActive, CreatedAt)
                    VALUES (@CustomerId, @TechId, @AptCode, @ServiceType, @ScheduledDate, 'Confirmed', @Notes, 'Carrier', 'Inverter Split', '1.5 HP', 'Split', 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var aptIdObj = await ExecuteScalarAsync(insertAptSql,
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@AptCode", aptCode),
                    new SqlParameter("@ServiceType", serviceType),
                    new SqlParameter("@ScheduledDate", scheduledDate),
                    new SqlParameter("@Notes", (object)notes ?? DBNull.Value));

                appointmentId = Convert.ToInt32(aptIdObj);
                if (appointmentId <= 0)
                    throw new InvalidOperationException("Failed to create service appointment record.");

                const string insertJobSql = @"
                    INSERT INTO ServiceJobs (JobCode, AppointmentId, TechnicianId, JobStatus, Priority, LaborCost, CommissionAmount, Remarks, IsActive, CreatedAt)
                    VALUES (@JobCode, @AptId, @TechId, 'Assigned', @Priority, @LaborCost, @Commission, @Remarks, 1, GETDATE());";

                int inserted = await ExecuteNonQueryAsync(insertJobSql,
                    new SqlParameter("@JobCode", jobCode),
                    new SqlParameter("@AptId", appointmentId),
                    new SqlParameter("@TechId", technicianId),
                    new SqlParameter("@Priority", priority),
                    new SqlParameter("@LaborCost", laborCost),
                    new SqlParameter("@Commission", commission),
                    new SqlParameter("@Remarks", finalRemarks));

                if (inserted <= 0)
                    throw new InvalidOperationException("Failed to insert service job into ServiceJobs table.");
            }

            return jobCode;
        }

        public async Task<DataTable> GetDispatchableJobsAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sqlA = @"
                    SELECT 
                        j.ServiceJobId,
                        j.JobCode,
                        a.AppointmentCode,
                        c.CustomerName,
                        c.Address AS CustomerAddress,
                        c.ContactNumber AS CustomerPhone,
                        a.ServiceType,
                        a.AppointmentDate AS ScheduledDate,
                        ISNULL(t.FullName, 'Unassigned') AS CurrentTechnician,
                        j.TechnicianId,
                        j.JobStatus,
                        j.Priority,
                        j.Remarks
                    FROM ServiceJobs j
                    INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                    INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                    LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                    WHERE ISNULL(j.IsActive, 1) = 1
                    ORDER BY j.ServiceJobId DESC";
                return await ExecuteQueryAsync(sqlA);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sql = @"
                SELECT 
                    j.ServiceJobId,
                    j.JobCode,
                    a.AppointmentCode,
                    c.CustomerName,
                    c.Address AS CustomerAddress,
                    c.ContactNumber AS CustomerPhone,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    ISNULL(t.FullName, 'Unassigned') AS CurrentTechnician,
                    j.TechnicianId,
                    j.JobStatus,
                    j.Priority,
                    j.Remarks,
                    ISNULL(j.BranchId, a.BranchId) AS BranchId,
                    ISNULL(j.BranchName, a.BranchName) AS BranchName
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                WHERE ISNULL(j.IsActive, 1) = 1 "
                + (filterBranch.HasValue ? "AND ISNULL(j.BranchId, a.BranchId) = @BId " : "")
                + "ORDER BY j.ServiceJobId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sql, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sql);
        }

        public async Task DispatchTechnicianAsync(int serviceJobId, int technicianId, string dispatchInstructions)
        {
            const string sql = @"
                UPDATE ServiceJobs
                SET TechnicianId = @TechId, 
                    JobStatus = 'Dispatched', 
                    Remarks = CASE 
                        WHEN @Remarks IS NOT NULL AND LEN(@Remarks) > 0 THEN @Remarks 
                        ELSE 'Dispatched to technician. Awaiting travel acknowledgment.' 
                    END
                WHERE ServiceJobId = @JobId;

                UPDATE ServiceAppointments
                SET TechnicianId = @TechId,
                    Status = 'Confirmed'
                WHERE AppointmentId = (SELECT AppointmentId FROM ServiceJobs WHERE ServiceJobId = @JobId);";

            await ExecuteNonQueryAsync(sql,
                new SqlParameter("@JobId", serviceJobId),
                new SqlParameter("@TechId", technicianId),
                new SqlParameter("@Remarks", (object)dispatchInstructions ?? DBNull.Value));
        }

        public async Task<DataTable> GetLiveJobStatusAsync(string statusFilter, int? technicianId, string search)
        {
            string sql = @"
                SELECT 
                    j.ServiceJobId,
                    j.JobCode,
                    a.AppointmentCode,
                    c.CustomerName,
                    c.Address AS CustomerAddress,
                    c.ContactNumber AS CustomerPhone,
                    ISNULL(t.FullName, 'Unassigned') AS TechnicianName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    j.Priority,
                    j.JobStatus,
                    j.LaborCost,
                    j.CommissionAmount,
                    j.Remarks,
                    j.CreatedAt
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                WHERE ISNULL(j.IsActive, 1) = 1";

            var parameters = new List<SqlParameter>();

            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    sql += " AND ISNULL(j.BranchId, a.BranchId) = @BId";
                    parameters.Add(new SqlParameter("@BId", filterBranch.Value));
                }
            }

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                sql += " AND j.JobStatus = @Status";
                parameters.Add(new SqlParameter("@Status", statusFilter));
            }

            if (technicianId.HasValue && technicianId.Value > 0)
            {
                sql += " AND j.TechnicianId = @TechId";
                parameters.Add(new SqlParameter("@TechId", technicianId.Value));
            }

            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (j.JobCode LIKE @Search OR c.CustomerName LIKE @Search OR c.Address LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }

            sql += " ORDER BY j.ServiceJobId DESC";

            return await ExecuteQueryAsync(sql, parameters.ToArray());
        }

        public async Task<DataTable> GetCommissionTrackingDataAsync(int? technicianId)
        {
            string sql = @"
                SELECT 
                    j.ServiceJobId,
                    j.JobCode,
                    t.FullName AS TechnicianName,
                    t.Specialization,
                    c.CustomerName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    j.LaborCost,
                    j.CommissionAmount,
                    j.JobStatus,
                    j.Remarks
                FROM ServiceJobs j
                INNER JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                WHERE ISNULL(j.IsActive, 1) = 1";

            var parameters = new List<SqlParameter>();

            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    sql += " AND ISNULL(j.BranchId, a.BranchId) = @BId";
                    parameters.Add(new SqlParameter("@BId", filterBranch.Value));
                }
            }

            if (technicianId.HasValue && technicianId.Value > 0)
            {
                sql += " AND j.TechnicianId = @TechId";
                parameters.Add(new SqlParameter("@TechId", technicianId.Value));
            }

            sql += " ORDER BY j.ServiceJobId DESC";

            return await ExecuteQueryAsync(sql, parameters.ToArray());
        }

        public async Task<(int CompletedCount, decimal TotalCommission, decimal AvgCommission)> GetCommissionTrackingSummaryAsync(int? technicianId)
        {
            string sql = @"
                SELECT 
                    ISNULL(SUM(CASE WHEN j.JobStatus = 'Completed' THEN 1 ELSE 0 END), 0) AS CompletedCount,
                    ISNULL(SUM(CASE WHEN j.JobStatus = 'Completed' THEN j.CommissionAmount ELSE 0 END), 0.0) AS TotalCommission,
                    ISNULL(AVG(CASE WHEN j.JobStatus = 'Completed' THEN j.CommissionAmount ELSE NULL END), 0.0) AS AvgCommission
                FROM ServiceJobs j
                LEFT JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                WHERE ISNULL(j.IsActive, 1) = 1";

            var parameters = new List<SqlParameter>();

            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    sql += " AND ISNULL(j.BranchId, a.BranchId) = @BId";
                    parameters.Add(new SqlParameter("@BId", filterBranch.Value));
                }
            }

            if (technicianId.HasValue && technicianId.Value > 0)
            {
                sql += " AND j.TechnicianId = @TechId";
                parameters.Add(new SqlParameter("@TechId", technicianId.Value));
            }

            var table = await ExecuteQueryAsync(sql, parameters.ToArray());
            if (table.Rows.Count > 0)
            {
                var row = table.Rows[0];
                return (
                    Convert.ToInt32(row["CompletedCount"]),
                    Convert.ToDecimal(row["TotalCommission"]),
                    Convert.ToDecimal(row["AvgCommission"])
                );
            }

            return (0, 0m, 0m);
        }

        public async Task RestockInventoryPartAsync(int partId, int quantityToAdd)
        {
            if (quantityToAdd <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            const string sql = @"
                UPDATE InventoryParts
                SET StockQuantity = StockQuantity + @Qty
                WHERE PartId = @PartId";

            int updated = await ExecuteNonQueryAsync(sql,
                new SqlParameter("@Qty", quantityToAdd),
                new SqlParameter("@PartId", partId));

            if (updated <= 0)
                throw new InvalidOperationException("Inventory part #" + partId + " could not be found.");
        }

        public async Task<int> AddInventoryPartAsync(string partCode, string partName, string category, decimal unitPrice, int stockQty, int reorderPoint, int? branchId = null, string branchName = null)
        {
            const string checkSql = "SELECT COUNT(*) FROM InventoryParts WHERE PartCode = @Code";
            var existingCount = Convert.ToInt32(await ExecuteScalarAsync(checkSql, new SqlParameter("@Code", partCode)));
            if (existingCount > 0)
            {
                throw new InvalidOperationException(string.Format("An inventory part with SKU/Code '{0}' already exists.", partCode));
            }

            if (!IsTenantC())
            {
                const string insertSqlA = @"
                    INSERT INTO InventoryParts (PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, CreatedAt)
                    VALUES (@Code, @Name, @Category, @UnitPrice, @Stock, @Reorder, 1, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var idObjA = await ExecuteScalarAsync(insertSqlA,
                    new SqlParameter("@Code", partCode),
                    new SqlParameter("@Name", partName),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@UnitPrice", unitPrice),
                    new SqlParameter("@Stock", stockQty),
                    new SqlParameter("@Reorder", reorderPoint));

                return Convert.ToInt32(idObjA);
            }

            var branchInfo = GetEffectiveBranchForInsert(branchId, branchName);
            const string insertSql = @"
                INSERT INTO InventoryParts (PartCode, PartName, Category, UnitPrice, StockQuantity, ReorderPoint, IsActive, BranchId, BranchName, CreatedAt)
                VALUES (@Code, @Name, @Category, @UnitPrice, @Stock, @Reorder, 1, @BId, @BName, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var newIdObj = await ExecuteScalarAsync(insertSql,
                new SqlParameter("@Code", partCode),
                new SqlParameter("@Name", partName),
                new SqlParameter("@Category", category),
                new SqlParameter("@UnitPrice", unitPrice),
                new SqlParameter("@Stock", stockQty),
                new SqlParameter("@Reorder", reorderPoint),
                new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));

            return Convert.ToInt32(newIdObj);
        }

        public async Task<DataTable> GetAllServiceJobsForPriorityAsync()
        {
            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                string sqlC = @"
                    SELECT 
                        j.ServiceJobId,
                        j.JobCode,
                        c.CustomerName,
                        c.Address AS CustomerAddress,
                        ISNULL(t.FullName, 'Unassigned') AS TechnicianName,
                        a.ServiceType,
                        a.AppointmentDate AS ScheduledDate,
                        j.Priority,
                        j.JobStatus,
                        j.Remarks
                    FROM ServiceJobs j
                    INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                    INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                    LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                    WHERE ISNULL(j.IsActive, 1) = 1 "
                    + (filterBranch.HasValue ? "AND ISNULL(j.BranchId, a.BranchId) = @BId " : "")
                    + "ORDER BY j.ServiceJobId DESC";

                if (filterBranch.HasValue)
                    return await ExecuteQueryAsync(sqlC, new SqlParameter("@BId", filterBranch.Value));
                return await ExecuteQueryAsync(sqlC);
            }

            const string sql = @"
                SELECT 
                    j.ServiceJobId,
                    j.JobCode,
                    c.CustomerName,
                    c.Address AS CustomerAddress,
                    ISNULL(t.FullName, 'Unassigned') AS TechnicianName,
                    a.ServiceType,
                    a.AppointmentDate AS ScheduledDate,
                    j.Priority,
                    j.JobStatus,
                    j.Remarks
                FROM ServiceJobs j
                INNER JOIN ServiceAppointments a ON j.AppointmentId = a.AppointmentId
                INNER JOIN Customers c ON a.CustomerId = c.CustomerId
                LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId
                WHERE ISNULL(j.IsActive, 1) = 1
                ORDER BY j.ServiceJobId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task UpdateJobPriorityAsync(int serviceJobId, string newPriority)
        {
            const string sql = @"
                UPDATE ServiceJobs
                SET Priority = @Priority
                WHERE ServiceJobId = @JobId";

            await ExecuteNonQueryAsync(sql,
                new SqlParameter("@Priority", newPriority),
                new SqlParameter("@JobId", serviceJobId));
        }

        public async Task<DataTable> GetCategorizedCustomersAsync(string categoryFilter, string search)
        {
            string sql = @"
                SELECT 
                    CustomerId,
                    CustomerCode,
                    CustomerName,
                    Category,
                    ContactNumber,
                    EmailAddress,
                    Address,
                    LoyaltyPoints,
                    CreatedAt
                FROM Customers
                WHERE ISNULL(IsActive, 1) = 1";

            var parameters = new List<SqlParameter>();

            if (IsTenantC())
            {
                int? filterBranch = GetEffectiveBranchFilter();
                if (filterBranch.HasValue)
                {
                    sql += " AND BranchId = @BId";
                    parameters.Add(new SqlParameter("@BId", filterBranch.Value));
                }
            }

            if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
            {
                sql += " AND Category = @Cat";
                parameters.Add(new SqlParameter("@Cat", categoryFilter));
            }

            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (CustomerCode LIKE @Search OR CustomerName LIKE @Search OR ContactNumber LIKE @Search OR Address LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }

            sql += " ORDER BY CustomerId DESC";

            return await ExecuteQueryAsync(sql, parameters.ToArray());
        }

        public async Task UpdateCustomerCategoryAsync(int customerId, string newCategory)
        {
            const string sql = @"
                UPDATE Customers
                SET Category = @Category
                WHERE CustomerId = @CustomerId";

            await ExecuteNonQueryAsync(sql,
                new SqlParameter("@Category", newCategory),
                new SqlParameter("@CustomerId", customerId));
        }

        public async Task DeleteTechnicianAsync(int id)
        {
            const string sql = @"
                DELETE FROM Users WHERE TechnicianId = @Id;
                DELETE FROM Technicians WHERE TechnicianId = @Id;";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Staff Profile Management (Receptionists, Managers)
        // ==========================================
        public async Task<DataTable> GetStaffUsersByRoleAsync(string role)
        {
            if (!IsTenantC())
            {
                const string sql = @"
                    SELECT 
                        UserId, 
                        ISNULL(FullName, Username) AS FullName, 
                        Username, 
                        ISNULL(Email, '') AS Email, 
                        ISNULL(ContactNumber, '') AS ContactNumber, 
                        CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                        CreatedAt
                    FROM Users 
                    WHERE Role = @Role
                    ORDER BY UserId DESC";
                return await ExecuteQueryAsync(sql, new SqlParameter("@Role", role));
            }

            int? filterBranch = GetEffectiveBranchFilter();
            string sqlC = @"
                SELECT 
                    UserId, 
                    ISNULL(FullName, Username) AS FullName, 
                    Username, 
                    ISNULL(Email, '') AS Email, 
                    ISNULL(ContactNumber, '') AS ContactNumber, 
                    CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                    BranchId,
                    ISNULL(BranchName, 'Unassigned') AS BranchName,
                    CreatedAt
                FROM Users 
                WHERE Role = @Role "
                + (filterBranch.HasValue ? "AND BranchId = @BId " : "")
                + "ORDER BY UserId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@Role", role), new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sqlC, new SqlParameter("@Role", role));
        }

        public async Task SaveStaffUserAsync(int? userId, string fullName, string username, string password, string email, string phone, string status, string role, int? branchId = null, string branchName = null)
        {
            bool isActive = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase);
            string tenant = SessionContext.CurrentAccount?.TenantName ?? "TenantA";

            if (userId.HasValue && userId.Value > 0)
            {
                // Update
                if (!IsTenantC())
                {
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        const string sql = @"
                            UPDATE Users 
                            SET FullName = @FullName, Username = @Username, Password = @Password, 
                                Email = @Email, ContactNumber = @Phone, IsActive = @IsActive 
                            WHERE UserId = @Id";
                        await ExecuteNonQueryAsync(sql,
                            new SqlParameter("@Id", userId.Value),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Username", username.Trim()),
                            new SqlParameter("@Password", SecurityHelper.HashPassword(password.Trim())),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive));
                    }
                    else
                    {
                        const string sql = @"
                            UPDATE Users 
                            SET FullName = @FullName, Username = @Username, 
                                Email = @Email, ContactNumber = @Phone, IsActive = @IsActive 
                            WHERE UserId = @Id";
                        await ExecuteNonQueryAsync(sql,
                            new SqlParameter("@Id", userId.Value),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Username", username.Trim()),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive));
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        const string sql = @"
                            UPDATE Users 
                            SET FullName = @FullName, Username = @Username, Password = @Password, 
                                Email = @Email, ContactNumber = @Phone, IsActive = @IsActive,
                                BranchId = @BId, BranchName = @BName
                            WHERE UserId = @Id";
                        await ExecuteNonQueryAsync(sql,
                            new SqlParameter("@Id", userId.Value),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Username", username.Trim()),
                            new SqlParameter("@Password", SecurityHelper.HashPassword(password.Trim())),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                            new SqlParameter("@BName", (object)branchName ?? DBNull.Value));
                    }
                    else
                    {
                        const string sql = @"
                            UPDATE Users 
                            SET FullName = @FullName, Username = @Username, 
                                Email = @Email, ContactNumber = @Phone, IsActive = @IsActive,
                                BranchId = @BId, BranchName = @BName
                            WHERE UserId = @Id";
                        await ExecuteNonQueryAsync(sql,
                            new SqlParameter("@Id", userId.Value),
                            new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                            new SqlParameter("@Username", username.Trim()),
                            new SqlParameter("@Email", (object)email ?? DBNull.Value),
                            new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                            new SqlParameter("@IsActive", isActive),
                            new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                            new SqlParameter("@BName", (object)branchName ?? DBNull.Value));
                    }
                }
            }
            else
            {
                // Insert New Staff User
                string pass = string.IsNullOrWhiteSpace(password) ? "demo123" : password.Trim();
                if (!IsTenantC())
                {
                    const string sql = @"
                        IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                        BEGIN
                            RAISERROR('Username already exists. Please choose a different username.', 16, 1);
                            RETURN;
                        END;
                        INSERT INTO Users (Username, Password, Role, TenantId, FullName, Email, ContactNumber, IsActive, CreatedAt)
                        VALUES (@Username, @Password, @Role, @TenantId, @FullName, @Email, @Phone, @IsActive, GETDATE());";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Username", username.Trim()),
                        new SqlParameter("@Password", SecurityHelper.HashPassword(pass)),
                        new SqlParameter("@Role", role),
                        new SqlParameter("@TenantId", tenant),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                        new SqlParameter("@IsActive", isActive));
                }
                else
                {
                    const string sql = @"
                        IF EXISTS (SELECT 1 FROM Users WHERE LOWER(Username) = LOWER(@Username))
                        BEGIN
                            RAISERROR('Username already exists. Please choose a different username.', 16, 1);
                            RETURN;
                        END;
                        INSERT INTO Users (Username, Password, Role, TenantId, FullName, Email, ContactNumber, IsActive, CreatedAt, BranchId, BranchName)
                        VALUES (@Username, @Password, @Role, @TenantId, @FullName, @Email, @Phone, @IsActive, GETDATE(), @BId, @BName);";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Username", username.Trim()),
                        new SqlParameter("@Password", SecurityHelper.HashPassword(pass)),
                        new SqlParameter("@Role", role),
                        new SqlParameter("@TenantId", tenant),
                        new SqlParameter("@FullName", (object)fullName ?? DBNull.Value),
                        new SqlParameter("@Email", (object)email ?? DBNull.Value),
                        new SqlParameter("@Phone", (object)phone ?? DBNull.Value),
                        new SqlParameter("@IsActive", isActive),
                        new SqlParameter("@BId", (object)branchId ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchName ?? DBNull.Value));
                }
            }
        }

        public async Task DeleteStaffUserAsync(int userId)
        {
            const string sql = "DELETE FROM Users WHERE UserId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", userId));
        }

        // ==========================================
        // Master CRM / Super Admin Methods
        // ==========================================
        public async Task<DataTable> GetAdminAccountsAsync()
        {
            const string sql = @"
                SELECT 
                    a.AdminAccountId, 
                    a.Username, 
                    a.Password,
                    a.TenantName, 
                    a.Role, 
                    s.SubscriptionPlanId,
                    p.PlanName AS AssignedTier,
                    s.Status AS SubscriptionStatus,
                    a.IsActive, 
                    a.CreatedAt
                FROM AdminAccounts a
                LEFT JOIN TenantSubscriptions s ON a.TenantName = s.TenantName
                LEFT JOIN SubscriptionPlans p ON s.SubscriptionPlanId = p.SubscriptionPlanId
                ORDER BY a.AdminAccountId ASC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveAdminAccountAsync(int? id, string username, string tenantName, string role, bool isActive, string password = null)
        {
            try
            {
                const string ensurePwdLenSql = @"
                    IF OBJECT_ID('AdminAccounts', 'U') IS NOT NULL
                    BEGIN
                        IF COL_LENGTH('AdminAccounts', 'Password') IS NULL
                            ALTER TABLE AdminAccounts ADD Password NVARCHAR(255) NULL;
                        ELSE IF COL_LENGTH('AdminAccounts', 'Password') < 510
                            ALTER TABLE AdminAccounts ALTER COLUMN Password NVARCHAR(255) NULL;
                    END";
                await ExecuteNonQueryAsync(ensurePwdLenSql);
            }
            catch { }

            if (id.HasValue && id.Value > 0)
            {
                if (!string.IsNullOrWhiteSpace(password))
                {
                    const string sql = @"
                        UPDATE AdminAccounts
                        SET Username = @Username, Password = @Password, TenantName = @Tenant, Role = @Role, IsActive = @IsActive
                        WHERE AdminAccountId = @Id";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Id", id.Value),
                        new SqlParameter("@Username", (object)username ?? DBNull.Value),
                        new SqlParameter("@Password", SecurityHelper.HashPassword(password)),
                        new SqlParameter("@Tenant", (object)tenantName ?? DBNull.Value),
                        new SqlParameter("@Role", (object)role ?? "Admin"),
                        new SqlParameter("@IsActive", isActive));
                }
                else
                {
                    const string sql = @"
                        UPDATE AdminAccounts
                        SET Username = @Username, TenantName = @Tenant, Role = @Role, IsActive = @IsActive
                        WHERE AdminAccountId = @Id";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Id", id.Value),
                        new SqlParameter("@Username", (object)username ?? DBNull.Value),
                        new SqlParameter("@Tenant", (object)tenantName ?? DBNull.Value),
                        new SqlParameter("@Role", (object)role ?? "Admin"),
                        new SqlParameter("@IsActive", isActive));
                }
            }
            else
            {
                string pwd = string.IsNullOrWhiteSpace(password) ? "demo123" : password;
                const string sql = @"
                    INSERT INTO AdminAccounts (Username, Password, TenantName, Role, IsActive, CreatedAt)
                    VALUES (@Username, @Password, @Tenant, @Role, @IsActive, GETDATE())";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Username", (object)username ?? DBNull.Value),
                    new SqlParameter("@Password", SecurityHelper.HashPassword(pwd)),
                    new SqlParameter("@Tenant", (object)tenantName ?? DBNull.Value),
                    new SqlParameter("@Role", (object)role ?? "Admin"),
                    new SqlParameter("@IsActive", isActive));
            }
        }

        public async Task DeleteAdminAccountAsync(int id)
        {
            const string sql = "DELETE FROM AdminAccounts WHERE AdminAccountId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        public async Task<DataTable> GetSubscriptionPlansAsync()
        {
            const string sql = @"
                SELECT 
                    p.SubscriptionPlanId, 
                    p.PlanName, 
                    p.Description, 
                    p.MonthlyPrice, 
                    p.IsActive,
                    (SELECT COUNT(*) FROM TenantSubscriptions s WHERE s.SubscriptionPlanId = p.SubscriptionPlanId) AS AssignedTenantsCount
                FROM SubscriptionPlans p 
                ORDER BY p.SubscriptionPlanId ASC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveSubscriptionPlanAsync(int? id, string planName, string description, decimal monthlyPrice, bool isActive)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE SubscriptionPlans
                    SET PlanName = @Name, Description = @Desc, MonthlyPrice = @Price, IsActive = @IsActive
                    WHERE SubscriptionPlanId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@Name", (object)planName ?? DBNull.Value),
                    new SqlParameter("@Desc", (object)description ?? DBNull.Value),
                    new SqlParameter("@Price", monthlyPrice),
                    new SqlParameter("@IsActive", isActive));
            }
            else
            {
                const string sql = @"
                    INSERT INTO SubscriptionPlans (PlanName, Description, MonthlyPrice, IsActive)
                    VALUES (@Name, @Desc, @Price, @IsActive)";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Name", (object)planName ?? DBNull.Value),
                    new SqlParameter("@Desc", (object)description ?? DBNull.Value),
                    new SqlParameter("@Price", monthlyPrice),
                    new SqlParameter("@IsActive", isActive));
            }
        }

        public async Task DeleteSubscriptionPlanAsync(int id)
        {
            const string sql = "DELETE FROM SubscriptionPlans WHERE SubscriptionPlanId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        public async Task<DataTable> GetTenantSubscriptionsAsync()
        {
            const string sql = @"
                SELECT 
                    s.TenantSubscriptionId, 
                    s.TenantName, 
                    s.SubscriptionPlanId, 
                    p.PlanName, 
                    p.MonthlyPrice,
                    s.Status, 
                    s.AssignedAt, 
                    s.ExpiresAt
                FROM TenantSubscriptions s
                LEFT JOIN SubscriptionPlans p ON s.SubscriptionPlanId = p.SubscriptionPlanId
                ORDER BY s.TenantSubscriptionId ASC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task AssignTenantSubscriptionAsync(string tenantName, int planId, string status)
        {
            const string checkSql = "SELECT COUNT(*) FROM TenantSubscriptions WHERE TenantName = @Tenant";
            int exists = 0;
            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand(checkSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Tenant", tenantName);
                    exists = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                if (exists > 0)
                {
                    const string updateSql = @"
                        UPDATE TenantSubscriptions
                        SET SubscriptionPlanId = @PlanId, Status = @Status, AssignedAt = GETDATE(), ExpiresAt = DATEADD(month, 1, GETDATE())
                        WHERE TenantName = @Tenant";
                    using (var cmd = new SqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Tenant", tenantName);
                        cmd.Parameters.AddWithValue("@PlanId", planId);
                        cmd.Parameters.AddWithValue("@Status", (object)status ?? "Active");
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
                else
                {
                    const string insertSql = @"
                        INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt, ExpiresAt)
                        VALUES (@Tenant, @PlanId, @Status, GETDATE(), DATEADD(month, 1, GETDATE()))";
                    using (var cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Tenant", tenantName);
                        cmd.Parameters.AddWithValue("@PlanId", planId);
                        cmd.Parameters.AddWithValue("@Status", (object)status ?? "Active");
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        public async Task<DataTable> GetSystemLogsAsync(string tenantFilter = null, string userFilter = null, string actionFilter = null, string searchKeyword = null)
        {
            var whereClauses = new List<string>();
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(tenantFilter) && tenantFilter != "All")
            {
                whereClauses.Add("TenantName = @Tenant");
                parameters.Add(new SqlParameter("@Tenant", tenantFilter));
            }

            if (!string.IsNullOrEmpty(userFilter) && userFilter != "All")
            {
                whereClauses.Add("ActorUsername = @User");
                parameters.Add(new SqlParameter("@User", userFilter));
            }

            if (!string.IsNullOrEmpty(actionFilter) && actionFilter != "All")
            {
                whereClauses.Add("Action = @Action");
                parameters.Add(new SqlParameter("@Action", actionFilter));
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                whereClauses.Add("(Details LIKE @Search OR ActorUsername LIKE @Search OR Action LIKE @Search)");
                parameters.Add(new SqlParameter("@Search", "%" + searchKeyword.Trim() + "%"));
            }

            string sql = "SELECT TOP 200 SystemLogId, ActorUsername, TenantName, Action, Details, OccurredAt FROM SystemLogs";
            if (whereClauses.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", whereClauses);
            }
            sql += " ORDER BY OccurredAt DESC, SystemLogId DESC";

            // Always query MasterCRM database for SystemLogs
            var table = new DataTable();
            string connStr = SessionContext.GetConnectionString("MasterCrm");
            using (var conn = new SqlConnection(connStr))
            {
                await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.CommandTimeout = 30;
                    foreach (var p in parameters)
                    {
                        cmd.Parameters.Add(p);
                    }
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        public async Task<List<string>> GetDistinctLogUsersAsync(string tenantFilter = null)
        {
            var list = new List<string>();
            try
            {
                string sql = "SELECT DISTINCT ActorUsername FROM SystemLogs" +
                    (!string.IsNullOrEmpty(tenantFilter) && tenantFilter != "All" ? " WHERE TenantName = @Tenant" : "") +
                    " ORDER BY ActorUsername ASC";
                string connStr = SessionContext.GetConnectionString("MasterCrm");
                using (var conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        if (!string.IsNullOrEmpty(tenantFilter) && tenantFilter != "All")
                            cmd.Parameters.AddWithValue("@Tenant", tenantFilter);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string u = reader["ActorUsername"]?.ToString();
                                if (!string.IsNullOrEmpty(u) && !list.Contains(u)) list.Add(u);
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public async Task<List<string>> GetDistinctLogActionsAsync(string tenantFilter = null)
        {
            var list = new List<string>();
            try
            {
                string sql = "SELECT DISTINCT Action FROM SystemLogs" +
                    (!string.IsNullOrEmpty(tenantFilter) && tenantFilter != "All" ? " WHERE TenantName = @Tenant" : "") +
                    " ORDER BY Action ASC";
                string connStr = SessionContext.GetConnectionString("MasterCrm");
                using (var conn = new SqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        if (!string.IsNullOrEmpty(tenantFilter) && tenantFilter != "All")
                            cmd.Parameters.AddWithValue("@Tenant", tenantFilter);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string a = reader["Action"]?.ToString();
                                if (!string.IsNullOrEmpty(a) && !list.Contains(a)) list.Add(a);
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static async Task LogSystemActivity(string actorUsername, string tenantName, string action, string details)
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
                            INSERT INTO SystemLogs (ActorUsername, TenantName, Action, Details, OccurredAt)
                            VALUES (@Actor, @Tenant, @Action, @Details, GETDATE())";
                        cmd.Parameters.AddWithValue("@Actor", (object)actorUsername ?? "system");
                        cmd.Parameters.AddWithValue("@Tenant", (object)tenantName ?? "MasterCrm");
                        cmd.Parameters.AddWithValue("@Action", (object)action ?? "General");
                        cmd.Parameters.AddWithValue("@Details", (object)details ?? string.Empty);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LogSystemActivity error: " + ex.Message);
            }
        }

        public static void LogSystemActivitySync(string actorUsername, string tenantName, string action, string details)
        {
            try
            {
                string masterConn = SessionContext.GetConnectionString("MasterCrm");
                using (var conn = new SqlConnection(masterConn))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO SystemLogs (ActorUsername, TenantName, Action, Details, OccurredAt)
                            VALUES (@Actor, @Tenant, @Action, @Details, GETDATE())";
                        cmd.Parameters.AddWithValue("@Actor", (object)actorUsername ?? "system");
                        cmd.Parameters.AddWithValue("@Tenant", (object)tenantName ?? "MasterCrm");
                        cmd.Parameters.AddWithValue("@Action", (object)action ?? "General");
                        cmd.Parameters.AddWithValue("@Details", (object)details ?? string.Empty);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LogSystemActivitySync error: " + ex.Message);
            }
        }

        public async Task LogSystemActionAsync(string actor, string tenant, string action, string details)
        {
            await LogSystemActivity(actor, tenant, action, details);
        }

        // ==========================================
        // Loyalty Rewards CRUD
        // ==========================================
        public async Task<DataTable> GetLoyaltyRewardsAsync()
        {
            const string sql = "SELECT RewardId, RewardName, PointsRequired, DiscountDescription, IsActive FROM LoyaltyRewards ORDER BY RewardId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveLoyaltyRewardAsync(int? id, string rewardName, int pointsRequired, string discountDescription, bool isActive)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE LoyaltyRewards
                    SET RewardName = @Name, PointsRequired = @Points, DiscountDescription = @Desc, IsActive = @IsActive
                    WHERE RewardId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@Name", (object)rewardName ?? DBNull.Value),
                    new SqlParameter("@Points", pointsRequired),
                    new SqlParameter("@Desc", (object)discountDescription ?? DBNull.Value),
                    new SqlParameter("@IsActive", isActive));
            }
            else
            {
                const string sql = @"
                    INSERT INTO LoyaltyRewards (RewardName, PointsRequired, DiscountDescription, IsActive)
                    VALUES (@Name, @Points, @Desc, @IsActive)";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Name", (object)rewardName ?? DBNull.Value),
                    new SqlParameter("@Points", pointsRequired),
                    new SqlParameter("@Desc", (object)discountDescription ?? DBNull.Value),
                    new SqlParameter("@IsActive", isActive));
            }
        }

        public async Task DeleteLoyaltyRewardAsync(int id)
        {
            const string sql = "DELETE FROM LoyaltyRewards WHERE RewardId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        public async Task<int> GetCustomerLoyaltyPointsAsync(int customerId)
        {
            const string sql = "SELECT ISNULL(LoyaltyPoints, 0) FROM Customers WHERE CustomerId = @CustId";
            var val = await ExecuteScalarAsync(sql, new SqlParameter("@CustId", customerId));
            if (val != null && val != DBNull.Value)
                return Convert.ToInt32(val);
            return 0;
        }

        public async Task<DataTable> GetEligibleLoyaltyRewardsAsync(int customerPoints)
        {
            const string sql = @"
                SELECT RewardId, RewardName, PointsRequired, DiscountDescription, IsActive
                FROM LoyaltyRewards
                WHERE IsActive = 1 AND PointsRequired <= @Points
                ORDER BY PointsRequired DESC";
            return await ExecuteQueryAsync(sql, new SqlParameter("@Points", customerPoints));
        }

        public async Task<DataRow> GetAppointmentDetailsAsync(int appointmentId)
        {
            await EnsureAppointmentLoyaltyColumnsAsync();
            const string sql = @"
                SELECT a.AppointmentId, a.AppointmentCode, a.CustomerId, c.CustomerName, a.ServiceType,
                       a.AppliedRewardId, a.LoyaltyRewardName, a.DiscountAmount, a.AppointmentDate, a.Notes
                FROM ServiceAppointments a
                LEFT JOIN Customers c ON a.CustomerId = c.CustomerId
                WHERE a.AppointmentId = @Id";
            var dt = await ExecuteQueryAsync(sql, new SqlParameter("@Id", appointmentId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // ==========================================
        // Customer Inquiries CRUD
        // ==========================================
        public async Task<DataTable> GetCustomerInquiriesAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sqlA = "SELECT InquiryId, CustomerName, ContactInfo, ServiceConcern, InquiryDate, Status FROM CustomerInquiries ORDER BY InquiryId DESC";
                return await ExecuteQueryAsync(sqlA);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sql = "SELECT InquiryId, CustomerName, ContactInfo, ServiceConcern, InquiryDate, Status, BranchId, BranchName FROM CustomerInquiries "
                + (filterBranch.HasValue ? "WHERE BranchId = @BId " : "")
                + "ORDER BY InquiryId DESC";
            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sql, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sql);
        }

        public async Task SaveCustomerInquiryAsync(int? id, string customerName, string contactInfo, string serviceConcern, DateTime inquiryDate, string status)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE CustomerInquiries
                    SET CustomerName = @Name, ContactInfo = @Contact, ServiceConcern = @Concern, InquiryDate = @Date, Status = @Status
                    WHERE InquiryId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@Name", (object)customerName ?? DBNull.Value),
                    new SqlParameter("@Contact", (object)contactInfo ?? DBNull.Value),
                    new SqlParameter("@Concern", (object)serviceConcern ?? DBNull.Value),
                    new SqlParameter("@Date", inquiryDate),
                    new SqlParameter("@Status", (object)status ?? "Pending"));
            }
            else
            {
                if (IsTenantC())
                {
                    var branchInfo = GetEffectiveBranchForInsert();
                    const string sql = @"
                        INSERT INTO CustomerInquiries (CustomerName, ContactInfo, ServiceConcern, InquiryDate, Status, BranchId, BranchName)
                        VALUES (@Name, @Contact, @Concern, @Date, @Status, @BId, @BName)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Name", (object)customerName ?? DBNull.Value),
                        new SqlParameter("@Contact", (object)contactInfo ?? DBNull.Value),
                        new SqlParameter("@Concern", (object)serviceConcern ?? DBNull.Value),
                        new SqlParameter("@Date", inquiryDate),
                        new SqlParameter("@Status", (object)status ?? "Pending"),
                        new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));
                }
                else
                {
                    const string sql = @"
                        INSERT INTO CustomerInquiries (CustomerName, ContactInfo, ServiceConcern, InquiryDate, Status)
                        VALUES (@Name, @Contact, @Concern, @Date, @Status)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@Name", (object)customerName ?? DBNull.Value),
                        new SqlParameter("@Contact", (object)contactInfo ?? DBNull.Value),
                        new SqlParameter("@Concern", (object)serviceConcern ?? DBNull.Value),
                        new SqlParameter("@Date", inquiryDate),
                        new SqlParameter("@Status", (object)status ?? "Pending"));
                }
            }
        }

        public async Task DeleteCustomerInquiryAsync(int id)
        {
            const string sql = "DELETE FROM CustomerInquiries WHERE InquiryId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Customer Feedback CRUD
        // ==========================================
        public async Task<DataTable> GetCustomerFeedbackAsync(int? branchId = null)
        {
            if (!IsTenantC())
            {
                const string sqlA = @"
                    SELECT 
                        f.FeedbackId,
                        f.CustomerId,
                        c.CustomerName,
                        f.AppointmentId,
                        f.Rating,
                        f.Comments,
                        f.RecordedDate
                    FROM CustomerFeedback f
                    LEFT JOIN Customers c ON f.CustomerId = c.CustomerId
                    ORDER BY f.FeedbackId DESC";
                return await ExecuteQueryAsync(sqlA);
            }

            int? filterBranch = GetEffectiveBranchFilter(branchId);
            string sql = @"
                SELECT 
                    f.FeedbackId,
                    f.CustomerId,
                    c.CustomerName,
                    f.AppointmentId,
                    f.Rating,
                    f.Comments,
                    f.RecordedDate,
                    f.BranchId,
                    f.BranchName
                FROM CustomerFeedback f
                LEFT JOIN Customers c ON f.CustomerId = c.CustomerId "
                + (filterBranch.HasValue ? "WHERE f.BranchId = @BId " : "")
                + "ORDER BY f.FeedbackId DESC";

            if (filterBranch.HasValue)
                return await ExecuteQueryAsync(sql, new SqlParameter("@BId", filterBranch.Value));
            else
                return await ExecuteQueryAsync(sql);
        }

        public async Task SaveCustomerFeedbackAsync(int? id, int customerId, int appointmentId, int rating, string comments, DateTime recordedDate)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE CustomerFeedback
                    SET CustomerId = @CustomerId, AppointmentId = @AppointmentId, Rating = @Rating, Comments = @Comments, RecordedDate = @Date
                    WHERE FeedbackId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@AppointmentId", appointmentId),
                    new SqlParameter("@Rating", Math.Max(1, Math.Min(5, rating))),
                    new SqlParameter("@Comments", (object)comments ?? DBNull.Value),
                    new SqlParameter("@Date", recordedDate));
            }
            else
            {
                if (IsTenantC())
                {
                    var branchInfo = GetEffectiveBranchForInsert();
                    const string sql = @"
                        INSERT INTO CustomerFeedback (CustomerId, AppointmentId, Rating, Comments, RecordedDate, BranchId, BranchName)
                        VALUES (@CustomerId, @AppointmentId, @Rating, @Comments, @Date, @BId, @BName)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@AppointmentId", appointmentId),
                        new SqlParameter("@Rating", Math.Max(1, Math.Min(5, rating))),
                        new SqlParameter("@Comments", (object)comments ?? DBNull.Value),
                        new SqlParameter("@Date", recordedDate),
                        new SqlParameter("@BId", (object)branchInfo.Item1 ?? DBNull.Value),
                        new SqlParameter("@BName", (object)branchInfo.Item2 ?? DBNull.Value));
                }
                else
                {
                    const string sql = @"
                        INSERT INTO CustomerFeedback (CustomerId, AppointmentId, Rating, Comments, RecordedDate)
                        VALUES (@CustomerId, @AppointmentId, @Rating, @Comments, @Date)";
                    await ExecuteNonQueryAsync(sql,
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@AppointmentId", appointmentId),
                        new SqlParameter("@Rating", Math.Max(1, Math.Min(5, rating))),
                        new SqlParameter("@Comments", (object)comments ?? DBNull.Value),
                        new SqlParameter("@Date", recordedDate));
                }
            }
        }

        public async Task DeleteCustomerFeedbackAsync(int id)
        {
            const string sql = "DELETE FROM CustomerFeedback WHERE FeedbackId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Customer Notifications CRUD
        // ==========================================
        public async Task<DataTable> GetCustomerNotificationsAsync()
        {
            const string sql = @"
                SELECT 
                    n.NotificationId,
                    n.AppointmentId,
                    n.CustomerId,
                    c.CustomerName,
                    c.EmailAddress,
                    n.Channel,
                    n.Message,
                    n.SentAt,
                    n.Status
                FROM CustomerNotifications n
                LEFT JOIN Customers c ON n.CustomerId = c.CustomerId
                ORDER BY n.NotificationId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveCustomerNotificationAsync(int? id, int appointmentId, int customerId, string channel, string message, DateTime sentAt, string status)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE CustomerNotifications
                    SET AppointmentId = @AppointmentId, CustomerId = @CustomerId, Channel = @Channel, Message = @Message, SentAt = @SentAt, Status = @Status
                    WHERE NotificationId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@AppointmentId", appointmentId),
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@Channel", (object)channel ?? "SMS"),
                    new SqlParameter("@Message", (object)message ?? DBNull.Value),
                    new SqlParameter("@SentAt", sentAt),
                    new SqlParameter("@Status", (object)status ?? "Sent"));
            }
            else
            {
                const string sql = @"
                    INSERT INTO CustomerNotifications (AppointmentId, CustomerId, Channel, Message, SentAt, Status)
                    VALUES (@AppointmentId, @CustomerId, @Channel, @Message, @SentAt, @Status)";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@AppointmentId", appointmentId),
                    new SqlParameter("@CustomerId", customerId),
                    new SqlParameter("@Channel", (object)channel ?? "SMS"),
                    new SqlParameter("@Message", (object)message ?? DBNull.Value),
                    new SqlParameter("@SentAt", sentAt),
                    new SqlParameter("@Status", (object)status ?? "Sent"));
            }
        }

        public async Task DeleteCustomerNotificationAsync(int id)
        {
            const string sql = "DELETE FROM CustomerNotifications WHERE NotificationId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Manager Permissions CRUD
        // ==========================================
        public async Task<DataTable> GetManagerPermissionsAsync()
        {
            const string sql = "SELECT PermissionId, ModuleName, CanView, CanCreate, CanEdit, CanDelete FROM ManagerPermissions ORDER BY PermissionId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveManagerPermissionAsync(int? id, string moduleName, bool canView, bool canCreate, bool canEdit, bool canDelete)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE ManagerPermissions
                    SET ModuleName = @Module, CanView = @View, CanCreate = @Create, CanEdit = @Edit, CanDelete = @Delete
                    WHERE PermissionId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@Module", (object)moduleName ?? DBNull.Value),
                    new SqlParameter("@View", canView),
                    new SqlParameter("@Create", canCreate),
                    new SqlParameter("@Edit", canEdit),
                    new SqlParameter("@Delete", canDelete));
            }
            else
            {
                const string sql = @"
                    INSERT INTO ManagerPermissions (ModuleName, CanView, CanCreate, CanEdit, CanDelete)
                    VALUES (@Module, @View, @Create, @Edit, @Delete)";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Module", (object)moduleName ?? DBNull.Value),
                    new SqlParameter("@View", canView),
                    new SqlParameter("@Create", canCreate),
                    new SqlParameter("@Edit", canEdit),
                    new SqlParameter("@Delete", canDelete));
            }
        }

        public async Task DeleteManagerPermissionAsync(int id)
        {
            const string sql = "DELETE FROM ManagerPermissions WHERE PermissionId = @Id";
            await ExecuteNonQueryAsync(sql, new SqlParameter("@Id", id));
        }

        // ==========================================
        // Subscriptions CRUD
        // ==========================================
        public async Task<DataTable> GetSubscriptionsAsync()
        {
            const string sql = "SELECT SubscriptionId, TenantName, Tier, Status, BillingDate, ExpiryDate FROM Subscriptions ORDER BY SubscriptionId DESC";
            return await ExecuteQueryAsync(sql);
        }

        public async Task SaveSubscriptionAsync(int? id, string tenantName, string tier, string status, DateTime? billingDate, DateTime? expiryDate)
        {
            if (id.HasValue && id.Value > 0)
            {
                const string sql = @"
                    UPDATE Subscriptions
                    SET TenantName = @Tenant, Tier = @Tier, Status = @Status, BillingDate = @Billing, ExpiryDate = @Expiry
                    WHERE SubscriptionId = @Id";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Id", id.Value),
                    new SqlParameter("@Tenant", (object)tenantName ?? DBNull.Value),
                    new SqlParameter("@Tier", (object)tier ?? DBNull.Value),
                    new SqlParameter("@Status", (object)status ?? "Active"),
                    new SqlParameter("@Billing", (object)billingDate ?? DBNull.Value),
                    new SqlParameter("@Expiry", (object)expiryDate ?? DBNull.Value));
            }
            else
            {
                const string sql = @"
                    INSERT INTO Subscriptions (TenantName, Tier, Status, BillingDate, ExpiryDate)
                    VALUES (@Tenant, @Tier, @Status, @Billing, @Expiry)";
                await ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Tenant", (object)tenantName ?? DBNull.Value),
                    new SqlParameter("@Tier", (object)tier ?? DBNull.Value),
                    new SqlParameter("@Status", (object)status ?? "Active"),
                    new SqlParameter("@Billing", (object)billingDate ?? DBNull.Value),
                    new SqlParameter("@Expiry", (object)expiryDate ?? DBNull.Value));
            }
        }

        // ==========================================
        // Dashboard Stats
        // ==========================================
        public async Task<(int totalCustomers, int activeAppointments, int pendingInvoices)> GetDashboardMetricsAsync()
        {
            int customers = 0;
            int appointments = 0;
            int invoices = 0;

            try
            {
                var val = await ExecuteScalarAsync("SELECT COUNT(*) FROM Customers");
                if (val != null && val != DBNull.Value) customers = Convert.ToInt32(val);
            }
            catch { }

            try
            {
                var val = await ExecuteScalarAsync("SELECT COUNT(*) FROM ServiceAppointments WHERE Status NOT IN ('Completed', 'Cancelled')");
                if (val != null && val != DBNull.Value) appointments = Convert.ToInt32(val);
            }
            catch { }

            try
            {
                var val = await ExecuteScalarAsync("SELECT COUNT(*) FROM Invoices WHERE PaymentStatus = 'Pending'");
                if (val != null && val != DBNull.Value) invoices = Convert.ToInt32(val);
            }
            catch { }

            return (customers, appointments, invoices);
        }
    }

    public class TechnicianAccountResult
    {
        public int TechnicianId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
