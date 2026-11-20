using EthiopianHealthcare.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Only Admins can access this
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("facilities")]
        public async Task<IActionResult> CreateFacility([FromBody] CreateFacilityRequest request)
        {
            var id = await _adminService.CreateFacilityAsync(request);
            return Ok(new { Message = "Facility created.", FacilityId = id });
        }

        [HttpGet("facilities")]
        public async Task<IActionResult> GetFacilities()
        {
            var facilities = await _adminService.GetFacilitiesAsync();
            return Ok(facilities);
        }

        [HttpPost("staff")]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequest request)
        {
            var result = await _adminService.CreateStaffAsync(request);
            return Ok(new
            {
                Message = "Staff member created.",
                StaffId = result.StaffId,
                TemporaryPassword = result.TempPassword
            });
        }

        [HttpGet("staff/{facilityId}")]
        public async Task<IActionResult> GetStaff(string facilityId)
        {
            var staff = await _adminService.GetStaffAsync(facilityId);
            return Ok(staff);
        }
    }
}