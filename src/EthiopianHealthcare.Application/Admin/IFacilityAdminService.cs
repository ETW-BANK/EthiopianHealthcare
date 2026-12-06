using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Admin
{
    public record InviteStaffRequest(
    string FullName,
    string Email,
    string? Phone,
    string Role,
    string? Specialty
);

    public record InviteStaffResponse(
        string StaffId,
        string TemporaryPassword
    );

    public interface IFacilityAdminService
    {
        Task<InviteStaffResponse> InviteStaffAsync(InviteStaffRequest request, string facilityId, CancellationToken ct = default);
        Task<List<object>> GetMyStaffAsync(string facilityId, CancellationToken ct = default);

        // ADD THIS
        Task DeactivateStaffAsync(string staffId, string facilityId, string callerId, CancellationToken ct = default);

       Task UpdateStaffAsync(string staffId, string facilityId, string fullName, string? phone, string email, string role, string? specialty, CancellationToken ct = default);
    }
}
