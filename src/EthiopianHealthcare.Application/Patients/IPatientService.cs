using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Application.Patients;

public record RegisterPatientRequest(
    string FullName,
    DateOnly DateOfBirth,
    PersonSex Sex,
    string? FaydaId,
    string? PassportNo,
    string? Phone,
    string? Region
);

public record IssueNumberResponse(
    string PatientNumber,
    string PersonId
);

public interface IPatientService
{
    Task<string> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken ct = default);

    Task<IssueNumberResponse> IssuePatientNumberAsync(string personId, string facilityId, CancellationToken ct = default);

    // 👇 ADD THIS LINE 👇
    Task<(string PersonId, string PatientNumber)> RegisterAndTriageAsync(RegisterPatientRequest request, string facilityId, CancellationToken ct = default);

    Task<string> StartVisitAsync(string personId, string facilityId, CancellationToken ct = default);
}