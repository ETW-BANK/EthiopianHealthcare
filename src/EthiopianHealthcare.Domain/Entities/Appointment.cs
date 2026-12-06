using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Domain.Entities
{
    public class Appointment
    {
        public string Id { get; set; } = default!;

        public string PersonId { get; set; } = default!;
        public Person Person { get; set; } = default!;

        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        public AppointmentType Type { get; set; } = AppointmentType.DoctorConsultation;

        // Optional: Only used if Type == DoctorConsultation
        public string? DoctorId { get; set; }
        public StaffMember? Doctor { get; set; }

        public string? CreatedByDoctorId { get; set; }
        public StaffMember? CreatedByDoctor { get; set; }

        public ICollection<AppointmentLabTest> LabTests { get; set; } = new List<AppointmentLabTest>();

        public DateTime ScheduledDate { get; set; }
        public string? PreVisitInstructions { get; set; } // e.g., "Do not eat after midnight"

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}