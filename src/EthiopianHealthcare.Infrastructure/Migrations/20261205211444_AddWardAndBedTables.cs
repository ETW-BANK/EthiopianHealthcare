using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWardAndBedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Wards",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FacilityId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    BuildingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FloorNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wards_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Beds",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    WardId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    BedNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beds_Wards_WardId",
                        column: x => x.WardId,
                        principalTable: "Wards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Add BedId column to Encounters table
            migrationBuilder.AddColumn<string>(
                name: "BedId",
                table: "Encounters",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true);

            // Create foreign key for Encounters.BedId
            migrationBuilder.CreateIndex(
                name: "IX_Encounters_BedId",
                table: "Encounters",
                column: "BedId");

            migrationBuilder.AddForeignKey(
                name: "FK_Encounters_Beds_BedId",
                table: "Encounters",
                column: "BedId",
                principalTable: "Beds",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.CreateIndex(
                name: "IX_Beds_WardId",
                table: "Beds",
                column: "WardId");

            migrationBuilder.CreateIndex(
                name: "IX_Wards_FacilityId",
                table: "Wards",
                column: "FacilityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Encounters_Beds_BedId",
                table: "Encounters");

            migrationBuilder.DropIndex(
                name: "IX_Encounters_BedId",
                table: "Encounters");

            migrationBuilder.DropColumn(
                name: "BedId",
                table: "Encounters");

            migrationBuilder.DropTable(
                name: "Beds");

            migrationBuilder.DropTable(
                name: "Wards");
        }
    }
}
