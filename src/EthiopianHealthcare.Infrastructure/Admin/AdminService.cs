using EthiopianHealthcare.Application.Admin;
using EthiopianHealthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Infrastructure.Admin
{
    public class AdminService : IAdminService
    {
        private readonly HealthcareDbContext _db;

        public AdminService(HealthcareDbContext db) => _db = db;

        public async Task<string> CreateFacilityAsync(CreateFacilityRequest request, CancellationToken ct = default)
        {
            // 1. Generate Smart Facility Code
            string prefix = "";
            var words = request.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length > 1)
            {
                prefix = string.Concat(words.Select(w => char.ToUpperInvariant(w[0])));
                if (prefix.Length > 4) prefix = prefix.Substring(0, 4);
            }
            else
            {
                prefix = request.Name.Substring(0, Math.Min(3, request.Name.Length)).ToUpperInvariant();
            }

            var existingFacilities = await _db.Facilities
                .Where(f => f.FacilityCode.StartsWith(prefix))
                .Select(f => f.FacilityCode)
                .ToListAsync(ct);

            string finalCode = prefix;
            if (existingFacilities.Any())
            {
                int maxSequence = 0;
                foreach (var code in existingFacilities)
                {
                    var parts = code.Split('-');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int seq))
                    {
                        if (seq > maxSequence) maxSequence = seq;
                    }
                }
                finalCode = $"{prefix}-{(maxSequence + 1):D3}";
            }
            else
            {
                finalCode = $"{prefix}-001";
            }

            // 2. Create the Facility
            var facility = new Facility
            {
                Id = Guid.NewGuid().ToString(),
                FacilityCode = finalCode,
                Name = request.Name.ToUpper(),
                Type = request.Type,
                Region = request.Region,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "ADMIN"
            };

            _db.Facilities.Add(facility);

            _db.PatientNumberCounters.Add(new PatientNumberCounter
            {
                FacilityId = facility.Id,
                LastValue = 0,
                BlockSize = 1
            });

            await _db.SaveChangesAsync(ct);
            return facility.Id;
        }

        public async Task<(string StaffId, string TempPassword)> CreateStaffAsync(CreateStaffRequest request, CancellationToken ct = default)
        {
            var exists = await _db.StaffMembers.AnyAsync(s => s.Email == request.Email, ct);
            if (exists) throw new InvalidOperationException("Email already in use.");

            var tempPassword = Guid.NewGuid().ToString("N").Substring(0, 8);

            var staff = new StaffMember
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                Email = request.Email.ToLowerInvariant(),
                PasswordHash = EthiopianHealthcare.Infrastructure.Auth.PasswordHasher.HashPassword(tempPassword),
                Role = request.Role,
                Specialty = request.Specialty,
                FacilityId = request.FacilityId,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.StaffMembers.Add(staff);
            await _db.SaveChangesAsync(ct);

            return (staff.Id, tempPassword);
        }
        public async Task<List<object>> GetFacilitiesAsync(CancellationToken ct = default)
        {
            return await _db.Facilities
                .AsNoTracking()
                .Select(f => new { f.Id, f.FacilityCode, f.Name, f.Type, f.Region })
                .ToListAsync<object>(ct);
        }

        public async Task<List<object>> GetStaffAsync(string facilityId, CancellationToken ct = default)
        {
            return await _db.StaffMembers
                .AsNoTracking()
                .Where(s => s.FacilityId == facilityId)
                .Select(s => new { s.Id, s.FullName, s.Email, s.Role, s.Specialty })
                .ToListAsync<object>(ct);
        }
    }
}
