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
            // 1. Find the person by their patient number
            var patient = await _db.PatientNumbers
                .Include(pn => pn.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(pn => pn.Number == patientNumber, ct);

            if (patient == null) return null;

            // 2. Find ALL Active prescriptions for this person
            //    Only show prescriptions that are 'Active' (Status = 0), 
            //    not ones awaiting doctor approval (they're still in motion).
            var activeRx = await _db.Prescriptions
                .Include(p => p.Items)
                .AsNoTracking()
                .Where(p => p.PersonId == patient.PersonId
                            && p.Status == PrescriptionStatus.Active
                            && p.Version > 0)
                .OrderByDescending(p => p.PrescribedAt)
                .ToListAsync(ct);

            // 3. Return the DTO
            var rxDtos = activeRx.Select(rx => new PharmacyPrescriptionDto(
                rx.Id,
                rx.PrescriberId,
                rx.PrescribedAt,
                rx.DoctorNote,
                rx.Items
                    .Where(i => i.Version == rx.Version)   // Only show current version
                    .Select(i => new PharmacyPrescriptionItemDto(
                        i.DrugName, i.Dose, i.Frequency, i.Quantity, i.DurationDays))
                    .ToList()
            )).ToList();

            return new PharmacyPatientLookupDto(
                patient.Number,
                patient.Person.FullName,
                rxDtos
            );
        }
    }
}