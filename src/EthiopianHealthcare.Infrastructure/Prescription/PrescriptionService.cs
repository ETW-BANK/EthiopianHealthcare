using EthiopianHealthcare.Application.Prescriptions;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace EthiopianHealthcare.Infrastructure.Prescription
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly HealthcareDbContext _db;

        public PrescriptionService(HealthcareDbContext db) => _db = db;

        // ─────────────────────────────────────────────────────────────
        // 1. PHARMACY: DISPENSE (Active -> Closed)
        // ─────────────────────────────────────────────────────────────
        public async Task DispenseAsync(string prescriptionId, string pharmacistId, string pharmacyCode, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var rx = await _db.Prescriptions
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, ct)
                ?? throw new InvalidOperationException("Prescription not found.");

            if (rx.Status != PrescriptionStatus.Active)
                throw new InvalidOperationException($"Cannot dispense. Prescription is {rx.Status}.");

            // Update Status
            rx.Status = PrescriptionStatus.Closed;
            rx.Version++; // Increment version to prevent concurrent updates

            // Log Event (This triggers the unique constraint if already closed)
            _db.PrescriptionEvents.Add(new PrescriptionEvent
            {
                Id = Ulid.NewUlid().ToString(),
                PrescriptionId = rx.Id,
                FromStatus = PrescriptionStatus.Active,
                ToStatus = PrescriptionStatus.Closed,
                ActorType = PrescriptionActorType.Pharmacist,
                ActorId = pharmacistId,
                FacilityCode = pharmacyCode,
                OccurredAt = DateTime.UtcNow,
                Remark = "Dispensed to patient."
            });

            try
            {
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("This prescription was updated by someone else. Please refresh.");
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                throw new InvalidOperationException("This prescription has already been dispensed.");
            }
        }

        // ─────────────────────────────────────────────────────────────
        // 2. PHARMACY: SUGGEST SUBSTITUTE (Active -> PendingDoctorApproval)
        // ─────────────────────────────────────────────────────────────
        public async Task<string> SuggestSubstituteAsync(string prescriptionId, string pharmacistId, string pharmacyCode, string reason, List<SuggestionItemDto> proposedItems, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var rx = await _db.Prescriptions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId, ct)
                ?? throw new InvalidOperationException("Prescription not found.");

            if (rx.Status != PrescriptionStatus.Active)
                throw new InvalidOperationException($"Cannot suggest. Prescription is {rx.Status}.");

            var pharmacyFacility = await _db.Facilities
        .FirstOrDefaultAsync(f => f.FacilityCode == pharmacyCode, ct)
        ?? throw new InvalidOperationException($"Pharmacy with code '{pharmacyCode}' not found.");
            // 1. Change Status
            rx.Status = PrescriptionStatus.PendingDoctorApproval;
            rx.Version++;

            var suggestion = new PharmacySuggestion
            {
                Id = Guid.NewGuid().ToString(), // I changed Ulid to Guid here just to be safe
                PrescriptionId = rx.Id,
                PharmacyFacilityId = pharmacyFacility.Id, // 👈 Use the real ID (fac-2)
                PharmacistId = pharmacistId,
                Reason = reason,
                Status = SuggestionStatus.Pending,
                ProposedItems = proposedItems.Select(i => new SuggestionItem
                {
                    Id = Guid.NewGuid().ToString(),
                    DrugCode = i.DrugCode,
                    DrugName = i.DrugName,
                    Dose = i.Dose,
                    Frequency = i.Frequency,
                    Quantity = i.Quantity,
                    DurationDays = i.DurationDays
                }).ToList()
            };
            _db.PharmacySuggestions.Add(suggestion);

            // 3. Log Event
            _db.PrescriptionEvents.Add(new PrescriptionEvent
            {
                Id = Guid.NewGuid().ToString(),
                PrescriptionId = rx.Id,
                FromStatus = PrescriptionStatus.Active,
                ToStatus = PrescriptionStatus.PendingDoctorApproval,
                ActorType = PrescriptionActorType.Pharmacist,
                ActorId = pharmacistId,
                FacilityCode = pharmacyCode,
                OccurredAt = DateTime.UtcNow,
                Remark = $"Suggested substitute: {reason}",
                RelatedSuggestionId = suggestion.Id
            });

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return suggestion.Id;
        }

        // ─────────────────────────────────────────────────────────────
        // 3. DOCTOR: APPROVE SUGGESTION (Pending -> Active + Re-issue)
        // ─────────────────────────────────────────────────────────────
        public async Task ApproveSuggestionAsync(string suggestionId, string doctorId, string remark, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var suggestion = await _db.PharmacySuggestions
                .Include(s => s.ProposedItems)
                .Include(s => s.Prescription)
                    .ThenInclude(p => p.Items)
                .FirstOrDefaultAsync(s => s.Id == suggestionId, ct)
                ?? throw new InvalidOperationException("Suggestion not found.");

            var rx = suggestion.Prescription;

            if (suggestion.Status != SuggestionStatus.Pending)
                throw new InvalidOperationException("This suggestion has already been decided.");
            if (rx.Status != PrescriptionStatus.PendingDoctorApproval)
                throw new InvalidOperationException("Prescription is not awaiting approval.");

            // 1. Update Suggestion
            suggestion.Status = SuggestionStatus.Approved;
            suggestion.DecidedByDoctorId = doctorId;
            suggestion.DecidedAt = DateTime.UtcNow;
            suggestion.DoctorRemark = remark;

            // 2. Update Prescription to new Version
            rx.Status = PrescriptionStatus.Active;
            rx.Version++;

            // 3. Replace Items (We keep the old ones for audit, add new ones with new Version)
            var newItems = suggestion.ProposedItems.Select(i => new PrescriptionItem
            {
                Id = Ulid.NewUlid().ToString(),
                PrescriptionId = rx.Id,
                Version = rx.Version, // Assign the new version
                DrugCode = i.DrugCode,
                DrugName = i.DrugName,
                Dose = i.Dose,
                Frequency = i.Frequency,
                Quantity = i.Quantity,
                DurationDays = i.DurationDays,
                IsSubstitution = true
            }).ToList();

            _db.PrescriptionItems.AddRange(newItems);

            // 4. Log Event
            _db.PrescriptionEvents.Add(new PrescriptionEvent
            {
                Id = Ulid.NewUlid().ToString(),
                PrescriptionId = rx.Id,
                FromStatus = PrescriptionStatus.PendingDoctorApproval,
                ToStatus = PrescriptionStatus.Active,
                ActorType = PrescriptionActorType.Doctor,
                ActorId = doctorId,
                FacilityCode = rx.IssuingFacilityId,
                OccurredAt = DateTime.UtcNow,
                Remark = $"Approved substitute. Doctor note: {remark}",
                RelatedSuggestionId = suggestion.Id
            });

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        // ─────────────────────────────────────────────────────────────
        // 4. DOCTOR: REJECT SUGGESTION (Pending -> Active + Original)
        // ─────────────────────────────────────────────────────────────
        public async Task RejectSuggestionAsync(string suggestionId, string doctorId, string remark, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var suggestion = await _db.PharmacySuggestions
                .Include(s => s.Prescription)
                .FirstOrDefaultAsync(s => s.Id == suggestionId, ct)
                ?? throw new InvalidOperationException("Suggestion not found.");

            var rx = suggestion.Prescription;

            if (suggestion.Status != SuggestionStatus.Pending)
                throw new InvalidOperationException("This suggestion has already been decided.");

            // 1. Update Suggestion
            suggestion.Status = SuggestionStatus.Rejected;
            suggestion.DecidedByDoctorId = doctorId;
            suggestion.DecidedAt = DateTime.UtcNow;
            suggestion.DoctorRemark = remark;

            // 2. Revert Prescription to Active (Original items remain unchanged)
            rx.Status = PrescriptionStatus.Active;
            rx.Version++;

            // 3. Log Event
            _db.PrescriptionEvents.Add(new PrescriptionEvent
            {
                Id = Ulid.NewUlid().ToString(),
                PrescriptionId = rx.Id,
                FromStatus = PrescriptionStatus.PendingDoctorApproval,
                ToStatus = PrescriptionStatus.Active,
                ActorType = PrescriptionActorType.Doctor,
                ActorId = doctorId,
                FacilityCode = rx.IssuingFacilityId,
                OccurredAt = DateTime.UtcNow,
                Remark = $"Rejected substitute. Doctor note: {remark}",
                RelatedSuggestionId = suggestion.Id
            });

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        // Helper for Postgres/SqlServer unique constraint catching
        private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            // Implementation depends on your DB provider. 
            // Postgres: SqlState 23505
            // SQL Server: Error Number 2601 or 2627
            var message = ex.InnerException?.Message ?? "";
            return message.Contains("unique", StringComparison.OrdinalIgnoreCase) ||
                   message.Contains("duplicate", StringComparison.OrdinalIgnoreCase);
        }

      
    }
}
