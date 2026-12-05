using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Application.Patients;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly HealthcareDbContext _db;
        private readonly IHubContext<NotificationHub> _hubContext; // ADD
        public record RegisterRequestWrapper(RegisterPatientRequest Patient, bool ForceRegister);
        public record AssignBedRequest(string BedId);

        public PatientsController(IPatientService patientService, HealthcareDbContext db, IHubContext<NotificationHub> hubContext)
        {
            _patientService = patientService;
            _db = db;
            _hubContext = hubContext;
        }

        [HttpPost("{personId}/assign-bed")]
        [Authorize(Roles = "Nurse,Receptionist,Admin")]
        public async Task<IActionResult> AssignBed(string personId, [FromBody] AssignBedRequest request)
        {
            // 1. Find the active encounter
            var encounter = await _db.Encounters
                .FirstOrDefaultAsync(e => e.PersonId == personId && e.Status != Domain.Enums.EncounterStatus.Completed)
                ?? throw new InvalidOperationException("No active encounter found for this patient.");

            if (!encounter.IsAdmitted)
                throw new InvalidOperationException("This patient has not been admitted by a doctor yet.");

            // 2. Verify the bed exists and is available
            var bed = await _db.Beds.Include(b => b.Ward).FirstOrDefaultAsync(b => b.Id == request.BedId);
            if (bed == null || bed.Status != "Available")
                throw new InvalidOperationException("Bed is not available.");

            // 3. Assign the bed
            bed.Status = "Occupied";
            encounter.BedId = bed.Id;
            encounter.Status = Domain.Enums.EncounterStatus.Inpatient;

            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = $"Patient assigned to {bed.Ward.Name} - Room {bed.RoomNumber} - {bed.BedNumber}" });
        }
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterRequestWrapper wrapper)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            // This will now compile perfectly
            var result = await _patientService.RegisterAndTriageAsync(wrapper.Patient, wrapper.ForceRegister, facilityId);

            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new
            {
                Message = "Patient registered and sent to triage.",
                PersonId = result.PersonId,
                PatientNumber = result.PatientNumber
            });
        }

        [HttpPost("{personId}/issue-number")]
        [Authorize(Roles = "Doctor,Admin,Receptionist")]
        public async Task<IActionResult> IssueNumber(string personId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var result = await _patientService.IssuePatientNumberAsync(personId, facilityId);
            return Ok(result);
        }

        [HttpPost("{personId}/start-visit")]
        [Authorize(Roles = "Receptionist,Admin,Doctor")]
        public async Task<IActionResult> StartVisit(string personId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var encounterId = await _patientService.StartVisitAsync(personId, facilityId);

            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Patient added to Triage Queue.", EncounterId = encounterId });
        }

        // ── NEW: National Search for Duplicate Detection ──
        [HttpGet("search")]
        public async Task<IActionResult> SearchPatient([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return BadRequest("Query is required.");

            var searchTerm = query.Trim().ToLower();

            var patients = await _db.Persons
                .AsNoTracking()
                .Where(p =>
                    (p.FaydaId != null && p.FaydaId.Contains(searchTerm)) ||
                    (p.PassportNo != null && p.PassportNo.Contains(searchTerm)) ||    // <--- Added
                    (p.KebeleId != null && p.KebeleId.Contains(searchTerm)) ||
                    (p.DriverLicenseNo != null && p.DriverLicenseNo.Contains(searchTerm)) ||
                    (p.Phone != null && p.Phone.Contains(searchTerm)) ||
                    p.FullName.ToLower().Contains(searchTerm) ||
                    p.PatientNumbers.Any(pn => pn.Number.ToLower().Contains(searchTerm)))
                .Select(p => new
                {
                    PersonId = p.Id,
                    FullName = p.FullName,
                    FaydaId = p.FaydaId,
                    PassportNo = p.PassportNo,                 // <--- Added
                    KebeleId = p.KebeleId,
                    DriverLicenseNo = p.DriverLicenseNo,
                    Phone = p.Phone,
                    Sex = p.Sex.ToString(),                    // <--- Added
                    DateOfBirth = p.DateOfBirth,
                    PatientNumbers = p.PatientNumbers.Select(pn => new {
                        Number = pn.Number,
                        FacilityName = pn.IssuingFacility.Name
                    }).ToList()
                })
                .Take(20)
                .ToListAsync();

            return Ok(patients);
        }
        [HttpPut("{personId}")]
        [Authorize(Roles = "Receptionist,Admin,Doctor")]
        public async Task<IActionResult> UpdatePatient(string personId, [FromBody] UpdatePatientRequest request)
        {
            await _patientService.UpdatePatientAsync(personId, request);
            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Patient updated successfully." });
        }
        // ── NEW: Add existing patient to current hospital's queue ──
        [HttpPost("{personId}/visit-here")]
        public async Task<IActionResult> StartVisitHere(string personId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var encounterId = await _patientService.StartVisitAsync(personId, facilityId);

            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Patient added to Triage Queue.", EncounterId = encounterId });
        }
    }
}