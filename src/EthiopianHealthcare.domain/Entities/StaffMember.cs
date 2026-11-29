namespace EthiopianHealthcare.Domain.Entities
{
    public class StaffMember
    {
        public string Id { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;

        public string? Phone { get; set; }
        public string PasswordHash { get; set; } = default!;
        // Inside StaffMember.cs
        public bool MustChangePassword { get; set; } = true;
        public string Role { get; set; } = default!; // "Doctor", "Nurse", "Receptionist", "Pharmacist", "LabTech", "Admin"

        public string? Specialty { get; set; } // NEW: e.g., "Pediatrics", "Cardiology" (Only for Doctors)

        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
