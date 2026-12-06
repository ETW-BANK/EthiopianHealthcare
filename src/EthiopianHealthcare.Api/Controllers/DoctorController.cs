using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{

    public record UpdateClinicalNotesRequest(string ClinicalSummary, string Diagnosis);


    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor")] // Only doctors can access this
    public class DoctorController : ControllerBase
    {
        private readonly HealthcareDbContext _db;
        private readonly IHubContext<NotificationHub> _hubContext;
        public DoctorController(HealthcareDbContext db, IHubContext<NotificationHub> hubContext)
        {
            _db = db;
            _hubContext = hubContext;
        }

        
[HttpGet("queue")]
public async Task<IActionResult> GetQueue()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var queue = await _db.Encounters
                .AsNoTracking()
                .Include(e => e.Person)
                .Include(e => e.PatientNumber)
                .Include(e => e.Vitals)
                .Include(e => e.Bed) // 👈 ADD THIS
                    .ThenInclude(b => b.Ward) // 👈 ADD THIS
                .Include(e => e.InpatientCareOrders) // 👈 ADD THIS
                .Include(e => e.LabRequests)
                    .ThenInclude(lr => lr.Result)
                .Include(e => e.DiagnosticRequests)
                    .ThenInclude(dr => dr.DiagnosticService)
                .Include(e => e.DiagnosticRequests)
                    .ThenInclude(dr => dr.Result)
                        .ThenInclude(result => result!.Details)
                .Where(e => e.FacilityId == facilityId &&
                           e.AssignedDoctorId == doctorId &&
                           (
                               e.Status == EncounterStatus.WaitingForDoctor ||
                               e.Status == EncounterStatus.ResultsReadyForDoctor ||
                               e.Status == EncounterStatus.WaitingForLab ||
                               e.Status == EncounterStatus.Inpatient || // 👈 ADD THIS LINE
                               _db.PharmacySuggestions.Any(s =>
                                   s.Prescription.PersonId == e.PersonId &&
                                   s.Status == SuggestionStatus.Pending &&
                                   s.Prescription.IssuingFacilityId == facilityId)
                           ))
                .Select(e => new {
                    EncounterId = e.Id,
                    PersonId = e.PersonId,
                    PatientName = e.Person.FullName,
                    PatientNumber = e.PatientNumber.Number,
                    Gender = e.Person.Sex.ToString(),
                    DateOfBirth = e.Person.DateOfBirth,
                    Status = e.Status,
                    StatusName = e.Status.ToString(),
                    IsAdmitted = e.IsAdmitted,

                    // 👈 NEW: Send Bed Info
                    BedInfo = e.Bed != null
                        ? $"{e.Bed.Ward.Name} - Room {e.Bed.RoomNumber} - {e.Bed.BedNumber}"
                        : null,

                    // 👈 NEW: Send Inpatient Care Orders
                    InpatientOrders = e.InpatientCareOrders
                        .OrderByDescending(o => o.OrderedAt)
                        .Select(o => new {
                            OrderId = o.Id,
                            Type = o.Type,
                            o.Instructions,
                            o.MedicationName,
                            o.Dose,
                            o.Route,
                            o.Frequency,
                            o.IvFluid,
                            o.IvVolumeMl,
                            o.IvRateMlPerHour,
                            o.OrderedAt,
                            Status = o.Status
                        }).ToList(),

                    HasPendingSuggestion = _db.PharmacySuggestions.Any(s =>
                        s.Prescription.PersonId == e.PersonId &&
                        s.Status == SuggestionStatus.Pending &&
                        s.Prescription.IssuingFacilityId == facilityId),
                    HasRejectedSuggestion = _db.PharmacySuggestions.Any(s =>
                        s.Prescription.PersonId == e.PersonId &&
                        s.Status == SuggestionStatus.Rejected &&
                        s.Prescription.IssuingFacilityId == facilityId),
                    Vitals = e.Vitals != null ? new
                    {
                        BP = e.Vitals.BloodPressure,
                        Temp = e.Vitals.TemperatureCelsius,
                        Weight = e.Vitals.WeightKg,
                        HeartRate = e.Vitals.HeartRateBpm,
                        RespiratoryRate = e.Vitals.RespiratoryRate,
                        OxygenSaturation = e.Vitals.OxygenSaturation,
                        PainLevel = e.Vitals.PainLevel,
                        HeightCm = e.Vitals.HeightCm,
                        Bmi = e.Vitals.Bmi,
                        BloodGlucose = e.Vitals.BloodGlucose,
                        OrthostaticVitals = e.Vitals.OrthostaticVitals,
                        PeakFlow = e.Vitals.PeakFlow,
                        HeadCircumferenceCm = e.Vitals.HeadCircumferenceCm,
                        RecordedAt = e.Vitals.RecordedAt,
                        RecordedByNurseName = _db.StaffMembers
                            .Where(staff => staff.Id == e.Vitals.RecordedByNurseId)
                            .Select(staff => staff.FullName)
                            .FirstOrDefault()
                    } : null,
                    LabResults = e.LabRequests.Select(lr => new {
                        TestName = lr.TestName,
                        Result = lr.Result != null ? lr.Result.ResultValue : "Pending"
                    }).ToList(),
                    DiagnosticResults = e.DiagnosticRequests.Select(dr => new {
                        RequestId = dr.Id,
                        TestName = dr.DiagnosticService.Name,
                        Status = dr.Status.ToString(),
                        Result = dr.Result == null ? null : new {
                            dr.Result.Summary,
                            dr.Result.ImageUrl,
                            dr.Result.Remarks,
                            dr.Result.CompletedAt,
                            Details = dr.Result.Details.Select(detail => new {
                                detail.ParameterName,
                                detail.Value,
                                detail.Unit,
                                detail.ReferenceRange,
                                detail.Flag
                            }).ToList()
                        }
                    }).ToList()
                })
                .OrderBy(x => x.Status)
                .ToListAsync();

            return Ok(queue);
        }

        [HttpPost("{encounterId}/order-lab")]
        public async Task<IActionResult> OrderLab(string encounterId, [FromBody] List<string> testNames)
        {
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var facilityId = User.FindFirstValue("FacilityId")!;

            var encounter = await _db.Encounters
                .FirstOrDefaultAsync(e => e.Id == encounterId && e.FacilityId == facilityId)
                ?? throw new InvalidOperationException("Encounter not found.");
            var isUnassignedLabAppointment = encounter.AssignedDoctorId == null &&
                encounter.Status == EncounterStatus.WaitingForLab &&
                encounter.RecordedBy == "Receptionist (Appointment Check-in)" &&
                await _db.Appointments.AnyAsync(a =>
                    a.PersonId == encounter.PersonId &&
                    a.FacilityId == facilityId &&
                    a.Type == AppointmentType.LabTest &&
                    a.Status == AppointmentStatus.CheckedIn);
            var requestedTests = testNames?
                .Where(testName => !string.IsNullOrWhiteSpace(testName))
                .Select(testName => testName.Trim())
                .ToList() ?? new List<string>();

            // Legacy checked-in lab appointments may not have had test names recorded.
            if (encounter.Status != EncounterStatus.WaitingForDoctor &&
                encounter.Status != EncounterStatus.ResultsReadyForDoctor &&
                encounter.Status != EncounterStatus.Completed &&
                !isUnassignedLabAppointment)
            {
                throw new InvalidOperationException("Patient is not ready for lab orders.");
            }

            if (requestedTests.Count == 0)
                throw new InvalidOperationException("No lab tests provided.");

            if (isUnassignedLabAppointment &&
                await _db.LabRequests.AnyAsync(lr => lr.EncounterId == encounterId && lr.Status == LabStatus.Requested))
                throw new InvalidOperationException("This visit already has pending lab orders.");

            foreach (var testName in requestedTests)
            {
                var labRequest = new LabRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    EncounterId = encounterId,
                    TestName = testName,
                    RequestedByDoctorId = doctorId,
                    RequestedAt = DateTime.UtcNow,
                    Status = LabStatus.Requested
                };

                _db.LabRequests.Add(labRequest);
            }

            // Move the patient back to the lab queue (waiting for results)
            encounter.Status = EncounterStatus.WaitingForLab;
            encounter.AssignedDoctorId ??= doctorId;

            // If the encounter was already completed, remove the end time so it becomes active again
            if (encounter.EndedAt.HasValue)
            {
                encounter.EndedAt = null;
            }

            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Lab tests ordered successfully." });
        }

        [HttpPost("{encounterId}/notes")]
        public async Task<IActionResult> UpdateNotes(string encounterId, [FromBody] UpdateClinicalNotesRequest request)
        {
            var encounter = await _db.Encounters.FindAsync(encounterId)
                ?? throw new InvalidOperationException("Encounter not found.");

            encounter.ClinicalSummary = request.ClinicalSummary;
            encounter.Diagnosis = request.Diagnosis;

            await _db.SaveChangesAsync();
            return Ok(new { Message = "Clinical notes saved." });
        }
        [HttpGet("pending-suggestions")]
        public async Task<IActionResult> GetPendingSuggestions()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            var suggestions = await _db.PharmacySuggestions
                .AsNoTracking()
                .Include(s => s.Prescription)
                    .ThenInclude(p => p.Person)
                .Include(s => s.Prescription)
                    .ThenInclude(p => p.Items)
                .Include(s => s.ProposedItems)
                .Include(s => s.PharmacyFacility)
                .Include(s => s.Pharmacist) // Ensure this navigation exists on the entity
                .Where(s => s.Status == SuggestionStatus.Pending &&
                            s.Prescription.IssuingFacilityId == facilityId)
                .OrderBy(s => s.SuggestedAt)
                .Select(s => new
                {
                    SuggestionId = s.Id,
                    PrescriptionId = s.PrescriptionId,
                    PersonId = s.Prescription.PersonId,
                    PatientName = s.Prescription.Person.FullName,
                    PatientNumber = s.Prescription.Person.PatientNumbers
                                        .OrderByDescending(pn => pn.IssuedAt)
                                        .Select(pn => pn.Number)
                                        .FirstOrDefault(),
                    OriginalDrugs = s.Prescription.Items
                                        .Where(i => i.Version == s.Prescription.Version)
                                        .Select(i => new {
                                            DrugName = i.DrugName,
                                            Dose = i.Dose,
                                            Frequency = i.Frequency
                                        })
                                        .ToList(),
                    SuggestedDrugs = s.ProposedItems.Select(i => new {
                        DrugName = i.DrugName,
                        Dose = i.Dose,
                        Frequency = i.Frequency,
                        Quantity = i.Quantity
                    }).ToList(),
                    Reason = s.Reason,
                    PharmacyName = s.PharmacyFacility.Name,
                    PharmacistName = s.Pharmacist != null ? s.Pharmacist.FullName : "Unknown",
                    PharmacistId = s.PharmacistId,
                    SuggestedAt = s.SuggestedAt
                })
                .ToListAsync();

            return Ok(suggestions);
        }

        [HttpPost("{encounterId}/discharge")]
        public async Task<IActionResult> DischargePatient(string encounterId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var encounter = await _db.Encounters.FirstOrDefaultAsync(e =>
                e.Id == encounterId &&
                e.FacilityId == facilityId &&
                e.AssignedDoctorId == doctorId);

            if (encounter == null)
                return NotFound(new { Message = "Patient encounter not found." });

            if (encounter.Status == Domain.Enums.EncounterStatus.Completed)
                return BadRequest(new { Message = "Patient is already discharged." });

            encounter.Status = Domain.Enums.EncounterStatus.Completed;
            encounter.IsAdmitted = false;
            encounter.EndedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Patient discharged successfully." });
        }

        [HttpGet("discharged")]
        public async Task<IActionResult> GetDischargedPatients()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var discharged = await _db.Encounters
                .AsNoTracking()
                .Include(e => e.Person)
                .Include(e => e.PatientNumber)
                .Where(e => e.FacilityId == facilityId &&
                            e.AssignedDoctorId == doctorId &&
                            e.Status == Domain.Enums.EncounterStatus.Completed)
                .OrderByDescending(e => e.EndedAt)
                .Take(50) // Limit to last 50 for performance
                .Select(e => new {
                    EncounterId = e.Id,
                    PatientName = e.Person.FullName,
                    PatientNumber = e.PatientNumber.Number,
                    DischargedAt = e.EndedAt
                })
                .ToListAsync();

            return Ok(discharged);
        }
    }
}
