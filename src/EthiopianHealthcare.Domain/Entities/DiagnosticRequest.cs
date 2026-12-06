using EthiopianHealthcare.Domain.Enums;


namespace EthiopianHealthcare.Domain.Entities
{
    public class DiagnosticRequest
    {
        public string Id { get; set; } = default!;
        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;

        public string DiagnosticServiceId { get; set; } = default!;
        public DiagnosticService DiagnosticService { get; set; } = default!;

        public string? ClinicalNotes { get; set; }
        public string RequestedByDoctorId { get; set; } = default!;
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DiagnosticStatus Status { get; set; } = DiagnosticStatus.Requested;

        public DiagnosticResult? Result { get; set; }
    }
}
