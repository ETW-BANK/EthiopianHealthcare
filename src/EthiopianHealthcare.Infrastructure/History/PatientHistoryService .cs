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
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var person = await _db.Persons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == personId, ct);

        if (person == null) return null;

        var totalEncounters = await _db.Encounters
            .CountAsync(e => e.PersonId == personId, ct);

        var encounters = await _db.Encounters
            .AsNoTracking()
            .AsSplitQuery()
            .Include(e => e.Facility)
            .Include(e => e.Vitals)
            .Include(e => e.LabRequests).ThenInclude(lr => lr.Result)
            .Include(e => e.DiagnosticRequests).ThenInclude(dr => dr.DiagnosticService)
            .Include(e => e.DiagnosticRequests).ThenInclude(dr => dr.Result).ThenInclude(result => result!.Details)
            .Include(e => e.InpatientCareOrders)
            .Include(e => e.Bed).ThenInclude(b => b!.Ward)
            .Where(e => e.PersonId == personId)
            .OrderByDescending(e => e.StartedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var prescriptions = await _db.Prescriptions
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.IssuingFacility)
            .Include(p => p.Items)
            .Include(p => p.Events)
            .Include(p => p.Prescriber)
            .Where(p => p.PersonId == personId)
            .OrderByDescending(p => p.PrescribedAt)
            .ToListAsync(ct);

        var staffIds = encounters
            .SelectMany(e =>
                new string?[] { e.AssignedDoctorId, e.Vitals?.RecordedByNurseId }
                    .Concat(e.InpatientCareOrders.SelectMany(o => new string?[] { o.OrderedByDoctorId, o.CompletedByNurseId }))
                    .Concat(e.LabRequests.SelectMany(lr => new string?[] { lr.RequestedByDoctorId, lr.Result?.UploadedByLabTechId }))
                    .Concat(e.DiagnosticRequests.SelectMany(dr => new string?[] { dr.RequestedByDoctorId, dr.Result?.VerifiedByStaffId })))
            .Concat(prescriptions.SelectMany(rx =>
                new string?[] { rx.PrescriberId }.Concat(rx.Events.Select(evt => evt.ActorId))))
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id!)
            .Distinct()
            .ToList();

        var staffById = await _db.StaffMembers
            .AsNoTracking()
            .Where(staff => staffIds.Contains(staff.Id))
            .Select(staff => new { staff.Id, staff.FullName, staff.Email })
            .ToDictionaryAsync(staff => staff.Id, ct);

        string StaffName(string? staffId) =>
            staffId != null && staffById.TryGetValue(staffId, out var staff) ? staff.FullName : "Unknown staff";

        string? StaffEmail(string? staffId) =>
            staffId != null && staffById.TryGetValue(staffId, out var staff) ? staff.Email : null;

        var encounterDtos = encounters.Select(e => new EncounterHistoryDto(
            e.Id,
            e.Facility.FacilityCode,
            e.Facility.Name,
            e.StartedAt,
            e.CreatedAt,
            e.EndedAt,
            e.Status.ToString(),
            e.ClinicalSummary,
            e.Diagnosis,
            e.RecordedBy,
            e.AssignedDoctorId == null ? null : StaffName(e.AssignedDoctorId),
            StaffEmail(e.AssignedDoctorId),
            e.IsAdmitted,
            e.Bed != null ? $"{e.Bed.Ward.Name} - Room {e.Bed.RoomNumber} - {e.Bed.BedNumber}" : null,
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
                e.Vitals.HeadCircumferenceCm,
                e.Vitals.RecordedAt,
                StaffName(e.Vitals.RecordedByNurseId),
                StaffEmail(e.Vitals.RecordedByNurseId)
            ) : null,
            e.InpatientCareOrders
                .OrderByDescending(order => order.OrderedAt)
                .Select(order => new CareOrderHistoryDto(
                    order.Type.ToString(),
                    order.Instructions,
                    order.MedicationName,
                    order.Dose,
                    order.Route,
                    order.Frequency,
                    order.IvFluid,
                    order.IvVolumeMl,
                    order.IvRateMlPerHour,
                    order.OrderedAt,
                    StaffName(order.OrderedByDoctorId),
                    order.Status.ToString(),
                    order.CompletedAt,
                    order.CompletedByNurseId == null ? null : StaffName(order.CompletedByNurseId)
                )).ToList(),
            e.LabRequests
                .OrderByDescending(request => request.RequestedAt)
                .Select(request => new LabResultDto(
                    request.Id,
                    request.TestName,
                    request.Result?.ResultValue ?? "Pending",
                    request.Result?.Remarks,
                    request.Status.ToString(),
                    request.RequestedAt,
                    StaffName(request.RequestedByDoctorId),
                    request.Result?.UploadedAt,
                    request.Result == null ? null : StaffName(request.Result.UploadedByLabTechId)
                )).ToList(),
            e.DiagnosticRequests
                .OrderByDescending(request => request.RequestedAt)
                .Select(request => new DiagnosticResultHistoryDto(
                    request.Id,
                    request.DiagnosticService.Name,
                    request.DiagnosticService.Department.ToString(),
                    request.ClinicalNotes,
                    request.Status.ToString(),
                    request.RequestedAt,
                    StaffName(request.RequestedByDoctorId),
                    request.Result?.CompletedAt,
                    request.Result == null ? null : StaffName(request.Result.VerifiedByStaffId),
                    request.Result?.Summary,
                    request.Result?.ImageUrl,
                    request.Result?.Remarks,
                    request.Result == null
                        ? new List<DiagnosticResultDetailHistoryDto>()
                        : request.Result.Details.Select(detail => new DiagnosticResultDetailHistoryDto(
                            detail.ParameterName,
                            detail.Value,
                            detail.Unit,
                            detail.ReferenceRange,
                            detail.Flag
                        )).ToList()
                )).ToList()
        )).ToList();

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
                    StaffName(e.ActorId),
                    e.ToStatus.ToString(),
                    e.Remark
                )).ToList()
        )).ToList();

        return new PatientHistoryDto(
            person.Id,
            person.FullName,
            person.DateOfBirth,
            encounterDtos,
            rxDtos,
            pageNumber,
            pageSize,
            totalEncounters
        );
    }
}