namespace EthiopianHealthcare.Domain.Entities
{
    public class StaffMember
    {
        public string Id { get; set; } = default!; // Guid string

        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;

        // We will hash this later using BCrypt
        public string PasswordHash { get; set; } = default!;

        // "Doctor", "Pharmacist", "Admin"
        public string Role { get; set; } = default!;

        // Which facility do they work at?
        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        // Audit
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
