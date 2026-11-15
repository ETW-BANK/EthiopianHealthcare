
namespace EthiopianHealthcare.Application.History
{
    public interface IPatientHistoryService
    {
        Task<PatientHistoryDto?> GetHistoryByPatientNumberAsync(string patientNumber, CancellationToken ct = default);
        Task<PatientHistoryDto?> GetHistoryByPersonIdAsync(string personId, CancellationToken ct = default);
    }

}
