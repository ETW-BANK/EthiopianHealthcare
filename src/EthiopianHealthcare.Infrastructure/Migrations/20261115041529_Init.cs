using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    FacilityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameAmharic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Woreda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    FaydaId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    KebeleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RefugeeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FullNameAmharic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Zone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Woreda = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kebele = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientNumberCounters",
                columns: table => new
                {
                    FacilityId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    LastValue = table.Column<long>(type: "bigint", nullable: false),
                    BlockSize = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientNumberCounters", x => x.FacilityId);
                    table.ForeignKey(
                        name: "FK_PatientNumberCounters_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientNumbers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PersonId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    IssuingFacilityId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    IssuingFacilityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientNumbers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientNumbers_Facilities_IssuingFacilityId",
                        column: x => x.IssuingFacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientNumbers_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Encounters",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    PersonId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    FacilityId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    PatientNumberId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClinicalSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encounters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Encounters_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Encounters_PatientNumbers_PatientNumberId",
                        column: x => x.PatientNumberId,
                        principalTable: "PatientNumbers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Encounters_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    PersonId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    EncounterId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    IssuingFacilityId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    PrescriberId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrescribedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    DoctorNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "Encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Facilities_IssuingFacilityId",
                        column: x => x.IssuingFacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PharmacySuggestions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    PrescriptionId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    PharmacyFacilityId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    PharmacistId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SuggestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DecidedByDoctorId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DoctorRemark = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PharmacySuggestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PharmacySuggestions_Facilities_PharmacyFacilityId",
                        column: x => x.PharmacyFacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PharmacySuggestions_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionEvents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    PrescriptionId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: true),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ActorType = table.Column<int>(type: "int", nullable: false),
                    ActorId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FacilityCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelatedSuggestionId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionEvents_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    PrescriptionId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    DrugCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DrugName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    IsSubstitution = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuggestionItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                    SuggestionId = table.Column<string>(type: "nvarchar(26)", nullable: false),
                    DrugCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DrugName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuggestionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuggestionItems_PharmacySuggestions_SuggestionId",
                        column: x => x.SuggestionId,
                        principalTable: "PharmacySuggestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_FacilityId",
                table: "Encounters",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_PatientNumberId",
                table: "Encounters",
                column: "PatientNumberId");

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_PersonId_StartedAt",
                table: "Encounters",
                columns: new[] { "PersonId", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Facilities_FacilityCode",
                table: "Facilities",
                column: "FacilityCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientNumbers_IssuingFacilityId_Sequence",
                table: "PatientNumbers",
                columns: new[] { "IssuingFacilityId", "Sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientNumbers_Number",
                table: "PatientNumbers",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientNumbers_PersonId",
                table: "PatientNumbers",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_FaydaId",
                table: "Persons",
                column: "FaydaId",
                unique: true,
                filter: "\"FaydaId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_FullName_DateOfBirth",
                table: "Persons",
                columns: new[] { "FullName", "DateOfBirth" });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_KebeleId",
                table: "Persons",
                column: "KebeleId",
                unique: true,
                filter: "\"KebeleId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_PassportNo",
                table: "Persons",
                column: "PassportNo",
                unique: true,
                filter: "\"PassportNo\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Persons_RefugeeId",
                table: "Persons",
                column: "RefugeeId",
                unique: true,
                filter: "\"RefugeeId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacySuggestions_PharmacyFacilityId",
                table: "PharmacySuggestions",
                column: "PharmacyFacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_PharmacySuggestions_PrescriptionId",
                table: "PharmacySuggestions",
                column: "PrescriptionId",
                unique: true,
                filter: "\"Status\" = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionEvents_PrescriptionId",
                table: "PrescriptionEvents",
                column: "PrescriptionId",
                unique: true,
                filter: "\"ToStatus\" = 2");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionEvents_PrescriptionId_OccurredAt",
                table: "PrescriptionEvents",
                columns: new[] { "PrescriptionId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_PrescriptionId_Version",
                table: "PrescriptionItems",
                columns: new[] { "PrescriptionId", "Version" });

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_EncounterId",
                table: "Prescriptions",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_IssuingFacilityId",
                table: "Prescriptions",
                column: "IssuingFacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PersonId_PrescribedAt",
                table: "Prescriptions",
                columns: new[] { "PersonId", "PrescribedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_Status",
                table: "Prescriptions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestionItems_SuggestionId",
                table: "SuggestionItems",
                column: "SuggestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientNumberCounters");

            migrationBuilder.DropTable(
                name: "PrescriptionEvents");

            migrationBuilder.DropTable(
                name: "PrescriptionItems");

            migrationBuilder.DropTable(
                name: "SuggestionItems");

            migrationBuilder.DropTable(
                name: "PharmacySuggestions");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "Encounters");

            migrationBuilder.DropTable(
                name: "PatientNumbers");

            migrationBuilder.DropTable(
                name: "Facilities");

            migrationBuilder.DropTable(
                name: "Persons");
        }
    }
}
