using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Admin
{
    public record InviteStaffRequest(
    string FullName,
    string Email,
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
    }
}
