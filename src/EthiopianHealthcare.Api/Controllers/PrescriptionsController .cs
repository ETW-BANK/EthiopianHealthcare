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
    [Authorize(Roles = "Doctor")] // <-- Only Doctors can create
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionRequest request)
    {
        // Extract the Doctor's ID and Facility directly from the JWT Token!
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var facilityCode = User.FindFirstValue("FacilityCode")!;

        // We override whatever the client sent with the secure data from the token
        var secureRequest = request with
        {
            PrescriberId = doctorId,
            FacilityCode = facilityCode
        };

        var prescriptionId = await _prescriptionService.CreatePrescriptionAsync(secureRequest);

        // BROADCAST TO ALL DOCTORS
        await _hubContext.Clients.All.SendAsync("New Prescription Update");

        return Ok(new { Message = "Prescription created successfully.", PrescriptionId = prescriptionId });
    }

    [HttpPost("{id}/dispense")]
    [Authorize(Roles = "Pharmacist")] // <-- Only Pharmacists can dispense
    public async Task<IActionResult> Dispense(string id, [FromBody] DispenseRequest request)
    {
        var pharmacistId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyCode = User.FindFirstValue("FacilityCode")!;

        await _prescriptionService.DispenseAsync(id, pharmacistId, pharmacyCode);
        return Ok(new { Message = "Prescription dispensed successfully." });
    }

    [HttpPost("{id}/suggest")]
    [Authorize(Roles = "Pharmacist")] // <-- Only Pharmacists can suggest
    public async Task<IActionResult> Suggest(string id, [FromBody] SuggestRequest request)
    {
        var pharmacistId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyCode = User.FindFirstValue("FacilityCode")!;

        var suggestionId = await _prescriptionService.SuggestSubstituteAsync(
            id, pharmacistId, pharmacyCode, request.Reason, request.Items);
        // BROADCAST TO ALL DOCTORS
        await _hubContext.Clients.All.SendAsync("Suggestion Update Updated");
        return Ok(new { Message = "Substitute suggested.", SuggestionId = suggestionId });
    }

    [HttpPost("suggestions/{suggestionId}/approve")]
    [Authorize(Roles = "Doctor")] // <-- Only Doctors can approve
    public async Task<IActionResult> Approve(string suggestionId, [FromBody] DoctorDecisionRequest request)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _prescriptionService.ApproveSuggestionAsync(suggestionId, doctorId, request.Remark);

        // BROADCAST TO ALL DOCTORS
        await _hubContext.Clients.All.SendAsync("Suggestion Approved");
        return Ok(new { Message = "Suggestion approved. Prescription updated." });
    }

    [HttpPost("suggestions/{suggestionId}/reject")]
    [Authorize(Roles = "Doctor")] // <-- Only Doctors can reject
    public async Task<IActionResult> Reject(string suggestionId, [FromBody] DoctorDecisionRequest request)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        await _prescriptionService.RejectSuggestionAsync(suggestionId, doctorId, request.Remark);
        // BROADCAST TO ALL DOCTORS
        await _hubContext.Clients.All.SendAsync("Suggestion Rejected");
        return Ok(new { Message = "Suggestion rejected. Original prescription remains active." });
    }
}