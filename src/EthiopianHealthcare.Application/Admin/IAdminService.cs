using EthiopianHealthcare.Domain.Enums;


namespace EthiopianHealthcare.Application.Admin
{
    public record CreateFacilityRequest(
        string Name,
        FacilityType Type,
        string Region
    );

    public record CreateStaffRequest(
        string FullName,
        string Email,
        string Password,
        string Role,
        string FacilityId,
        string? Specialty
    );

    public interface IAdminService
    {
        Task<string> CreateFacilityAsync(CreateFacilityRequest request, CancellationToken ct = default);

        // Change this to return the tuple with the temp password!
        Task<(string StaffId, string TempPassword)> CreateStaffAsync(CreateStaffRequest request, CancellationToken ct = default);

        Task<List<object>> GetFacilitiesAsync(CancellationToken ct = default);
        Task<List<object>> GetStaffAsync(string facilityId, CancellationToken ct = default);
    }
}
