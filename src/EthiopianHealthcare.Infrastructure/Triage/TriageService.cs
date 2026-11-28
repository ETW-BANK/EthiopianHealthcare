using EthiopianHealthcare.Application.Triage;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace EthiopianHealthcare.Infrastructure.Triage
{
    public class TriageService : ITriageService
    {
        private readonly HealthcareDbContext _db;

        public TriageService(HealthcareDbContext db) => _db = db;

        public async Task<List<TriageQueueDto>> GetTriageQueueAsync(string facilityId, CancellationToken ct = default)
        {
            return await _db.Encounters
                .AsNoTracking()
                .Include(e => e.Person)
                .Include(e => e.PatientNumber)
                .Where(e => e.FacilityId == facilityId && e.Status == EncounterStatus.WaitingForTriage)
                .OrderBy(e => e.StartedAt)
                .Select(e => new TriageQueueDto(
                    e.Id,
                    e.Person.FullName,
                    e.PatientNumber.Number,
                    e.StartedAt
                ))
                .ToListAsync(ct);
        }

        public async Task RecordVitalsAsync(RecordVitalsRequest request, string nurseId, CancellationToken ct = default)
        {
            var encounter = await _db.Encounters.FindAsync(new object[] { request.EncounterId }, ct)
                ?? throw new InvalidOperationException("Encounter not found.");

            if (encounter.Status != EncounterStatus.WaitingForTriage)
                throw new InvalidOperationException("Encounter is not waiting for triage.");

            // 1. Create the vitals record
            var vitals = new VitalsRecord
            {
                Id = Guid.NewGuid().ToString(),
                EncounterId = encounter.Id,
                BloodPressure = request.BloodPressure,
                HeartRateBpm = request.HeartRateBpm,
                RespiratoryRate = request.RespiratoryRate,
                TemperatureCelsius = request.TemperatureCelsius,
                OxygenSaturation = request.OxygenSaturation,
                PainLevel = request.PainLevel,
                HeightCm = request.HeightCm,
                WeightKg = request.WeightKg,
                Bmi = request.Bmi,
                BloodGlucose = request.BloodGlucose,
                OrthostaticVitals = request.OrthostaticVitals,
                PeakFlow = request.PeakFlow,
                HeadCircumferenceCm = request.HeadCircumferenceCm,
                RecordedByNurseId = nurseId,
                RecordedAt = DateTime.UtcNow
            };

            _db.VitalsRecords.Add(vitals);

            // 2. Assign the Doctor and Move the encounter to the Doctor's queue
            encounter.AssignedDoctorId = request.AssignedDoctorId; // <--- FIX: SAVE THE DOCTOR ID
            encounter.Status = EncounterStatus.WaitingForDoctor;

            await _db.SaveChangesAsync(ct);
        }
    }
}
