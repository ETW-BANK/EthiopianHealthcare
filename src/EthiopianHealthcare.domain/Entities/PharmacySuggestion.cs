using EthiopianHealthcare.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    /// <summary>
    /// A pharmacist's proposal to substitute / adjust a prescription.
    /// Never mutates the prescription directly — must be approved by a doctor.
    /// Only one Pending suggestion per prescription at a time.
    /// </summary>
    public class PharmacySuggestion
    {
        public string Id { get; set; } = default!;

        public string PrescriptionId { get; set; } = default!;
        public Prescription Prescription { get; set; } = default!;

        public string PharmacyFacilityId { get; set; } = default!;
        public Facility PharmacyFacility { get; set; } = default!;

        public string PharmacistId { get; set; } = default!;
        public StaffMember? Pharmacist { get; set; }
        public DateTime SuggestedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Why the original can't be dispensed, e.g. "Out of stock".</summary>
        public string Reason { get; set; } = default!;

        public SuggestionStatus Status { get; set; } = SuggestionStatus.Pending;

        public List<SuggestionItem> ProposedItems { get; set; } = new List<SuggestionItem>();

        // Doctor's decision
        public string? DecidedByDoctorId { get; set; }
        public DateTime? DecidedAt { get; set; }
        public string? DoctorRemark { get; set; }
    }

    public class SuggestionItem
    {
        public string Id { get; set; } = default!;

        public string SuggestionId { get; set; } = default!;
        public PharmacySuggestion Suggestion { get; set; } = default!;

        public string DrugCode { get; set; } = default!;
        public string DrugName { get; set; } = default!;
        public string Dose { get; set; } = default!;
        public string Frequency { get; set; } = default!;
        public int Quantity { get; set; }
        public int DurationDays { get; set; }
    }
}

