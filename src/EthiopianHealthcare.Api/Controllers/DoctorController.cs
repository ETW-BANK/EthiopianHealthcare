using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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

            var queue = await _db.Encounters
                .AsNoTracking()
                .Include(e => e.Person)
                .Include(e => e.PatientNumber) // <-- Add this
                .Include(e => e.Vitals)
                .Include(e => e.LabRequests)
                    .ThenInclude(lr => lr.Result)
                .Where(e => e.FacilityId == facilityId &&
                           (e.Status == EncounterStatus.WaitingForDoctor || e.Status == EncounterStatus.ResultsReadyForDoctor))
                .Select(e => new {
                    EncounterId = e.Id,
                    PatientName = e.Person.FullName,
                    PatientNumber = e.PatientNumber.Number, // <-- Add this
                    Status = e.Status,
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
                .ToListAsync();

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
    }
}
