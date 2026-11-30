using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fas_final.infrastructure.Migrations.TenantCrmDb
{
    /// <inheritdoc />
    public partial class UpdateServiceAppointmentForAircon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AirconBrand",
                table: "ServiceAppointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AirconHorsePower",
                table: "ServiceAppointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AirconModel",
                table: "ServiceAppointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AirconType",
                table: "ServiceAppointments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ServiceAddress",
                table: "ServiceAppointments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirconBrand",
                table: "ServiceAppointments");

            migrationBuilder.DropColumn(
                name: "AirconHorsePower",
                table: "ServiceAppointments");

            migrationBuilder.DropColumn(
                name: "AirconModel",
                table: "ServiceAppointments");

            migrationBuilder.DropColumn(
                name: "AirconType",
                table: "ServiceAppointments");

            migrationBuilder.DropColumn(
                name: "ServiceAddress",
                table: "ServiceAppointments");
        }
    }
}
