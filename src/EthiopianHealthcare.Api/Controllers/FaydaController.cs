using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Infrastructure;
using EthiopianHealthcare.Infrastructure.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaydaController : ControllerBase
    {
        private readonly IFaydaAuthService _faydaAuthService;
        private readonly HealthcareDbContext _db;
        private readonly IConfiguration _config;

        public FaydaController(IFaydaAuthService faydaAuthService, HealthcareDbContext db, IConfiguration config)
        {
            _faydaAuthService = faydaAuthService;
            _db = db;
            _config = config;
        }

        [HttpGet("login-url")]
        public IActionResult GetLoginUrl()
        {
            // Generate secure PKCE verifier and state (Store these in session/Redis in production)
            var codeVerifier = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            var state = Guid.NewGuid().ToString("N");

            var url = _faydaAuthService.GenerateAuthorizationUrl(state, codeVerifier);

            // Return the URL to the frontend, along with the verifier so the frontend can pass it back 
            // (In production, store the verifier in a secure HttpOnly Cookie or server session)
            return Ok(new { Url = url, CodeVerifier = codeVerifier });
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string codeVerifier)
        {
            // 1. Exchange code for Fayda User Info
            var (faydaId, fullName, phone) = await _faydaAuthService.ExchangeCodeForUserInfoAsync(code, codeVerifier);

            // 2. Check if Patient already exists by Fayda ID
            var person = await _db.Persons.FirstOrDefaultAsync(p => p.FaydaId == faydaId);

            if (person == null)
            {
                // 3. Register new patient automatically
                person = new Person
                {
                    Id = Guid.NewGuid().ToString(),
                    FaydaId = faydaId,
                    FullName = fullName,
                    Phone = phone,
                    DateOfBirth = new DateOnly(1990, 1, 1), // Fayda gives birthdate in the userinfo payload
                    Sex = Domain.Enums.PersonSex.Male,// Fayda gives gender in the userinfo payload
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "FAYDA_SYSTEM"
                };
                _db.Persons.Add(person);
                await _db.SaveChangesAsync();
            }

            // 4. Return your system's PersonId to the frontend so they can proceed with registration/encounter
            return Ok(new
            {
                Message = "Fayda verification successful",
                PersonId = person.Id,
                FullName = person.FullName
            });
        }
    }
}