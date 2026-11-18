
namespace EthiopianHealthcare.Application.Prescriptions
{
    public interface IPrescriptionExpiryService
    {
        Task ExpireStaleSuggestionsAsync(CancellationToken ct = default);
    }
}
