using EthiopianHealthcare.Application.Prescriptions;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace EthiopianHealthcare.Infrastructure.Prescription
{
    public class PrescriptionExpiryService : IPrescriptionExpiryService
    {

        private readonly HealthcareDbContext _db;

        public PrescriptionExpiryService(HealthcareDbContext db)
        {
            _db = db;
        }

        public async Task ExpireStaleSuggestionsAsync(CancellationToken ct = default)
        {
            var fortyEightHoursAgo = DateTime.UtcNow.AddHours(-48);

            // 1. Find all pending suggestions older than 48 hours
            var staleSuggestions = await _db.PharmacySuggestions
                .Include(s => s.Prescription)
                .Where(s => s.Status == SuggestionStatus.Pending && s.SuggestedAt < fortyEightHoursAgo)
                .ToListAsync(ct);

            if (!staleSuggestions.Any()) return;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            foreach (var suggestion in staleSuggestions)
            {
                var rx = suggestion.Prescription;

                // 2. Mark the suggestion as Expired
                suggestion.Status = SuggestionStatus.Expired;
                suggestion.DecidedAt = DateTime.UtcNow;
                suggestion.DoctorRemark = "Automatically expired by system after 48 hours of inactivity.";
                suggestion.DecidedByDoctorId = "SYSTEM";

                // 3. Revert the prescription back to Active
                rx.Status = PrescriptionStatus.Active;
                rx.Version++;

                // 4. Log the Event
                _db.PrescriptionEvents.Add(new PrescriptionEvent
                {
                    Id = Guid.NewGuid().ToString(),
                    PrescriptionId = rx.Id,
                    FromStatus = PrescriptionStatus.PendingDoctorApproval,
                    ToStatus = PrescriptionStatus.Active,
                    ActorType = PrescriptionActorType.System,
                    ActorId = "SYSTEM",
                    FacilityCode = "SYSTEM",
                    OccurredAt = DateTime.UtcNow,
                    Remark = "Substitute suggestion expired automatically after 48 hours. Prescription reverted to Active.",
                    RelatedSuggestionId = suggestion.Id
                });
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
    }
    }
