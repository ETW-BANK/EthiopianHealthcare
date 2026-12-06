using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Application.Prescriptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // <-- Requires a valid token for ALL endpoints in this controller
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;
    private readonly IHubContext<NotificationHub> _hubContext; // ADD THIS

    public PrescriptionsController(IPrescriptionService prescriptionService, IHubContext<NotificationHub> hubContext)
    {
        _prescriptionService = prescriptionService;
        _hubContext = hubContext;
    }

    // We removed DoctorId/PharmacistId from the records below
    public record DispenseRequest();
    public record SuggestRequest(string Reason, List<SuggestionItemDto> Items);
    public record DoctorDecisionRequest(string Remark);

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionRequest request)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var facilityCode = User.FindFirstValue("FacilityCode")!;

        var secureRequest = request with
        {
            PrescriberId = doctorId,
            FacilityCode = facilityCode
        };

        var prescriptionId = await _prescriptionService.CreatePrescriptionAsync(secureRequest);

        // FIX: Use the exact same string the frontend listens for
        await _hubContext.Clients.All.SendAsync("QueueUpdated");

        return Ok(new { Message = "Prescription created successfully.", PrescriptionId = prescriptionId });
    }

    [HttpPost("{id}/dispense")]
    [Authorize(Roles = "Pharmacist")] // <-- Only Pharmacists can dispense
    public async Task<IActionResult> Dispense(string id, [FromBody] DispenseRequest request)
    {
        var pharmacistId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyCode = User.FindFirstValue("FacilityCode")!;

        await _prescriptionService.DispenseAsync(id, pharmacistId, pharmacyCode);
        await _hubContext.Clients.All.SendAsync("QueueUpdated");
        return Ok(new { Message = "Prescription dispensed successfully." });
    }
    [HttpPost("{id}/suggest")]
    [Authorize] // Temporarily remove the role restriction for debugging
    public async Task<IActionResult> Suggest(string id, [FromBody] SuggestRequest request)
    {
        var pharmacistId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyCode = User.FindFirstValue("FacilityCode")!;
        var role = User.FindFirstValue(ClaimTypes.Role);

        // Debugging: Verify the token has the right data
        if (string.IsNullOrEmpty(pharmacyCode))
        {
            return BadRequest(new { Message = "Your account does not have a FacilityCode assigned in the JWT token." });
        }

        if (role != "Pharmacist" && role != "Admin")
        {
            return StatusCode(403, new { Message = $"Access Denied. Your role is '{role}', but 'Pharmacist' is required." });
        }

        try
        {
            var suggestionId = await _prescriptionService.SuggestSubstituteAsync(
                id, pharmacistId, pharmacyCode, request.Reason, request.Items);

            // Broadcast so the doctor sees the new suggestion
            await _hubContext.Clients.All.SendAsync("QueueUpdated");
            return Ok(new { Message = "Substitute suggested.", SuggestionId = suggestionId });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("suggestions/{suggestionId}/approve")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Approve(string suggestionId, [FromBody] DoctorDecisionRequest request)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _prescriptionService.ApproveSuggestionAsync(suggestionId, doctorId, request.Remark);

        // FIX: Standardize the name
        await _hubContext.Clients.All.SendAsync("QueueUpdated");
        return Ok(new { Message = "Suggestion approved. Prescription updated." });
    }

    [HttpPost("suggestions/{suggestionId}/reject")]
    [Authorize(Roles = "Doctor")] // <-- Only Doctors can reject
    public async Task<IActionResult> Reject(string suggestionId, [FromBody] DoctorDecisionRequest request)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _prescriptionService.RejectSuggestionAsync(suggestionId, doctorId, request.Remark);
        // BROADCAST TO ALL DOCTORS
        await _hubContext.Clients.All.SendAsync("QueueUpdated");
        return Ok(new { Message = "Suggestion rejected. Original prescription remains active." });
    }
}