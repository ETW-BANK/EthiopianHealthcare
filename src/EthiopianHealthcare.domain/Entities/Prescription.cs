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

        // 👇 ADD THIS PROPERTY
        public string PrescriberId { get; set; } = default!;
        public StaffMember? Prescriber { get; set; }

        public string SerialNumber { get; set; } = default!;
        public string ClinicalServiceArea { get; set; } = "Outpatient";
        public string? Diagnosis { get; set; }
        public string? PatientCardNumber { get; set; }

        public DateTime PrescribedAt { get; set; } = DateTime.UtcNow;
        public PrescriptionStatus Status { get; set; }
        public int Version { get; set; }
        public string? DoctorNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? DispenserId { get; set; }
        public DateTime? DispensedAt { get; set; }

        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
        public ICollection<PrescriptionEvent> Events { get; set; } = new List<PrescriptionEvent>();
        public ICollection<PharmacySuggestion> Suggestions { get; set; } = new List<PharmacySuggestion>();
    }

public class PrescriptionItem
    {
        public string Id { get; set; } = default!;
        public string PrescriptionId { get; set; } = default!;
        public Prescription Prescription { get; set; } = default!;
        public int Version { get; set; }

        public string DrugCode { get; set; } = default!;
        public string DrugName { get; set; } = default!;
        public string Dose { get; set; } = default!;
        public string Frequency { get; set; } = default!;
        public int Quantity { get; set; }
        public int DurationDays { get; set; }
        public bool IsSubstitution { get; set; }

        // Dispensing Instructions
        public string? DosageForm { get; set; }
        public string? Route { get; set; }
        public string? CompoundedDetails { get; set; }

        // NEW: Track when this specific drug was replaced (for versioning)
        public DateTime? SupersededAt { get; set; }
        public int? SupersededByVersion { get; set; }
    }
}

