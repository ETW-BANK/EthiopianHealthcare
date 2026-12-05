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

        // 1. Fetch Paged Encounters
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
    e.Status.ToString(), // <--- ADD THIS LINE (5th argument)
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

        // 2. Fetch Prescriptions
        var prescriptions = await _db.Prescriptions
            .AsNoTracking()
            .Include(p => p.IssuingFacility)
            .Include(p => p.Items)
            .Include(p => p.Events)
            .Include(p => p.Prescriber)
            .Where(p => p.PersonId == personId)
            .OrderByDescending(p => p.PrescribedAt)
            .ToListAsync(ct);

        // 3. Map to DTOs (This defines rxDtos so the error goes away)
        var rxDtos = prescriptions.Select(rx => new PrescriptionHistoryDto(
        rx.Id,
        rx.SerialNumber ?? "N/A",
        rx.IssuingFacility.FacilityCode,
        rx.PrescriberId,
        rx.Prescriber?.FullName ?? "Unknown",
        rx.Prescriber?.Email ?? "N/A",
        rx.Prescriber?.Phone ?? "N/A",
        rx.PrescribedAt,
        rx.Status,
        rx.Version,
        rx.Diagnosis,
        rx.ClinicalServiceArea,
        rx.Items
            // 👇 FIX: Get the latest version of the items, ignoring the rx.Version increment
            .Where(i => i.Version == (rx.Items.Any() ? rx.Items.Max(item => item.Version) : 1) && i.SupersededAt == null)
            .Select(i => new PrescriptionItemDto(
                i.DrugName,
                i.Dose,
                i.Frequency,
                i.Quantity,
                i.IsSubstitution,
                i.DosageForm,
                i.Route,
                i.CompoundedDetails
            )).ToList(),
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