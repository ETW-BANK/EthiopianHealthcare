using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WidenIdColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. DROP FOREIGN KEYS FIRST
            migrationBuilder.DropForeignKey(
                name: "FK_PharmacySuggestions_Facilities_PharmacyFacilityId",
                table: "PharmacySuggestions");

            migrationBuilder.DropForeignKey(
                name: "FK_PharmacySuggestions_Prescriptions_PrescriptionId",
                table: "PharmacySuggestions");

            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionEvents_Prescriptions_PrescriptionId",
                table: "PrescriptionEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                table: "PrescriptionItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescriptions_Encounters_EncounterId",
                table: "Prescriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescriptions_Facilities_IssuingFacilityId",
                table: "Prescriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Prescriptions_Persons_PersonId",
                table: "Prescriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientNumbers_Facilities_IssuingFacilityId",
                table: "PatientNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientNumbers_Persons_PersonId",
                table: "PatientNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientNumberCounters_Facilities_FacilityId",
                table: "PatientNumberCounters");

            migrationBuilder.DropForeignKey(
                name: "FK_Encounters_Facilities_FacilityId",
                table: "Encounters");

            migrationBuilder.DropForeignKey(
                name: "FK_Encounters_PatientNumbers_PatientNumberId",
                table: "Encounters");

            migrationBuilder.DropForeignKey(
                name: "FK_Encounters_Persons_PersonId",
                table: "Encounters");

            migrationBuilder.DropForeignKey(
                name: "FK_SuggestionItems_PharmacySuggestions_SuggestionId",
                table: "SuggestionItems");

            // 2. ALTER COLUMNS
            migrationBuilder.AlterColumn<string>(name: "SuggestionId", table: "SuggestionItems", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "SuggestionItems", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PersonId", table: "Prescriptions", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "IssuingFacilityId", table: "Prescriptions", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "EncounterId", table: "Prescriptions", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "Prescriptions", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PrescriptionId", table: "PrescriptionItems", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "PrescriptionItems", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PrescriptionId", table: "PrescriptionEvents", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "PrescriptionEvents", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PrescriptionId", table: "PharmacySuggestions", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "PharmacyFacilityId", table: "PharmacySuggestions", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "PharmacySuggestions", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "Id", table: "Persons", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PersonId", table: "PatientNumbers", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "IssuingFacilityId", table: "PatientNumbers", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "PatientNumbers", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "FacilityId", table: "PatientNumberCounters", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");

            migrationBuilder.AlterColumn<string>(name: "Id", table: "Facilities", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            migrationBuilder.AlterColumn<string>(name: "PersonId", table: "Encounters", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "PatientNumberId", table: "Encounters", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "FacilityId", table: "Encounters", type: "nvarchar(36)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)");
            migrationBuilder.AlterColumn<string>(name: "Id", table: "Encounters", type: "nvarchar(36)", maxLength: 36, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(26)", oldMaxLength: 26);

            // 3. RE-ADD FOREIGN KEYS
            migrationBuilder.AddForeignKey(name: "FK_Encounters_Facilities_FacilityId", table: "Encounters", column: "FacilityId", principalTable: "Facilities", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_Encounters_PatientNumbers_PatientNumberId", table: "Encounters", column: "PatientNumberId", principalTable: "PatientNumbers", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_Encounters_Persons_PersonId", table: "Encounters", column: "PersonId", principalTable: "Persons", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PatientNumberCounters_Facilities_FacilityId", table: "PatientNumberCounters", column: "FacilityId", principalTable: "Facilities", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PatientNumbers_Facilities_IssuingFacilityId", table: "PatientNumbers", column: "IssuingFacilityId", principalTable: "Facilities", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PatientNumbers_Persons_PersonId", table: "PatientNumbers", column: "PersonId", principalTable: "Persons", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_Prescriptions_Encounters_EncounterId", table: "Prescriptions", column: "EncounterId", principalTable: "Encounters", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_Prescriptions_Facilities_IssuingFacilityId", table: "Prescriptions", column: "IssuingFacilityId", principalTable: "Facilities", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_Prescriptions_Persons_PersonId", table: "Prescriptions", column: "PersonId", principalTable: "Persons", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PrescriptionItems_Prescriptions_PrescriptionId", table: "PrescriptionItems", column: "PrescriptionId", principalTable: "Prescriptions", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(name: "FK_PrescriptionEvents_Prescriptions_PrescriptionId", table: "PrescriptionEvents", column: "PrescriptionId", principalTable: "Prescriptions", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PharmacySuggestions_Facilities_PharmacyFacilityId", table: "PharmacySuggestions", column: "PharmacyFacilityId", principalTable: "Facilities", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_PharmacySuggestions_Prescriptions_PrescriptionId", table: "PharmacySuggestions", column: "PrescriptionId", principalTable: "Prescriptions", principalColumn: "Id");
            migrationBuilder.AddForeignKey(name: "FK_SuggestionItems_PharmacySuggestions_SuggestionId", table: "SuggestionItems", column: "SuggestionId", principalTable: "PharmacySuggestions", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Don't worry about the Down method right now, it's only used if you rollback.
        }
    }
}