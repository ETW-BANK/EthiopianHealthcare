using EthiopianHealthcare.Application.Patients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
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
            var facilityId = User.FindFirstValue("FacilityId")!;

            // 👇 Change this to call RegisterAndTriageAsync 👇
            var result = await _patientService.RegisterAndTriageAsync(request, facilityId);

            return Ok(new
            {
                Message = "Patient registered and sent to triage.",
                PersonId = result.PersonId,
                PatientNumber = result.PatientNumber
            });
        }

        [HttpPost("{personId}/issue-number")]
        [Authorize(Roles = "Doctor,Admin,Receptionist")]
        public async Task<IActionResult> IssueNumber(string personId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var result = await _patientService.IssuePatientNumberAsync(personId, facilityId);
            return Ok(result);
        }

        [HttpPost("{personId}/start-visit")]
        [Authorize(Roles = "Receptionist,Admin,Doctor")]
        public async Task<IActionResult> StartVisit(string personId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var encounterId = await _patientService.StartVisitAsync(personId, facilityId);
            return Ok(new { Message = "Patient added to Triage Queue.", EncounterId = encounterId });
        }
    }
}