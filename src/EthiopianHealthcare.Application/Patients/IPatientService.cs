using EthiopianHealthcare.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Patients
{
    public record RegisterPatientRequest(
    string FullName,
    DateOnly DateOfBirth,
    Gender Sex,
    string? FaydaId,
    string? PassportNo,
    string? Phone,
    string? Region
);

    public record IssueNumberResponse(
        string PatientNumber, // e.g., HSP-BL01-00001-7
        string PersonId
    );

    public interface IPatientService
    {
        Task<string> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken ct = default);

        Task<IssueNumberResponse> IssuePatientNumberAsync(string personId, string facilityId, CancellationToken ct = default);
    }
}
