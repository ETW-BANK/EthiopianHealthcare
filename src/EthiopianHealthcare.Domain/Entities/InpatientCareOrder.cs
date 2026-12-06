using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Domain.Entities
{
    public class InpatientCareOrder
    {
        public string Id { get; set; } = default!;
        public string EncounterId { get; set; } = default!;
        public Encounter Encounter { get; set; } = default!;
        public InpatientCareOrderType Type { get; set; }
        public string Instructions { get; set; } = default!;
        public string? MedicationName { get; set; }
        public string? Dose { get; set; }
        public string? Route { get; set; }
        public string? Frequency { get; set; }
        public string? IvFluid { get; set; }
        public decimal? IvVolumeMl { get; set; }
        public decimal? IvRateMlPerHour { get; set; }
        public string OrderedByDoctorId { get; set; } = default!;
        public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
        public InpatientCareOrderStatus Status { get; set; } = InpatientCareOrderStatus.Pending;
        public string? CompletedByNurseId { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
