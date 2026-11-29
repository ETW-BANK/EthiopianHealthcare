
namespace EthiopianHealthcare.Application.Prescriptions
{
    public record CreatePrescriptionItemDto(
     string DrugCode,
     string DrugName,
     string Dose,
     string Frequency,
     int Quantity,
     int DurationDays,
     string? DosageForm,          // NEW
     string? Route,               // NEW
     string? CompoundedDetails
);

    public record CreatePrescriptionRequest(
       string PatientNumber,
       string FacilityCode,
        string PrescriberId,
       string? ClinicalSummary,
       string? DoctorNote,
       string? ClinicalServiceArea, // NEW
       string? Diagnosis,           // NEW
       List<CreatePrescriptionItemDto> Items
   );
}
