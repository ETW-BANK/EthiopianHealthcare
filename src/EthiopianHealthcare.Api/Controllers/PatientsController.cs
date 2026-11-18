using EthiopianHealthcare.Application.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Any logged-in staff can register a patient
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterPatientRequest request)
        {
            var personId = await _patientService.RegisterPatientAsync(request);
            return Ok(new { Message = "Patient registered successfully.", PersonId = personId });
        }

        [HttpPost("{personId}/issue-number")]
        [Authorize(Roles = "Doctor,Admin")] // Only clinical staff can issue numbers
        public async Task<IActionResult> IssueNumber(string personId)
        {
            // Extract the facility ID from the Doctor's JWT token!
            var facilityId = User.FindFirstValue("FacilityId")!;

            var result = await _patientService.IssuePatientNumberAsync(personId, facilityId);
            return Ok(result);
        }
    }
}