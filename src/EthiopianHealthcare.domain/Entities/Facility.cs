using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// A registered facility in the national network.
    /// FacilityCode is centrally assigned and immutable — it is the
    /// prefix in patient numbers, so it can never change.
    /// </summary>
    public class Facility
    {
        public string Id { get; set; } = default!;            // internal ULID

        /// <summary>Short, immutable, centrally assigned, e.g. "BL01", "PH07".</summary>
        public string FacilityCode { get; set; } = default!;

        public string Name { get; set; } = default!;
        public string? NameAmharic { get; set; }

        public FacilityType Type { get; set; }

        public string Region { get; set; } = default!;
        public string? Zone { get; set; }
        public string? Woreda { get; set; }

        public string? Phone { get; set; }
        public string? Email { get; set; }

        /// <summary>False for facilities pending activation or decommissioned.</summary>
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = default!;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Navigation
        public ICollection<Encounter> Encounters { get; set; } = new List<Encounter>();
        public ICollection<PatientNumber> IssuedPatientNumbers { get; set; } = new List<PatientNumber>();
    }
}

