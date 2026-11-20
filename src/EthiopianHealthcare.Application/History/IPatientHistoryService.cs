
namespace EthiopianHealthcare.Application.History
{
    public interface IPatientHistoryService
    {
        Task<PatientHistoryDto?> GetHistoryByPatientNumberAsync(
            string patientNumber, int pageNumber, int pageSize, CancellationToken ct = default);

        Task<PatientHistoryDto?> GetHistoryByPersonIdAsync(
            string personId, int pageNumber, int pageSize, CancellationToken ct = default);
    }

}
