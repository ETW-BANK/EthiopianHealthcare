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
                .Include(e => e.LabRequests)
                    .ThenInclude(lr => lr.Result)
                 .Where(e => e.FacilityId == facilityId &&
                           e.AssignedDoctorId == doctorId && // <--- STRICT CHECK
                           (
                               e.Status == EncounterStatus.WaitingForDoctor ||
                               e.Status == EncounterStatus.ResultsReadyForDoctor ||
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
                    Gender = e.Person.Sex.ToString(), // <--- ADD GENDER
                    DateOfBirth = e.Person.DateOfBirth, // <--- ADD DOB
                    Status = e.Status,
                    HasPendingSuggestion = _db.PharmacySuggestions.Any(s =>
                        s.Prescription.PersonId == e.PersonId &&
                        s.Status == SuggestionStatus.Pending &&
                        s.Prescription.IssuingFacilityId == facilityId),

                    // ADD ALL VITALS HERE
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
                        HeadCircumferenceCm = e.Vitals.HeadCircumferenceCm
                    } : null,
                    LabResults = e.LabRequests.Select(lr => new {
                        TestName = lr.TestName,
                        Result = lr.Result != null ? lr.Result.ResultValue : "Pending"
                    }).ToList()
                })
                // Order by status first, then by date (so completed/suggested patients go to bottom)
                .OrderBy(x => x.Status)
                .ToListAsync();

            return Ok(queue);
        }

        [HttpPost("{encounterId}/order-lab")]
        public async Task<IActionResult> OrderLab(string encounterId, [FromBody] List<string> testNames)
        {
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var encounter = await _db.Encounters.FindAsync(encounterId)
                ?? throw new InvalidOperationException("Encounter not found.");

            // UPDATED: Allow ordering labs even if the encounter was previously completed 
            // (e.g., if the doctor is reviewing a pharmacy suggestion and needs a new test).
            if (encounter.Status != EncounterStatus.WaitingForDoctor &&
                encounter.Status != EncounterStatus.ResultsReadyForDoctor &&
                encounter.Status != EncounterStatus.Completed)
            {
                throw new InvalidOperationException("Patient is not ready for lab orders.");
            }

            if (testNames == null || testNames.Count == 0)
                throw new InvalidOperationException("No lab tests provided.");

            foreach (var testName in testNames)
            {
                if (string.IsNullOrWhiteSpace(testName)) continue;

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

            // If the encounter was already completed, remove the end time so it becomes active again
            if (encounter.EndedAt.HasValue)
            {
                encounter.EndedAt = null;
            }

            await _db.SaveChangesAsync();
            // BROADCAST TO ALL DOCTORS
            await _hubContext.Clients.All.SendAsync("Lab Order Updated");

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
                .Where(s => s.Status == SuggestionStatus.Pending &&
                            s.Prescription.IssuingFacilityId == facilityId)
                .OrderBy(s => s.SuggestedAt)
                .Select(s => new
                {
                    SuggestionId = s.Id,
                    PrescriptionId = s.PrescriptionId,
                    PersonId = s.Prescription.PersonId, // THIS IS THE CRITICAL FIX
                    PatientName = s.Prescription.Person.FullName,
                    PatientNumber = s.Prescription.Person.PatientNumbers
                                        .OrderByDescending(pn => pn.IssuedAt)
                                        .Select(pn => pn.Number)
                                        .FirstOrDefault(),
                    OriginalDrugs = s.Prescription.Items
                                        .Where(i => i.Version == s.Prescription.Version)
                                        .Select(i => i.DrugName)
                                        .ToList(),
                    SuggestedDrugs = s.ProposedItems.Select(i => i.DrugName).ToList(),
                    Reason = s.Reason,
                    PharmacyName = s.PharmacyFacility.Name,
                    SuggestedAt = s.SuggestedAt
                })
                .ToListAsync();

            return Ok(suggestions);
        }
    }
}
