namespace EthiopianHealthcare.Application.Lab
{
    public record LabQueueDto(
    string LabRequestId,
    string PatientName,
    string PatientNumber,
    string TestName,
    DateTime RequestedAt
);

    public record UploadResultRequest(
        string LabRequestId,
        string ResultValue,
        string? Remarks
    );

    public interface ILabService
    {
        Task<List<LabQueueDto>> GetLabQueueAsync(string facilityId, CancellationToken ct = default);
        Task UploadResultAsync(UploadResultRequest request, string labTechId, CancellationToken ct = default);
    }
}
