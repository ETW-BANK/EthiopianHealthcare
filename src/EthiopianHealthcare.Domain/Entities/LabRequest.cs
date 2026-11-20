using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    public enum LabStatus
    {
        Requested,
        ResultReady
    }

    public class LabRequest
    {
        public string Id { get; set; } = default!;

        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;

        public string TestName { get; set; } = default!;
        public string RequestedByDoctorId { get; set; } = default!;
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public LabStatus Status { get; set; } = LabStatus.Requested;

        // Navigation to the result
        public LabResult? Result { get; set; }
    }

    public class LabResult
    {
        public string Id { get; set; } = default!;

        public string LabRequestId { get; set; } = default!;
        public LabRequest LabRequest { get; set; } = default!;

        public string ResultValue { get; set; } = default!; // e.g., "Positive"
        public string? Remarks { get; set; }

        public string UploadedByLabTechId { get; set; } = default!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}