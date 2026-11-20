using EthiopianHealthcare.Application.Pharmacy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PharmacyController : ControllerBase
    {
        private readonly IPharmacyLookupService _lookupService;

        public PharmacyController(IPharmacyLookupService lookupService)
        {
            _lookupService = lookupService;
        }

        /// <summary>
        /// Called by the pharmacy when a customer presents their patient number.
        /// Returns the patient's active prescriptions ready to be dispensed.
        /// </summary>
        [HttpGet("lookup/{patientNumber}")]
        public async Task<IActionResult> Lookup(string patientNumber)
        {
            var result = await _lookupService.LookupPatientAsync(patientNumber);

            if (result == null)
                return NotFound(new { Message = $"Patient number '{patientNumber}' not found." });

            // We removed the custom "no prescriptions" check. 
            // It will now always return the Patient object with an empty array if there are no prescriptions.
            return Ok(result);
        }
    }
}