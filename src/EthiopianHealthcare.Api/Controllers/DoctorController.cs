using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        public DoctorController(HealthcareDbContext db) => _db = db;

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
                           // Only show patients assigned to this doctor, OR unassigned
                           (e.AssignedDoctorId == doctorId || e.AssignedDoctorId == null) &&
                           (e.Status == EncounterStatus.WaitingForDoctor || e.Status == EncounterStatus.ResultsReadyForDoctor))
                .Select(e => new {
                    EncounterId = e.Id,
                    PatientName = e.Person.FullName,
                    PatientNumber = e.PatientNumber.Number,
                    Status = e.Status,
                    HasPendingSuggestion = _db.PharmacySuggestions.Any(s =>
                        s.Prescription.PersonId == e.PersonId &&
                        s.Status == SuggestionStatus.Pending &&
                        s.Prescription.IssuingFacilityId == facilityId),
                    Vitals = e.Vitals != null ? new
                    {
                        BP = e.Vitals.BloodPressure,
                        Temp = e.Vitals.TemperatureCelsius,
                        Weight = e.Vitals.WeightKg,
                        HeartRate = e.Vitals.HeartRateBpm
                    } : null,
                    LabResults = e.LabRequests.Select(lr => new {
                        TestName = lr.TestName,
                        Result = lr.Result != null ? lr.Result.ResultValue : "Pending"
                    }).ToList()
                })
                .ToListAsync(); // <-- This should now work perfectly

            return Ok(queue);
        }

        [HttpPost("{encounterId}/order-lab")]
        public async Task<IActionResult> OrderLab(string encounterId, [FromBody] List<string> testNames)
        {
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var encounter = await _db.Encounters.FindAsync(encounterId)
                ?? throw new InvalidOperationException("Encounter not found.");

            // Allow ordering labs if they are waiting for the doctor OR waiting for lab results (to add more tests)
            if (encounter.Status != EncounterStatus.WaitingForDoctor && encounter.Status != EncounterStatus.ResultsReadyForDoctor)
                throw new InvalidOperationException("Patient is not ready for lab orders.");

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

            // Move the patient to the lab queue
            encounter.Status = EncounterStatus.WaitingForLab;
            await _db.SaveChangesAsync();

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

            // Fetch suggestions that are pending and belong to prescriptions issued at this facility
            var suggestions = await _db.PharmacySuggestions
                .AsNoTracking()
                .Include(s => s.Prescription)
                    .ThenInclude(p => p.Person)
                .Include(s => s.ProposedItems)
                .Include(s => s.PharmacyFacility)
                .Where(s => s.Status == SuggestionStatus.Pending && s.Prescription.IssuingFacilityId == facilityId)
                .Select(s => new
                {
                    SuggestionId = s.Id,
                    PrescriptionId = s.PrescriptionId,
                    PatientName = s.Prescription.Person.FullName,
                    OriginalDrugs = s.Prescription.Items.Where(i => i.Version == s.Prescription.Version).Select(i => i.DrugName).ToList(),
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
