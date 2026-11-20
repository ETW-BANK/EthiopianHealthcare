using EthiopianHealthcare.Application.Admin;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;


namespace EthiopianHealthcare.Infrastructure.Admin
{
    public class FacilityAdminService : IFacilityAdminService
    {
        private readonly HealthcareDbContext _db;

        public FacilityAdminService(HealthcareDbContext db) => _db = db;

        public async Task<InviteStaffResponse> InviteStaffAsync(InviteStaffRequest request, string facilityId, CancellationToken ct = default)
        {
            var exists = await _db.StaffMembers.AnyAsync(s => s.Email == request.Email, ct);
            if (exists) throw new InvalidOperationException("Email already in use.");

            // Generate a secure temporary password
            var tempPassword = Guid.NewGuid().ToString("N").Substring(0, 8); // e.g., "a1b2c3d4"

            var staff = new StaffMember
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                Email = request.Email.ToLowerInvariant(),
                PasswordHash = PasswordHasher.HashPassword(tempPassword),
                Role = request.Role,
                Specialty = request.Specialty,
                FacilityId = facilityId,
                IsActive = true,
                MustChangePassword = true, // Force them to change it on first login
                CreatedAt = DateTime.UtcNow
            };

            _db.StaffMembers.Add(staff);
            await _db.SaveChangesAsync(ct);

            return new InviteStaffResponse(staff.Id, tempPassword);
        }

        public async Task<List<object>> GetMyStaffAsync(string facilityId, CancellationToken ct = default)
        {
            return await _db.StaffMembers
                .AsNoTracking()
                .Where(s => s.FacilityId == facilityId)
                .Select(s => new { s.Id, s.FullName, s.Email, s.Role, s.Specialty })
                .ToListAsync<object>(ct);
        }
    }
}
