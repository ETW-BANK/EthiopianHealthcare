using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EthiopianHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BackfillMissingPatientNumberCounters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO [PatientNumberCounters] ([FacilityId], [LastValue], [BlockSize])
                SELECT f.[Id], COALESCE(MAX(pn.[Sequence]), 0), 1
                FROM [Facilities] AS f
                LEFT JOIN [PatientNumberCounters] AS c ON c.[FacilityId] = f.[Id]
                LEFT JOIN [PatientNumbers] AS pn ON pn.[IssuingFacilityId] = f.[Id]
                WHERE c.[FacilityId] IS NULL
                GROUP BY f.[Id];
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
