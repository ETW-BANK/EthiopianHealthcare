
namespace EthiopianHealthcare.Application.Prescriptions
{
    public record SuggestionItemDto(
         string DrugCode,
         string DrugName,
         string Dose,
         string Frequency,
         int Quantity,
         int DurationDays
     );

    public interface IPrescriptionService
    {
        Task DispenseAsync(string prescriptionId, string pharmacistId, string pharmacyCode, CancellationToken ct = default);

        // 👇 Change this from Task to Task<string>
        Task<string> SuggestSubstituteAsync(
            string prescriptionId,
            string pharmacistId,
            string pharmacyCode,
            string reason,
            List<SuggestionItemDto> proposedItems,
            CancellationToken ct = default);

        Task ApproveSuggestionAsync(string suggestionId, string doctorId, string remark, CancellationToken ct = default);

        Task RejectSuggestionAsync(string suggestionId, string doctorId, string remark, CancellationToken ct = default);

        Task<string> CreatePrescriptionAsync(CreatePrescriptionRequest request, CancellationToken ct = default);
    }
}

