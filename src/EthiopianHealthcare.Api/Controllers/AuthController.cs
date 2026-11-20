using EthiopianHealthcare.Application.Auth;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly HealthcareDbContext _db;  
        public AuthController(IAuthService authService, HealthcareDbContext db)
        {
            _authService = authService;
            _db = db;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
                return Unauthorized(new { Message = "Invalid email or password." });

            return Ok(response);
        }

        public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var success = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);

            if (!success) return BadRequest(new { Message = "Current password is incorrect." });
            return Ok(new { Message = "Password changed successfully." });
        }

        [HttpPost("reset-staff-password/{staffId}")]
        [Authorize(Roles = "FacilityAdmin,Admin")]
        public async Task<IActionResult> ResetStaffPassword(string staffId)
        {
            var callerFacilityId = User.FindFirstValue("FacilityId")!;
            var callerRole = User.FindFirstValue(ClaimTypes.Role);

            // Security check: Super Admin can reset anyone. Facility Admin can only reset their own staff.
            if (callerRole != "Admin")
            {
                var staff = await _db.StaffMembers.FindAsync(staffId);
                if (staff == null || staff.FacilityId != callerFacilityId)
                    return Unauthorized(new { Message = "You can only reset passwords for your own staff." });
            }

            var tempPassword = await _authService.GenerateTemporaryPasswordAsync(staffId);
            return Ok(new { Message = "Password reset successful.", TemporaryPassword = tempPassword });
        }
    }
}
