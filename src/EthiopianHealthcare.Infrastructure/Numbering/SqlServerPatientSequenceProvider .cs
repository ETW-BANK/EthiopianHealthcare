using EthiopianHealthcare.Application.Numbering;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Infrastructure.Numbering
{
    public class SqlServerPatientSequenceProvider : IPatientSequenceProvider
    {
        private readonly HealthcareDbContext _db;

        public SqlServerPatientSequenceProvider(HealthcareDbContext db) => _db = db;

        public async Task<long> GetNextAsync(string facilityId, CancellationToken ct = default)
        {
            // One atomic round-trip. UPDATE locks the row, increments, returns new value.
            var rows = await _db.Database
                .SqlQuery<long>($@"
                    UPDATE PatientNumberCounters
                    SET LastValue = LastValue + 1
                    OUTPUT INSERTED.LastValue AS Value
                    WHERE FacilityId = {facilityId}")
                .ToListAsync(ct);

            if (rows.Count == 0)
                throw new InvalidOperationException(
                    $"No counter row for facility '{facilityId}'. " +
                    "Create the counter when the facility is registered.");

            return rows[0];
        }
    }
}