using EthiopianHealthcare.Application.Lab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "LabTech,Admin,Doctor")] // Allow Doctor to see results if needed
    public class LabController : ControllerBase
    {
        private readonly ILabService _labService;

        public LabController(ILabService labService)
        {
            _labService = labService;
        }

        [HttpGet("queue")]
        public async Task<IActionResult> GetQueue()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var queue = await _labService.GetLabQueueAsync(facilityId);
            return Ok(queue);
        }

        [HttpPost("upload-result")]
        public async Task<IActionResult> UploadResult([FromBody] UploadResultRequest request)
        {
            var labTechId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _labService.UploadResultAsync(request, labTechId);
            return Ok(new { Message = "Result uploaded. Patient sent back to Doctor." });
        }
    }
}
