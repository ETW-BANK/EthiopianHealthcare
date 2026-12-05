using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInpatientCareOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Encounters_FacilityId",
                table: "Encounters");

            migrationBuilder.AddColumn<DateTime>(
                name: "AdmittedAt",
                table: "Encounters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdmitted",
                table: "Encounters",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "InpatientCareOrders",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    EncounterId = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MedicationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Route = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IvFluid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IvVolumeMl = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IvRateMlPerHour = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OrderedByDoctorId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    OrderedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompletedByNurseId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InpatientCareOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InpatientCareOrders_Encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_FacilityId_IsAdmitted_Status",
                table: "Encounters",
                columns: new[] { "FacilityId", "IsAdmitted", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_InpatientCareOrders_EncounterId_Status_OrderedAt",
                table: "InpatientCareOrders",
                columns: new[] { "EncounterId", "Status", "OrderedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InpatientCareOrders");

            migrationBuilder.DropIndex(
                name: "IX_Encounters_FacilityId_IsAdmitted_Status",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "AdmittedAt",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "IsAdmitted",
                table: "Encounters");

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_FacilityId",
                table: "Encounters",
                column: "FacilityId");
        }
    }
}
