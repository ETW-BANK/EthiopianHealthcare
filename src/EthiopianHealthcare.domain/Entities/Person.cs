using EthiopianHealthcare.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    // <summary>
    /// The national person record. Every patient, at every hospital,
    /// in every pharmacy, resolves to exactly one Person.
    ///
    /// Id is internal (ULID / Guid v7) and NEVER changes.
    /// Fayda, passport, kebele ID are optional linking attributes.
    /// </summary>
    public class Person
    {
        public string Id { get; set; } = default!;   // ULID string

        // ── Identity attributes (all optional, uniquely indexed when present) ──
        public string? FaydaId { get; set; }
        public string? PassportNo { get; set; }
        public string? KebeleId { get; set; }
        public string? RefugeeId { get; set; }

        // ── Core demographics ──
        public string FullName { get; set; } = default!;
        public string? FullNameAmharic { get; set; }
        public Gender Sex { get; set; } 
        public DateOnly DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }

        // ── Address ──
        public string? Region { get; set; }
        public string? Zone { get; set; }
        public string? Woreda { get; set; }
        public string? Kebele { get; set; }

        // ── Audit ──
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = default!;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // ── Navigation ──
        public ICollection<PatientNumber> PatientNumbers { get; set; } = new List<PatientNumber>();
        public ICollection<Encounter> Encounters { get; set; } = new List<Encounter>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    }
}
