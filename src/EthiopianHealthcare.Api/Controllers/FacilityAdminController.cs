using EthiopianHealthcare.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "FacilityAdmin")] // ONLY Facility Admins can access this!
    public class FacilityAdminController : ControllerBase
    {
        private readonly IFacilityAdminService _adminService;

        public FacilityAdminController(IFacilityAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("staff")]
        public async Task<IActionResult> InviteStaff([FromBody] InviteStaffRequest request)
        {
            // Extract FacilityId from the JWT so they can ONLY add staff to their own hospital
            var facilityId = User.FindFirstValue("FacilityId")!;

            var result = await _adminService.InviteStaffAsync(request, facilityId);

            // In production, email this password to the staff member. For now, we return it so you can see it.
            return Ok(new
            {
                Message = "Staff invited successfully.",
                StaffId = result.StaffId,
                TemporaryPassword = result.TemporaryPassword
            });
        }
        [HttpDelete("staff/{staffId}")]
        public async Task<IActionResult> DeleteStaff(string staffId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var callerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!; // Get the logged-in user's ID

            await _adminService.DeactivateStaffAsync(staffId, facilityId, callerId);
            return Ok(new { Message = "Staff member deactivated successfully." });
        }
        public record UpdateStaffRequest(string FullName, string? Phone, string Email, string Role, string? Specialty);

        [HttpPut("staff/{staffId}")]
        public async Task<IActionResult> UpdateStaff(string staffId, [FromBody] UpdateStaffRequest request)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            await _adminService.UpdateStaffAsync(
                staffId,
                facilityId,
                request.FullName,
                request.Phone,
                request.Email,
                request.Role,
                request.Specialty);

            return Ok(new { Message = "Staff member updated successfully." });
        }
        [HttpGet("staff")]
        public async Task<IActionResult> GetMyStaff()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var staff = await _adminService.GetMyStaffAsync(facilityId);
            return Ok(staff);
        }
    }
}
