using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMustChangePasswordToStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MustChangePassword",
                table: "StaffMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MustChangePassword",
                table: "StaffMembers");
        }
    }
}
