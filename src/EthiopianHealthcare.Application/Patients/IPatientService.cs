using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Application.Patients;

public record RegisterPatientRequest(
      string FullName,
      DateOnly DateOfBirth,
      PersonSex Sex,
      string? FaydaId,
      string? PassportNo,
      string? Phone,
      string? Region,
      string? KebeleId,          // <--- ADDED
      string? DriverLicenseNo    // <--- ADDED
  );
// Add this new DTO here
public record UpdatePatientRequest(
    string? FaydaId,
    string? KebeleId,
    string? DriverLicenseNo,
    string? Phone,
    string? PassportNo
);
public record IssueNumberResponse(
    string PatientNumber,
    string PersonId
);

public interface IPatientService
{
    Task<string> RegisterPatientAsync(RegisterPatientRequest request, bool forceRegister, CancellationToken ct = default);

    Task<IssueNumberResponse> IssuePatientNumberAsync(string personId, string facilityId, CancellationToken ct = default);

    // 👇 ADD THIS LINE 👇
    Task<(string PersonId, string PatientNumber)> RegisterAndTriageAsync(
               RegisterPatientRequest request,
               bool forceRegister,
               string facilityId,
               CancellationToken ct = default);
    Task<string> StartVisitAsync(string personId, string facilityId, CancellationToken ct = default);
    Task UpdatePatientAsync(string personId, UpdatePatientRequest request, CancellationToken ct = default);
}