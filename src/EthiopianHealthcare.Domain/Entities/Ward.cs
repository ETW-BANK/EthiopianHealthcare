using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Entities
{
    public class Ward
    {
        public string Id { get; set; } = default!;
        public string FacilityId { get; set; } = default!;
        public Facility Facility { get; set; } = default!;

        public string Name { get; set; } = default!; // e.g., "Male Medical Ward"
        public bool IsActive { get; set; } = true;
        public string? BuildingNumber { get; set; }
        public string? FloorNumber { get; set; }
        public ICollection<Bed> Beds { get; set; } = new List<Bed>();
    }

    public class Bed
    {
        public string Id { get; set; } = default!;
        public string WardId { get; set; } = default!;
        public Ward Ward { get; set; } = default!;

        public string BedNumber { get; set; } = default!; // e.g., "B-01"
        public string RoomNumber { get; set; } = default!; // e.g., "101"

        // Status: Available, Occupied, Cleaning, Maintenance
        public string Status { get; set; } = "Available";
    }
}