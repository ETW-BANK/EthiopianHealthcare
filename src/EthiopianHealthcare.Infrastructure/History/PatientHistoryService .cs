using EthiopianHealthcare.Application.History;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Infrastructure.History
{
    public class PatientHistoryService : IPatientHistoryService
    {
        private readonly HealthcareDbContext _db;

        public PatientHistoryService(HealthcareDbContext db) => _db = db;

        public async Task<PatientHistoryDto?> GetHistoryByPatientNumberAsync(string patientNumber, CancellationToken ct = default)
        {
            // 1. Resolve the national PersonId from the specific number typed by the doctor
            var personId = await _db.PatientNumbers
                .Where(pn => pn.Number == patientNumber)
                .Select(pn => pn.PersonId)
                .FirstOrDefaultAsync(ct);

            if (personId == null) return null;

            return await GetHistoryByPersonIdAsync(personId, ct);
        }

        public async Task<PatientHistoryDto?> GetHistoryByPersonIdAsync(string personId, CancellationToken ct = default)
        {
            // 2. Fetch the Person
            var person = await _db.Persons
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == personId, ct);

            if (person == null) return null;

            // 3. Fetch Encounters (Visits)
            var encounters = await _db.Encounters
                .AsNoTracking()
                .Include(e => e.Facility)
                .Where(e => e.PersonId == personId)
                .OrderByDescending(e => e.StartedAt)
                .Select(e => new EncounterHistoryDto(
                    e.Id,
                    e.Facility.FacilityCode,
                    e.Facility.Name,
                    e.StartedAt,
                    e.ClinicalSummary
                ))
                .ToListAsync(ct);

            // 4. Fetch Prescriptions & Timeline Events
            var prescriptions = await _db.Prescriptions
                .AsNoTracking()
                .Include(p => p.IssuingFacility)
                .Include(p => p.Items)
                .Include(p => p.Events)
                .Where(p => p.PersonId == personId)
                .OrderByDescending(p => p.PrescribedAt)
                .ToListAsync(ct);

            var rxDtos = prescriptions.Select(rx => new PrescriptionHistoryDto(
                rx.Id,
                rx.IssuingFacility.FacilityCode,
                rx.PrescriberId,
                rx.PrescribedAt,
                rx.Status,
                rx.Version,

                // Only show the current version of the items (hides the historical rejected ones)
                rx.Items
                    .Where(i => i.Version == rx.Version)
                    .Select(i => new PrescriptionItemDto(i.DrugName, i.Dose, i.Frequency, i.Quantity))
                    .ToList(),

                // The full, immutable audit trail
                rx.Events
                    .OrderBy(e => e.OccurredAt)
                    .Select(e => new PrescriptionTimelineEventDto(
                        e.OccurredAt,
                        e.FacilityCode,
                        e.ActorType.ToString(),
                        e.ToStatus.ToString(),
                        e.Remark
                    )).ToList()
            )).ToList();

            return new PatientHistoryDto(
                person.Id,
                person.FullName,
                person.DateOfBirth,
                encounters,
                rxDtos
            );
        }
    }
}
