using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentLabTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByDoctorId",
                table: "Appointments",
                type: "nvarchar(36)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppointmentLabTests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    AppointmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TestName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentLabTests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentLabTests_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_CreatedByDoctorId",
                table: "Appointments",
                column: "CreatedByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentLabTests_AppointmentId",
                table: "AppointmentLabTests",
                column: "AppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_StaffMembers_CreatedByDoctorId",
                table: "Appointments",
                column: "CreatedByDoctorId",
                principalTable: "StaffMembers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_StaffMembers_CreatedByDoctorId",
                table: "Appointments");

            migrationBuilder.DropTable(
                name: "AppointmentLabTests");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_CreatedByDoctorId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "CreatedByDoctorId",
                table: "Appointments");
        }
    }
}
