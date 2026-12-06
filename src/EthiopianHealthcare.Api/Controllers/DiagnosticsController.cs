using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DiagnosticsController : ControllerBase
    {
        private readonly HealthcareDbContext _db;
        private readonly IHubContext<NotificationHub> _hubContext;

        public DiagnosticsController(HealthcareDbContext db, IHubContext<NotificationHub> hubContext)
        {
            _db = db;
            _hubContext = hubContext;
        }

        // 1. Get the Catalog (For Doctor UI)
        [HttpGet("catalog")]
        public async Task<IActionResult> GetCatalog()
        {
            var services = await _db.DiagnosticServices
                .Include(s => s.Parameters)
                .Select(s => new {
                    s.Id,
                    s.Name,
                    Department = s.Department.ToString(),
                    s.Category,
                    s.RequiresParameters,
                    Parameters = s.Parameters.Select(p => new {
                        p.Id,
                        p.Name,
                        InputType = p.InputType.ToString(),
                        p.Unit,
                        p.MinNormal,
                        p.MaxNormal,
                        p.DropdownOptionsJson
                    }).ToList()
                })
                .ToListAsync();

            return Ok(services);
        }

        // 2. Order a Diagnostic (Doctor)
        public record OrderDiagnosticRequest(string EncounterId, string DiagnosticServiceId, string? ClinicalNotes);

        [HttpPost("order")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> OrderDiagnostic([FromBody] OrderDiagnosticRequest request)
        {
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var facilityId = User.FindFirstValue("FacilityId")!;
            var encounter = await _db.Encounters
                .FirstOrDefaultAsync(e => e.Id == request.EncounterId && e.FacilityId == facilityId);
            if (encounter == null) return NotFound("Encounter not found.");

            var order = new DiagnosticRequest
            {
                Id = Guid.NewGuid().ToString(),
                EncounterId = request.EncounterId,
                DiagnosticServiceId = request.DiagnosticServiceId,
                ClinicalNotes = request.ClinicalNotes,
                RequestedByDoctorId = doctorId,
                Status = DiagnosticStatus.Requested
            };

            _db.DiagnosticRequests.Add(order);
            if (encounter.Status != EncounterStatus.Inpatient)
            {
                encounter.Status = EncounterStatus.WaitingForLab;
                encounter.AssignedDoctorId ??= doctorId;
                encounter.EndedAt = null;
            }
            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Diagnostic ordered successfully." });
        }

        // 3. Get Queue (Lab/Radiology Tech)
        [HttpGet("queue/{department}")]
        [Authorize(Roles = "LabTech,Doctor,Admin")]
        public async Task<IActionResult> GetQueue(ServiceDepartment department)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            var queue = await _db.DiagnosticRequests
                .Include(r => r.DiagnosticService)
                .Include(r => r.Encounter).ThenInclude(e => e.Person)
                .Where(r => r.Status == DiagnosticStatus.Requested &&
                            r.Encounter.FacilityId == facilityId &&
                            r.DiagnosticService.Department == department)
                .Select(r => new {
                    RequestId = r.Id,
                    PatientName = r.Encounter.Person.FullName,
                    ServiceName = r.DiagnosticService.Name,
                    r.ClinicalNotes,
                    RequestedAt = r.RequestedAt,
                    Parameters = r.DiagnosticService.Parameters.Select(p => new {
                        p.Id,
                        p.Name,
                        p.InputType,
                        p.Unit,
                        p.MinNormal,
                        p.MaxNormal,
                        p.DropdownOptionsJson
                    }).ToList(),
                    RequiresParameters = r.DiagnosticService.RequiresParameters
                })
                .ToListAsync();

            return Ok(queue);
        }

        // 4. Submit Result (Lab/Radiology Tech)
        public record ResultDetailDto(string ParameterId, string Value, string? Flag);
        public record SubmitResultRequest(string RequestId, string? Summary, string? ImageUrl, string? Remarks, List<ResultDetailDto> Details);

        [HttpPost("submit-result")]
        [Authorize(Roles = "LabTech,Admin")]
        public async Task<IActionResult> SubmitResult([FromBody] SubmitResultRequest request)
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var diagRequest = await _db.DiagnosticRequests
                .Include(r => r.DiagnosticService).ThenInclude(s => s.Parameters)
                .FirstOrDefaultAsync(r => r.Id == request.RequestId);

            if (diagRequest == null) return NotFound("Request not found.");

            var result = new DiagnosticResult
            {
                Id = Guid.NewGuid().ToString(),
                DiagnosticRequestId = request.RequestId,
                Summary = request.Summary,
                ImageUrl = request.ImageUrl,
                Remarks = request.Remarks,
                VerifiedByStaffId = staffId,
                Details = request.Details.Select(d => {
                    var param = diagRequest.DiagnosticService.Parameters.First(p => p.Id == d.ParameterId);
                    return new DiagnosticResultDetail
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParameterName = param.Name,
                        Value = d.Value,
                        Unit = param.Unit,
                        ReferenceRange = param.MinNormal.HasValue ? $"{param.MinNormal} - {param.MaxNormal}" : null,
                        Flag = d.Flag
                    };
                }).ToList()
            };

            _db.DiagnosticResults.Add(result);
            diagRequest.Status = DiagnosticStatus.Completed;

            await _db.SaveChangesAsync();
            var hasPendingDiagnostics = await _db.DiagnosticRequests.AnyAsync(r =>
                r.EncounterId == diagRequest.EncounterId && r.Status != DiagnosticStatus.Completed);
            var hasPendingLabRequests = await _db.LabRequests.AnyAsync(r =>
                r.EncounterId == diagRequest.EncounterId && r.Status == LabStatus.Requested);
            if (!hasPendingDiagnostics && !hasPendingLabRequests)
            {
                var encounter = await _db.Encounters.FindAsync(diagRequest.EncounterId);
                if (encounter?.Status == EncounterStatus.WaitingForLab)
                {
                    encounter.Status = EncounterStatus.ResultsReadyForDoctor;
                    await _db.SaveChangesAsync();
                }
            }
            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Result submitted successfully." });
        }
    }
}

