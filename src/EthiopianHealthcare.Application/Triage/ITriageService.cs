
namespace EthiopianHealthcare.Application.Triage
{
    public record RecordVitalsRequest(
 string EncounterId,
    string AssignedDoctorId,
    string? BloodPressure,
    int? HeartRateBpm,
    int? RespiratoryRate,
    double? TemperatureCelsius,
    int? OxygenSaturation,
    int? PainLevel,
    double? HeightCm,
    double? WeightKg,
    double? Bmi,
    double? BloodGlucose,
    string? OrthostaticVitals,
    int? PeakFlow,
    double? HeadCircumferenceCm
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
