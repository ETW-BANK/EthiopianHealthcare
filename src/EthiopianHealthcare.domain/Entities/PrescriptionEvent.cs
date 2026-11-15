using EthiopianHealthcare.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// Append-only log of every state change on a prescription.
    /// This is what the cross-hospital history reads.
    /// Rows are NEVER updated or deleted.
    /// </summary>
    public class PrescriptionEvent
    {
        public string Id { get; set; } = default!;

        public string PrescriptionId { get; set; } = default!;
        public Prescription Prescription { get; set; } = default!;

        public PrescriptionStatus? FromStatus { get; set; }
        public PrescriptionStatus ToStatus { get; set; }

        public PrescriptionActorType ActorType { get; set; }
        public string ActorId { get; set; } = default!;       // doctor/pharmacist user id
        public string FacilityCode { get; set; } = default!;  // where it happened

        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

        /// <summary>Free-text remark from the actor (e.g. "3 tablets given").</summary>
        public string? Remark { get; set; }

        /// <summary>Set when this event is the doctor's decision on a suggestion.</summary>
        public string? RelatedSuggestionId { get; set; }
    }
}

