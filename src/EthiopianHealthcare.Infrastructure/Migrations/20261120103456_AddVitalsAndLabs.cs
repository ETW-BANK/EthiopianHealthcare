using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVitalsAndLabs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VitalsRecord_Encounters_EncounterId",
                table: "VitalsRecord");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VitalsRecord",
                table: "VitalsRecord");

            migrationBuilder.RenameTable(
                name: "VitalsRecord",
                newName: "VitalsRecords");

            migrationBuilder.RenameIndex(
                name: "IX_VitalsRecord_EncounterId",
                table: "VitalsRecords",
                newName: "IX_VitalsRecords_EncounterId");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "VitalsRecords",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VitalsRecords",
                table: "VitalsRecords",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VitalsRecords_Encounters_EncounterId",
                table: "VitalsRecords",
                column: "EncounterId",
                principalTable: "Encounters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VitalsRecords_Encounters_EncounterId",
                table: "VitalsRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VitalsRecords",
                table: "VitalsRecords");

            migrationBuilder.RenameTable(
                name: "VitalsRecords",
                newName: "VitalsRecord");

            migrationBuilder.RenameIndex(
                name: "IX_VitalsRecords_EncounterId",
                table: "VitalsRecord",
                newName: "IX_VitalsRecord_EncounterId");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "VitalsRecord",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VitalsRecord",
                table: "VitalsRecord",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VitalsRecord_Encounters_EncounterId",
                table: "VitalsRecord",
                column: "EncounterId",
                principalTable: "Encounters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
