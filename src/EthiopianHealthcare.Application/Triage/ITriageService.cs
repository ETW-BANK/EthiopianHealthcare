using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Triage
{
    public record RecordVitalsRequest(
    string EncounterId,
    string BloodPressure,
    double TemperatureCelsius,
    double WeightKg,
    int HeartRateBpm,
     string? AssignedDoctorId
);

    public record TriageQueueDto(
        string EncounterId,
        string PatientName,
        string PatientNumber,
        DateTime ArrivalTime
    );

    public interface ITriageService
    {
        Task<List<TriageQueueDto>> GetTriageQueueAsync(string facilityId, CancellationToken ct = default);
        Task RecordVitalsAsync(RecordVitalsRequest request, string nurseId, CancellationToken ct = default);
    }
}
