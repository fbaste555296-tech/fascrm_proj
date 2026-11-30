using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fas_final.infrastructure.Migrations;

public partial class AddSuperAdminManagement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("AdminAccounts", table => new
        {
            AdminAccountId = table.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"),
            Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            TenantName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_AdminAccounts", x => x.AdminAccountId));
        migrationBuilder.CreateIndex("IX_AdminAccounts_TenantName_Username", "AdminAccounts", new[] { "TenantName", "Username" }, unique: true);

        migrationBuilder.CreateTable("SubscriptionPlans", table => new
        {
            SubscriptionPlanId = table.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"),
            PlanName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            MonthlyPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_SubscriptionPlans", x => x.SubscriptionPlanId));
        migrationBuilder.CreateIndex("IX_SubscriptionPlans_PlanName", "SubscriptionPlans", "PlanName", unique: true);

        migrationBuilder.CreateTable("TenantSubscriptions", table => new
        {
            TenantSubscriptionId = table.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"),
            TenantName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            SubscriptionPlanId = table.Column<int>(type: "int", nullable: false),
            Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_TenantSubscriptions", x => x.TenantSubscriptionId);
            table.ForeignKey("FK_TenantSubscriptions_SubscriptionPlans_SubscriptionPlanId", x => x.SubscriptionPlanId, "SubscriptionPlans", "SubscriptionPlanId", onDelete: ReferentialAction.Restrict);
        });
        migrationBuilder.CreateIndex("IX_TenantSubscriptions_TenantName", "TenantSubscriptions", "TenantName", unique: true);
        migrationBuilder.CreateIndex("IX_TenantSubscriptions_SubscriptionPlanId", "TenantSubscriptions", "SubscriptionPlanId");

        migrationBuilder.CreateTable("SystemLogs", table => new
        {
            SystemLogId = table.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"),
            ActorUsername = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            TenantName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Details = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
            OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_SystemLogs", x => x.SystemLogId));
        migrationBuilder.CreateIndex("IX_SystemLogs_OccurredAt", "SystemLogs", "OccurredAt");

        migrationBuilder.Sql("INSERT INTO SubscriptionPlans (PlanName, Description, MonthlyPrice, IsActive) VALUES ('Basic', 'Admin and Receptionist use cases', 0, 1), ('Standard', 'Admin, Manager, Technician and Receptionist use cases', 0, 1), ('Enterprise', 'Full use case access including advanced analytics', 0, 1);");
        migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username='adminA' AND TenantName='TenantA') INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminA','TenantA','Admin',1,SYSUTCDATETIME()); IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username='adminB' AND TenantName='TenantB') INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminB','TenantB','Admin',1,SYSUTCDATETIME()); IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username='adminC' AND TenantName='TenantC') INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminC','TenantC','Admin',1,SYSUTCDATETIME());");
        migrationBuilder.Sql("INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt) SELECT v.TenantName, p.SubscriptionPlanId, 'Active', SYSUTCDATETIME() FROM (VALUES ('TenantA','Basic'),('TenantB','Standard'),('TenantC','Enterprise')) v(TenantName,PlanName) JOIN SubscriptionPlans p ON p.PlanName=v.PlanName;");

        migrationBuilder.Sql("IF OBJECT_ID(N'dbo.CompanyDatabases', N'U') IS NOT NULL UPDATE CompanyDatabases SET SubscriptionTier = 'Basic' WHERE DatabaseName = 'db80282';");
        migrationBuilder.Sql("IF OBJECT_ID(N'dbo.CompanyDatabases', N'U') IS NOT NULL UPDATE CompanyDatabases SET SubscriptionTier = 'Standard' WHERE DatabaseName = 'db80281';");
        migrationBuilder.Sql("IF OBJECT_ID(N'dbo.CompanyDatabases', N'U') IS NOT NULL UPDATE CompanyDatabases SET SubscriptionTier = 'Enterprise' WHERE DatabaseName = 'db80290';");

    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("SystemLogs");
        migrationBuilder.DropTable("TenantSubscriptions");
        migrationBuilder.DropTable("SubscriptionPlans");
        migrationBuilder.DropTable("AdminAccounts");
    }
}
