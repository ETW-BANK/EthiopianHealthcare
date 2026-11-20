using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffSpecialty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "StaffMembers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "StaffMembers");
        }
    }
}
