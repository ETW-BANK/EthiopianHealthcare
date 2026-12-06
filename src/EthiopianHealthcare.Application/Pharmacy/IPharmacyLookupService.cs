namespace EthiopianHealthcare.Application.Pharmacy
{
    public record PharmacyPatientLookupDto(
        string PatientNumber,
        string PatientName,
        List<PrescriptionLookupDto> ActivePrescriptions
    );

    public record PrescriptionLookupDto(
        string PrescriptionId,
        string SerialNumber,
        string PrescriberId,
        string PrescriberName,
        string PrescriberEmail,
        string PrescriberPhone,
        string? DoctorNote,
        string? ClinicalServiceArea,
        string? Diagnosis,
        DateTime PrescribedAt,
        bool HasRejectedSuggestion, // Only this is needed
        List<PrescriptionItemLookupDto> Items
    );

    public record PrescriptionItemLookupDto(
        string DrugName,
        string Dose,
        string Frequency,
        int Quantity,
        string? DosageForm,
        string? Route,
        string? CompoundedDetails
    );

    public interface IPharmacyLookupService
    {
        Task<PharmacyPatientLookupDto?> LookupPatientAsync(string patientNumber, CancellationToken ct = default);
    }
}