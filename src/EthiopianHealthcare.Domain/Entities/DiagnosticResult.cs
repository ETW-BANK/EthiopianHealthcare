

namespace EthiopianHealthcare.Domain.Entities
{
    public class DiagnosticResult
    {
        public string Id { get; set; } = default!;
        public string DiagnosticRequestId { get; set; } = default!;
        public DiagnosticRequest DiagnosticRequest { get; set; } = default!;

        // Used for Labs (e.g., "Positive") or Radiology Report (e.g., "Bilateral infiltrates")
        public string? Summary { get; set; }

        // Used for Radiology (Image URL / DICOM Link)
        public string? ImageUrl { get; set; }

        public string? Remarks { get; set; }
        public string VerifiedByStaffId { get; set; } = default!;
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        // For Lab parameters
        public List<DiagnosticResultDetail> Details { get; set; } = new();
    }

    public class DiagnosticResultDetail
    {
        public string Id { get; set; } = default!;
        public string DiagnosticResultId { get; set; } = default!;
        public DiagnosticResult DiagnosticResult { get; set; } = default!;

        public string ParameterName { get; set; } = default!;
        public string Value { get; set; } = default!;
        public string? Unit { get; set; }
        public string? ReferenceRange { get; set; }
        public string? Flag { get; set; } // Normal, High, Low, Critical
    }
}