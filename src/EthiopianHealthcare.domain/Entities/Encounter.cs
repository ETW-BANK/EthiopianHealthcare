using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// A single visit / admission at a facility.
    /// The clinical history is essentially the list of encounters
    /// for a Person, ordered by time, across all facilities.
    /// </summary>
    public class Encounter
    {
        public string Id { get; set; } = default!;

        public string PersonId { get; set; } = default!;
        public Person Person { get; set; } = default!;

        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        /// <summary>The patient number under which this encounter was recorded.</summary>
        public string PatientNumberId { get; set; } = default!;
        public PatientNumber PatientNumber { get; set; } = default!;

        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }

        /// <summary>Free-text clinical summary (diagnosis, notes).</summary>
        public string? ClinicalSummary { get; set; }

        // Who recorded it
        public string RecordedBy { get; set; } = default!;   // doctor / staff ID
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}
