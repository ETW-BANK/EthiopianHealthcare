using EthiopianHealthcare.Application.Triage;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Api.Controllers
{
   

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor,Nurse,Admin")] // Only clinical staff can see this
    public class TriageController : ControllerBase
    {
        private readonly ITriageService _triageService;
        private readonly HealthcareDbContext _db;

      
        public TriageController(ITriageService triageService,HealthcareDbContext db)
        {
            _triageService = triageService;
            _db = db;
        }

        [HttpGet("queue")]
        public async Task<IActionResult> GetQueue()
        {
            // Get the facility ID from the logged-in user's JWT token
            var facilityId = User.FindFirstValue("FacilityId")!;
            var queue = await _triageService.GetTriageQueueAsync(facilityId);
            return Ok(queue);
        }
        [HttpGet("doctors")]
        public async Task<IActionResult> GetAvailableDoctors()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            var doctors = await _db.StaffMembers
                .Where(s => s.FacilityId == facilityId && s.Role == "Doctor" && s.IsActive)
                .Select(s => new { s.Id, s.FullName, s.Specialty })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpPost("vitals")]
        public async Task<IActionResult> RecordVitals([FromBody] RecordVitalsRequest request)
        {
            var nurseId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _triageService.RecordVitalsAsync(request, nurseId);
            return Ok(new { Message = "Vitals recorded. Patient moved to Doctor's queue." });
        }
    }
}
