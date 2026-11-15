using EthiopianHealthcare.Domain.Enums;


namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// A doctor-authored prescription. The clinical content (Items) is
    /// immutable between versions; a doctor-approved revision creates a
    /// new Version and replaces Items atomically.
    /// </summary>
    public class Prescription
    {
        public string Id { get; set; } = default!;

        public string PersonId { get; set; } = default!;
        public Person Person { get; set; } = default!;

        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;

        public string IssuingFacilityId { get; set; } = default!;
        public Facility IssuingFacility { get; set; } = default!;

        public string PrescriberId { get; set; } = default!;
        public DateTime PrescribedAt { get; set; }

        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Active;

        /// <summary>Bumps each time a doctor approves a substitution.</summary>
        public int Version { get; set; } = 1;

        /// <summary>Free-text clinical instruction from the doctor.</summary>
        public string? DoctorNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
        public ICollection<PharmacySuggestion> Suggestions { get; set; } = new List<PharmacySuggestion>();
        public ICollection<PrescriptionEvent> Events { get; set; } = new List<PrescriptionEvent>();
    }

    public class PrescriptionItem
    {
        public string Id { get; set; } = default!;

        public string PrescriptionId { get; set; } = default!;
        public Prescription Prescription { get; set; } = default!;

        public string DrugCode { get; set; } = default!;   // national drug code
        public string DrugName { get; set; } = default!;
        public string Dose { get; set; } = default!;       // "500mg"
        public string Frequency { get; set; } = default!;  // "TID"
        public int Quantity { get; set; }
        public int DurationDays { get; set; }

        /// <summary>Version of the Prescription this item belongs to.</summary>
        public int Version { get; set; } = 1;

        /// <summary>True if this item came from an approved substitution.</summary>
        public bool IsSubstitution { get; set; }
    }
}

