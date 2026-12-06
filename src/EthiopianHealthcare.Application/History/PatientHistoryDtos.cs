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
        string Status,                 // <--- ADD THIS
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
      string SerialNumber,
      string IssuingFacilityCode,
      string PrescriberId,
      string PrescriberName,   // NEW
      string PrescriberEmail,  // NEW
      string PrescriberPhone,  // NEW
      DateTime PrescribedAt,
      PrescriptionStatus CurrentStatus,
      int CurrentVersion,
      string? Diagnosis,
      string? ClinicalServiceArea,
      List<PrescriptionItemDto> CurrentItems,
      List<PrescriptionTimelineEventDto> Timeline
  );

    public record PrescriptionItemDto(
        string DrugName,
        string Dose,
        string Frequency,
        int Quantity,
        bool IsSubstitution,
        string? DosageForm,          // NEW
        string? Route,               // NEW
        string? CompoundedDetails    // NEW
    );

    public record PrescriptionTimelineEventDto(
        DateTime OccurredAt,
        string FacilityCode,
        string ActorType,
        string ToStatus,
        string? Remark
    );
}