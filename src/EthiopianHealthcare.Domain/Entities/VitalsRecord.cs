namespace EthiopianHealthcare.Domain.Entities
{
    public class VitalsRecord
    {
        public string Id { get; set; } = default!;
        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;

        public string BloodPressure { get; set; } = default!; // e.g., "120/80"
        public double TemperatureCelsius { get; set; }
        public double WeightKg { get; set; }
        public int HeartRateBpm { get; set; }

        public string RecordedByNurseId { get; set; } = default!;
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}
