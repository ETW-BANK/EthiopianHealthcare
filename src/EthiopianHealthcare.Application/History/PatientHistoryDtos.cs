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
        string? ClinicalSummary,
        string? Diagnosis,            // NEW
        VitalsDto? Vitals,            // NEW
        List<LabResultDto> LabResults // NEW
    );

    public record VitalsDto(
        string BloodPressure,
        double TemperatureCelsius,
        double WeightKg,
        int HeartRateBpm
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
        int Quantity
    );

    public record PrescriptionTimelineEventDto(
        DateTime OccurredAt,
        string FacilityCode,
        string ActorType,
        string ToStatus,
        string? Remark
    );
}
