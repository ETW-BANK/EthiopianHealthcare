namespace EthiopianHealthcare.Domain.Entities
{
    public class VitalsRecord
    {
        public string Id { get; set; } = default!;
        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;

        // Core Vital Signs (All Nullable)
        public string? BloodPressure { get; set; }
        public int? HeartRateBpm { get; set; }
        public int? RespiratoryRate { get; set; }
        public double? TemperatureCelsius { get; set; }
        public int? OxygenSaturation { get; set; }

        // Routine Baseline Checks (All Nullable)
        public int? PainLevel { get; set; }
        public double? HeightCm { get; set; }
        public double? WeightKg { get; set; }
        public double? Bmi { get; set; }

        // Situational Add-Ons (All Nullable)
        public double? BloodGlucose { get; set; }
        public string? OrthostaticVitals { get; set; }
        public int? PeakFlow { get; set; }
        public double? HeadCircumferenceCm { get; set; }

        // Audit
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
        public string RecordedByNurseId { get; set; } = default!;
    }
}
