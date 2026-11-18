using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Pharmacy
{
    public record PharmacyPrescriptionItemDto(
    string DrugName,
    string Dose,
    string Frequency,
    int Quantity,
    int DurationDays
);

    public record PharmacyPrescriptionDto(
        string PrescriptionId,
        string PrescriberId,
        DateTime PrescribedAt,
        string? DoctorNote,
        List<PharmacyPrescriptionItemDto> Items
    );

    public record PharmacyPatientLookupDto(
        string PatientNumber,
        string PatientName,
        List<PharmacyPrescriptionDto> ActivePrescriptions
    );

    public interface IPharmacyLookupService
    {
        Task<PharmacyPatientLookupDto?> LookupPatientAsync(string patientNumber, CancellationToken ct = default);
    }
}