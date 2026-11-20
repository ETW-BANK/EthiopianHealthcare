using EthiopianHealthcare.Application.Triage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Doctor,Nurse,Admin")] // Only clinical staff can see this
    public class TriageController : ControllerBase
    {
        private readonly ITriageService _triageService;

        public TriageController(ITriageService triageService)
        {
            _triageService = triageService;
        }

        [HttpGet("queue")]
        public async Task<IActionResult> GetQueue()
        {
            // Get the facility ID from the logged-in user's JWT token
            var facilityId = User.FindFirstValue("FacilityId")!;
            var queue = await _triageService.GetTriageQueueAsync(facilityId);
            return Ok(queue);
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
