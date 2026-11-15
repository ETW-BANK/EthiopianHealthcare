using EthiopianHealthcare.Application.Prescriptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionsController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }

        public record DispenseRequest(string PharmacistId, string PharmacyCode);
        public record SuggestRequest(string PharmacistId, string PharmacyCode, string Reason, List<SuggestionItemDto> Items);
        public record DoctorDecisionRequest(string DoctorId, string Remark);

        [HttpPost("{id}/dispense")]
        public async Task<IActionResult> Dispense(string id, [FromBody] DispenseRequest request)
        {
            await _prescriptionService.DispenseAsync(id, request.PharmacistId, request.PharmacyCode);
            return Ok(new { Message = "Prescription dispensed successfully." });
        }

        [HttpPost("{id}/suggest")]
        public async Task<IActionResult> Suggest(string id, [FromBody] SuggestRequest request)
        {
            // 👇 Capture the returned string
            var suggestionId = await _prescriptionService.SuggestSubstituteAsync(
                id, request.PharmacistId, request.PharmacyCode, request.Reason, request.Items);

            return Ok(new { Message = "Substitute suggested.", SuggestionId = suggestionId });
        }

        [HttpPost("suggestions/{suggestionId}/approve")]
        public async Task<IActionResult> Approve(string suggestionId, [FromBody] DoctorDecisionRequest request)
        {
            await _prescriptionService.ApproveSuggestionAsync(suggestionId, request.DoctorId, request.Remark);
            return Ok(new { Message = "Suggestion approved. Prescription updated." });
        }

        [HttpPost("suggestions/{suggestionId}/reject")]
        public async Task<IActionResult> Reject(string suggestionId, [FromBody] DoctorDecisionRequest request)
        {
            await _prescriptionService.RejectSuggestionAsync(suggestionId, request.DoctorId, request.Remark);
            return Ok(new { Message = "Suggestion rejected. Original prescription remains active." });
        }
    }
}
