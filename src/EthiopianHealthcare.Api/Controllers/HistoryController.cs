using EthiopianHealthcare.Application.History;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly IPatientHistoryService _historyService;

        public HistoryController(IPatientHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet("{patientNumber}")]
        public async Task<IActionResult> GetHistory(
     string patientNumber,
     [FromQuery] int page = 1,
     [FromQuery] int pageSize = 10)
        {
            var history = await _historyService.GetHistoryByPatientNumberAsync(patientNumber, page, pageSize);

            if (history == null)
                return NotFound(new { Message = $"Patient number '{patientNumber}' not found." });

            return Ok(history);
        }
    }
}