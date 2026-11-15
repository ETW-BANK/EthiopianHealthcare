
namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// Per-facility patient-number counter. One row per issuing facility.
    /// Incremented atomically inside the same transaction as the
    /// PatientNumber insert, so a number is never issued twice.
    /// </summary>
    public class PatientNumberCounter
    {
        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        /// <summary>Last sequence value handed out. Starts at 0.</summary>
        public long LastValue { get; set; }

        /// <summary>Rows reserved per fetch. Set to 1 for pure online mode,
        /// or higher for offline block reservation (see note below).</summary>
        public int BlockSize { get; set; } = 1;
    }
}
