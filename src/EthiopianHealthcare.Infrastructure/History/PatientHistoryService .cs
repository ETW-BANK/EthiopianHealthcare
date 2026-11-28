using Microsoft.EntityFrameworkCore;
using EthiopianHealthcare.Application.History;
using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Infrastructure.History;

public class PatientHistoryService : IPatientHistoryService
{
    private readonly HealthcareDbContext _db;

    public PatientHistoryService(HealthcareDbContext db) => _db = db;

    public async Task<PatientHistoryDto?> GetHistoryByPatientNumberAsync(
        string patientNumber, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var personId = await _db.PatientNumbers
            .Where(pn => pn.Number == patientNumber)
            .Select(pn => pn.PersonId)
            .FirstOrDefaultAsync(ct);

        if (personId == null) return null;

        return await GetHistoryByPersonIdAsync(personId, pageNumber, pageSize, ct);
    }

    public async Task<PatientHistoryDto?> GetHistoryByPersonIdAsync(
        string personId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var person = await _db.Persons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == personId, ct);

        if (person == null) return null;

        // ── Paged: Encounters ────────────────────────────────────
        var encounters = await _db.Encounters
            .AsNoTracking()
            .Include(e => e.Facility)
            .Include(e => e.Vitals)
            .Include(e => e.LabRequests)
                .ThenInclude(lr => lr.Result)
            .Where(e => e.PersonId == personId)
            .OrderByDescending(e => e.StartedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EncounterHistoryDto(
                e.Id,
                e.Facility.FacilityCode,
                e.Facility.Name,
                e.StartedAt,
                e.Status.ToString(),          // ← requires Status on DTO
                e.ClinicalSummary,
                e.Diagnosis,
              e.Vitals != null ? new VitalsDto(
    e.Vitals.BloodPressure,
    e.Vitals.TemperatureCelsius,
    e.Vitals.WeightKg,
    e.Vitals.HeartRateBpm,
    e.Vitals.RespiratoryRate,
    e.Vitals.OxygenSaturation,
    e.Vitals.PainLevel,
    e.Vitals.HeightCm,
    e.Vitals.Bmi,
    e.Vitals.BloodGlucose,
    e.Vitals.OrthostaticVitals,
    e.Vitals.PeakFlow,
    e.Vitals.HeadCircumferenceCm
) : null,
                e.LabRequests.Select(lr => new LabResultDto(
                    lr.TestName,
                    lr.Result != null ? lr.Result.ResultValue : "Pending",
                    lr.Result != null ? lr.Result.Remarks : null
                )).ToList()
            ))
            .ToListAsync(ct);

        // ── Unpaged: ALL prescriptions (full medication history) ──
        var prescriptions = await _db.Prescriptions
            .AsNoTracking()
            .Include(p => p.IssuingFacility)
            .Include(p => p.Items)
            .Include(p => p.Events)
            .Where(p => p.PersonId == personId)
            .OrderByDescending(p => p.PrescribedAt)
            .ToListAsync(ct);

        var rxDtos = prescriptions.Select(rx => new PrescriptionHistoryDto(
            rx.Id,
            rx.IssuingFacility.FacilityCode,
            rx.PrescriberId,
            rx.PrescribedAt,
            rx.Status,
            rx.Version,
            rx.Items
                .Where(i => i.Version == rx.Version)
                .Select(i => new PrescriptionItemDto(
                    i.DrugName,
                    i.Dose,
                    i.Frequency,
                    i.Quantity,
                    i.IsSubstitution          // ← requires IsSubstitution on DTO
                ))
                .ToList(),
            rx.Events
                .OrderBy(e => e.OccurredAt)
                .Select(e => new PrescriptionTimelineEventDto(
                    e.OccurredAt,
                    e.FacilityCode,
                    e.ActorType.ToString(),
                    e.ToStatus.ToString(),
                    e.Remark
                )).ToList()
        )).ToList();

        return new PatientHistoryDto(
            person.Id,
            person.FullName,
            person.DateOfBirth,
            encounters,
            rxDtos
        );
    }
}