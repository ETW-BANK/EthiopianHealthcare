using EthiopianHealthcare.Application.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EthiopianHealthcare.Infrastructure.Auth
{
    public class AuthService : IAuthService
    {
        private readonly HealthcareDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(HealthcareDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            // 1. Find the user by email
            var user = await _db.StaffMembers
                .Include(s => s.Facility)
                .FirstOrDefaultAsync(s => s.Email == request.Email && s.IsActive, ct);

            if (user == null) return null;

            // 2. Verify the password (We are using BCrypt)
            // Note: For our SQL seeded data, the hash is "PLACEHOLDER_HASH". 
            // We will update the seed later, but for now, let's just accept "password123" for testing.
            bool isPasswordValid = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash);
            // In production, you will use: BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                Console.WriteLine("--> API: Password invalid.");
                return null;
            }

            // 3. Generate the JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["JwtSettings:Secret"]!);

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new("FacilityId", user.FacilityId),
            new("FacilityCode", user.Facility.FacilityCode)
        };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["JwtSettings:ExpiryMinutes"]!)),
                Issuer = _config["JwtSettings:Issuer"],
                Audience = _config["JwtSettings:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new LoginResponse(
                tokenHandler.WriteToken(token),
                user.FullName,
                user.Role,
                user.Facility.FacilityCode
            );
        }
    }
}
