using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDischargebutton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PharmacistId",
                table: "PharmacySuggestions",
                type: "nvarchar(36)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacySuggestions_PharmacistId",
                table: "PharmacySuggestions",
                column: "PharmacistId");

            migrationBuilder.AddForeignKey(
                name: "FK_PharmacySuggestions_StaffMembers_PharmacistId",
                table: "PharmacySuggestions",
                column: "PharmacistId",
                principalTable: "StaffMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PharmacySuggestions_StaffMembers_PharmacistId",
                table: "PharmacySuggestions");

            migrationBuilder.DropIndex(
                name: "IX_PharmacySuggestions_PharmacistId",
                table: "PharmacySuggestions");

            migrationBuilder.AlterColumn<string>(
                name: "PharmacistId",
                table: "PharmacySuggestions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)");
        }
    }
}
