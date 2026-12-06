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
                Email = request.Email,
                PasswordHash = PasswordHasher.HashPassword(tempPassword),
                Role = request.Role,
                Specialty = request.Specialty,
                FacilityId = facilityId,
                Phone = request.Phone, // <--- ADDED
                MustChangePassword = true,
                IsActive = true,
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
                .Where(s => s.FacilityId == facilityId && s.IsActive == true) // <--- ADD THIS
                .Select(s => new { s.Id, s.FullName, s.Email,s.Phone, s.Role, s.Specialty })
                .ToListAsync<object>(ct);
        }

        public async Task DeactivateStaffAsync(string staffId, string facilityId, string callerId, CancellationToken ct = default)
        {
            // 1. Find the staff member (only within this facility)
            var staff = await _db.StaffMembers
                .FirstOrDefaultAsync(s => s.Id == staffId && s.FacilityId == facilityId, ct)
                ?? throw new InvalidOperationException("Staff member not found or belongs to another facility.");

            // 2. Prevent the Facility Admin from deleting themselves
            if (staffId == callerId)
            {
                throw new InvalidOperationException("You cannot deactivate your own account.");
            }

            // 3. Soft delete
            staff.IsActive = false;
            await _db.SaveChangesAsync(ct);

        }

        public async Task UpdateStaffAsync(string staffId, string facilityId, string fullName, string? phone, string email, string role, string? specialty, CancellationToken ct = default)
        {
            // 1. Find the staff member
            var staff = await _db.StaffMembers
                .FirstOrDefaultAsync(s => s.Id == staffId && s.FacilityId == facilityId, ct)
                ?? throw new InvalidOperationException("Staff member not found or belongs to another facility.");

            // 2. Validate the role
            var allowedRoles = new[] { "Doctor", "Nurse", "Pharmacist", "LabTech", "Receptionist" };
            if (!allowedRoles.Contains(role))
            {
                throw new InvalidOperationException($"Role '{role}' is not allowed. Allowed roles are: {string.Join(", ", allowedRoles)}");
            }

            // 3. Update only the editable fields directly on the tracked entity
            staff.FullName = fullName;
            staff.Phone = phone;
            staff.Email = email;
            staff.Role = role;
            staff.Specialty = specialty;

            // 4. Save changes
            await _db.SaveChangesAsync(ct);
        }
    }
}