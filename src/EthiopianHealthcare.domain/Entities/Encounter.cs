using EthiopianHealthcare.Domain.Enums;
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
        public string PatientNumberId { get; set; } = default!;
        public PatientNumber PatientNumber { get; set; } = default!;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }

        // NEW: Clinical Status
        public EncounterStatus Status { get; set; } = EncounterStatus.WaitingForTriage;
        public string? ClinicalSummary { get; set; }
        public string? Diagnosis { get; set; }
        public string RecordedBy { get; set; } = default!;
        public string? AssignedDoctorId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // NEW: Navigation
        public VitalsRecord? Vitals { get; set; }
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();
    }
}
