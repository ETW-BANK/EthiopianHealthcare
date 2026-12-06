using EthiopianHealthcare.Application.Pharmacy;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Infrastructure.Pharmacy
{
    public class PharmacyLookupService : IPharmacyLookupService
    {
        private readonly HealthcareDbContext _db;

        public PharmacyLookupService(HealthcareDbContext db) => _db = db;

        public async Task<PharmacyPatientLookupDto?> LookupPatientAsync(
            string patientNumber, CancellationToken ct = default)
        {
            var patient = await _db.PatientNumbers
                .Include(pn => pn.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(pn => pn.Number == patientNumber, ct);

            if (patient == null) return null;

            var prescriptions = await _db.Prescriptions
                .AsNoTracking()
                .Include(rx => rx.Items)
                .Include(rx => rx.Suggestions)
                .Include(rx => rx.Prescriber)
                .Where(rx => rx.PersonId == patient.PersonId && rx.Status == PrescriptionStatus.Active)
                .OrderByDescending(rx => rx.PrescribedAt)
                .ToListAsync(ct);

            var rxDtos = prescriptions.Select(rx => new PrescriptionLookupDto(
                PrescriptionId: rx.Id,
                SerialNumber: rx.SerialNumber ?? "N/A",
                PrescriberId: rx.PrescriberId,
                PrescriberName: rx.Prescriber?.FullName ?? "Unknown",
                PrescriberEmail: rx.Prescriber?.Email ?? "N/A",
                PrescriberPhone: rx.Prescriber?.Phone ?? "N/A",
                DoctorNote: rx.DoctorNote,
                ClinicalServiceArea: rx.ClinicalServiceArea,
                Diagnosis: rx.Diagnosis,
                PrescribedAt: rx.PrescribedAt,
                HasRejectedSuggestion: rx.Suggestions.Any(s => s.Status == SuggestionStatus.Rejected),
                Items: rx.Items
                    .Where(i => i.Version == rx.Version && i.SupersededAt == null)
                    .Select(i => new PrescriptionItemLookupDto(
                        DrugName: i.DrugName,
                        Dose: i.Dose,
                        Frequency: i.Frequency,
                        Quantity: i.Quantity,
                        DosageForm: i.DosageForm,
                        Route: i.Route,
                        CompoundedDetails: i.CompoundedDetails
                    )).ToList()
            )).ToList();

            return new PharmacyPatientLookupDto(
                PatientNumber: patient.Number,
                PatientName: patient.Person.FullName,
                ActivePrescriptions: rxDtos
            );
        }
    }
}