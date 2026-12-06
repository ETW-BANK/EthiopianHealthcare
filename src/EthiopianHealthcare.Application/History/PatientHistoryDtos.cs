using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Application.History
{
    public record PatientHistoryDto(
         string PersonId,
         string FullName,
         DateOnly DateOfBirth,
         List<EncounterHistoryDto> Encounters,
         List<PrescriptionHistoryDto> Prescriptions,
         int PageNumber,
         int PageSize,
         int TotalEncounters
     );

    public record EncounterHistoryDto(
        string EncounterId,
        string FacilityCode,
        string FacilityName,
        DateTime StartedAt,
        DateTime CreatedAt,
        DateTime? EndedAt,
        string Status,
        string? ClinicalSummary,
        string? Diagnosis,
        string RecordedBy,
        string? AssignedDoctorName,
        string? AssignedDoctorEmail,
        bool IsAdmitted,
        string? BedInfo,
        VitalsDto? Vitals,
        List<CareOrderHistoryDto> CareOrders,
        List<LabResultDto> LabResults,
        List<DiagnosticResultHistoryDto> DiagnosticResults
    );

    public record CareOrderHistoryDto(
        string Type,
        string Instructions,
        string? MedicationName,
        string? Dose,
        string? Route,
        string? Frequency,
        string? IvFluid,
        decimal? IvVolumeMl,
        decimal? IvRateMlPerHour,
        DateTime OrderedAt,
        string OrderedByDoctorName,
        string Status,
        DateTime? CompletedAt,
        string? CompletedByNurseName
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
        double? HeadCircumferenceCm,
        DateTime RecordedAt,
        string RecordedByNurseName,
        string? RecordedByNurseEmail
    );

    public record LabResultDto(
        string RequestId,
        string TestName,
        string ResultValue,
        string? Remarks,
        string Status,
        DateTime RequestedAt,
        string RequestedByDoctorName,
        DateTime? UploadedAt,
        string? UploadedByLabTechName
    );

    public record DiagnosticResultHistoryDto(
        string RequestId,
        string TestName,
        string Department,
        string? ClinicalNotes,
        string Status,
        DateTime RequestedAt,
        string RequestedByDoctorName,
        DateTime? CompletedAt,
        string? VerifiedByStaffName,
        string? Summary,
        string? ImageUrl,
        string? Remarks,
        List<DiagnosticResultDetailHistoryDto> Details
    );

    public record DiagnosticResultDetailHistoryDto(
        string ParameterName,
        string Value,
        string? Unit,
        string? ReferenceRange,
        string? Flag
    );

    public record PrescriptionHistoryDto(
      string PrescriptionId,
      string SerialNumber,
      string IssuingFacilityCode,
      string PrescriberId,
      string PrescriberName,
      string PrescriberEmail,
      string PrescriberPhone,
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
        string? DosageForm,
        string? Route,
        string? CompoundedDetails
    );

    public record PrescriptionTimelineEventDto(
        DateTime OccurredAt,
        string FacilityCode,
        string ActorType,
        string ActorName,
        string ToStatus,
        string? Remark
    );
}