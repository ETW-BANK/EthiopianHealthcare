
namespace EthiopianHealthcare.Application.Prescriptions
{
    public record CreatePrescriptionItemDto(
    string DrugCode,
    string DrugName,
    string Dose,
    string Frequency,
    int Quantity,
    int DurationDays
);

    public record CreatePrescriptionRequest(
        string PatientNumber,      // e.g., "HSP-BL01-00001-1"
        string FacilityCode,       // e.g., "BL01" (Where the doctor is)
        string PrescriberId,       // e.g., "doc-456"
        string? ClinicalSummary,   // e.g., "Malaria, confirmed"
        string? DoctorNote,        // e.g., "Take with food"
        List<CreatePrescriptionItemDto> Items
    );
}
