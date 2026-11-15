
namespace EthiopianHealthcare.Application.Numbering
{
    public interface IPatientSequenceProvider
    {
        Task<long> GetNextAsync(string facilityId, CancellationToken ct = default);
    }
}
