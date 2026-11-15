using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// A patient number issued by a hospital / health center / clinic.
    /// Format: {TYPE}-{FACILITY}-{SEQ:D5}-{LUHN}
    /// Example: HSP-BL01-04821-7
    ///
    /// One Person may have multiple PatientNumbers (one per issuing facility).
    /// All of them resolve to the same Person via PersonId.
    /// </summary>
    public class PatientNumber
    {
        public string Id { get; set; } = default!;

        /// <summary>The full display string, e.g. "HSP-BL01-04821-7". Globally UNIQUE.</summary>
        public string Number { get; set; } = default!;

        public string PersonId { get; set; } = default!;
        public Person Person { get; set; } = default!;

        /// <summary>Facility that issued this number. Never changes.</summary>
        public string IssuingFacilityId { get; set; } = default!;
        public Facility IssuingFacility { get; set; } = default!;

        /// <summary>Denormalized copy of FacilityCode for fast lookup/indexing.</summary>
        public string IssuingFacilityCode { get; set; } = default!;

        /// <summary>The numeric sequence part (e.g. 4821). Unique per facility.</summary>
        public int Sequence { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Set if this number has been retired (rare — e.g. duplicate issued).</summary>
        public bool IsActive { get; set; } = true;
    }
}
