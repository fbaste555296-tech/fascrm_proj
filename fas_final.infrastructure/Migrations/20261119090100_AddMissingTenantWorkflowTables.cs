using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fas_final.infrastructure.Migrations.TenantCrmDb;

public partial class AddMissingTenantWorkflowTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("ServicePayments", t => new
        {
            ServicePaymentId = t.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"),
            InvoiceId = t.Column<int>(type: "int", nullable: false), Amount = t.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
            PaymentMethod = t.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false), Reference = t.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false), PaidAt = t.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: t => { t.PrimaryKey("PK_ServicePayments", x => x.ServicePaymentId); t.ForeignKey("FK_ServicePayments_Invoices_InvoiceId", x => x.InvoiceId, "Invoices", "InvoiceId", onDelete: ReferentialAction.Restrict); });
        migrationBuilder.CreateIndex("IX_ServicePayments_InvoiceId", "ServicePayments", "InvoiceId");

        migrationBuilder.CreateTable("CustomerCategories", t => new
        {
            CustomerCategoryId = t.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"), CustomerId = t.Column<int>(type: "int", nullable: false),
            Category = t.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false), UpdatedAt = t.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: t => { t.PrimaryKey("PK_CustomerCategories", x => x.CustomerCategoryId); t.ForeignKey("FK_CustomerCategories_Customers_CustomerId", x => x.CustomerId, "Customers", "CustomerId", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateIndex("IX_CustomerCategories_CustomerId", "CustomerCategories", "CustomerId", unique: true);

        migrationBuilder.CreateTable("TechnicianServices", t => new
        {
            TechnicianServiceId = t.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"), TechnicianId = t.Column<int>(type: "int", nullable: false),
            ServiceType = t.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false), IsCertified = t.Column<bool>(type: "bit", nullable: false)
        }, constraints: t => { t.PrimaryKey("PK_TechnicianServices", x => x.TechnicianServiceId); t.ForeignKey("FK_TechnicianServices_Technicians_TechnicianId", x => x.TechnicianId, "Technicians", "TechnicianId", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateIndex("IX_TechnicianServices_TechnicianId", "TechnicianServices", "TechnicianId");

        migrationBuilder.CreateTable("TechnicianCommissions", t => new
        {
            TechnicianCommissionId = t.Column<int>(type: "int").Annotation("SqlServer:Identity", "1, 1"), TechnicianId = t.Column<int>(type: "int", nullable: false), ServiceJobId = t.Column<int>(type: "int", nullable: false),
            Amount = t.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false), Status = t.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false), EarnedAt = t.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: t =>
        {
            t.PrimaryKey("PK_TechnicianCommissions", x => x.TechnicianCommissionId);
            t.ForeignKey("FK_TechnicianCommissions_Technicians_TechnicianId", x => x.TechnicianId, "Technicians", "TechnicianId", onDelete: ReferentialAction.Restrict);
            t.ForeignKey("FK_TechnicianCommissions_ServiceJobs_ServiceJobId", x => x.ServiceJobId, "ServiceJobs", "ServiceJobId", onDelete: ReferentialAction.Restrict);
        });
        migrationBuilder.CreateIndex("IX_TechnicianCommissions_TechnicianId_ServiceJobId", "TechnicianCommissions", new[] { "TechnicianId", "ServiceJobId" }, unique: true);
        migrationBuilder.CreateIndex("IX_TechnicianCommissions_ServiceJobId", "TechnicianCommissions", "ServiceJobId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("TechnicianCommissions");
        migrationBuilder.DropTable("TechnicianServices");
        migrationBuilder.DropTable("CustomerCategories");
        migrationBuilder.DropTable("ServicePayments");
    }
}
