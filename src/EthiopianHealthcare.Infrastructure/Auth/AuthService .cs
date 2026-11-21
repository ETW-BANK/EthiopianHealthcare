using EthiopianHealthcare.Application.Auth;
using EthiopianHealthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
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
            new("FacilityCode", user.Facility.FacilityCode),
             new Claim("FacilityName", user.Facility.Name ?? "")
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
                user.Facility.FacilityCode,
                user.MustChangePassword,
                user.Facility?.Name
            );
        }

        // In AuthService.cs
        public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword, CancellationToken ct = default)
        {
            var user = await _db.StaffMembers.FindAsync(new object[] { userId }, ct);
            if (user == null) return false;

            // Verify current password
            if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
                return false;

            // Update to new password
            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            user.MustChangePassword = false; // They have now set their own password

            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<string> GenerateTemporaryPasswordAsync(string staffId, CancellationToken ct = default)
        {
            var user = await _db.StaffMembers.FindAsync(new object[] { staffId }, ct)
                ?? throw new InvalidOperationException("User not found.");

            // Generate a secure temp password (e.g., "a1b2c3d4")
            var tempPassword = Guid.NewGuid().ToString("N").Substring(0, 8);

            user.PasswordHash = PasswordHasher.HashPassword(tempPassword);
            user.MustChangePassword = true; // Force them to change it again

            await _db.SaveChangesAsync(ct);
            return tempPassword;
        }
    }
}
