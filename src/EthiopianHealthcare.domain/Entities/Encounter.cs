using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Domain.Entities
{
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

        // Clinical Status
        public EncounterStatus Status { get; set; } = EncounterStatus.WaitingForTriage;
        public string? ClinicalSummary { get; set; }
        public string? Diagnosis { get; set; }
        public string RecordedBy { get; set; } = default!;
        public string? AssignedDoctorId { get; set; }

        // Inpatient Workflow
        public bool IsAdmitted { get; set; }
        public DateTime? AdmittedAt { get; set; }
        public string? AdmittingDoctorId { get; set; } // Who ordered the admission

        // 👇 ADD THESE FIELDS
        public string? BedId { get; set; }
        public Bed? Bed { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public VitalsRecord? Vitals { get; set; }
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();
        public ICollection<DiagnosticRequest> DiagnosticRequests { get; set; } = new List<DiagnosticRequest>();
        public ICollection<InpatientCareOrder> InpatientCareOrders { get; set; } = new List<InpatientCareOrder>();
    }
}