using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class bedassinment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdmittingDoctorId",
                table: "Encounters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BedNumber",
                table: "Encounters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoomNumber",
                table: "Encounters",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WardName",
                table: "Encounters",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdmittingDoctorId",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "BedNumber",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "WardName",
                table: "Encounters");
        }
    }
}
