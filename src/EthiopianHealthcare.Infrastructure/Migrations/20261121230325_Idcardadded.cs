using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Idcardadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DriverLicenseNo",
                table: "Persons",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Persons_DriverLicenseNo",
                table: "Persons",
                column: "DriverLicenseNo",
                unique: true,
                filter: "\"DriverLicenseNo\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Persons_DriverLicenseNo",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "DriverLicenseNo",
                table: "Persons");
        }
    }
}
