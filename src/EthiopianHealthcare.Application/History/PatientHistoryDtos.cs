using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Application.History
{
    public record PatientHistoryDto(
         string PersonId,
         string FullName,
         DateOnly DateOfBirth,
         List<EncounterHistoryDto> Encounters,
         List<PrescriptionHistoryDto> Prescriptions
     );

    public record EncounterHistoryDto(
        string EncounterId,
        string FacilityCode,
        string FacilityName,
        DateTime StartedAt,
        string Status,                 // <--- ADDED THIS
        string? ClinicalSummary,
        string? Diagnosis,
        VitalsDto? Vitals,
        List<LabResultDto> LabResults
    );

    public record VitalsDto(
      string? BloodPressure,
      double? TemperatureCelsius,
      double? WeightKg,
      int? HeartRateBpm,
      int? RespiratoryRate,
      int? OxygenSaturation,
      int? PainLevel,
      double? HeightCm,
      double? Bmi,
      double? BloodGlucose,
      string? OrthostaticVitals,
      int? PeakFlow,
      double? HeadCircumferenceCm
  );

    public record LabResultDto(
        string TestName,
        string ResultValue,
        string? Remarks
    );

    public record PrescriptionHistoryDto(
        string PrescriptionId,
        string IssuingFacilityCode,
        string PrescriberId,
        DateTime PrescribedAt,
        PrescriptionStatus CurrentStatus,
        int CurrentVersion,
        List<PrescriptionItemDto> CurrentItems,
        List<PrescriptionTimelineEventDto> Timeline
    );

    public record PrescriptionItemDto(
        string DrugName,
        string Dose,
        string Frequency,
        int Quantity,
        bool IsSubstitution             // <--- ADDED THIS
    );

    public record PrescriptionTimelineEventDto(
        DateTime OccurredAt,
        string FacilityCode,
        string ActorType,
        string ToStatus,
        string? Remark
    );
}