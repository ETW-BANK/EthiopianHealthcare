namespace EthiopianHealthcare.Domain.Enums
{
    public enum EncounterStatus
    {
        WaitingForTriage,
        WaitingForDoctor,
        WaitingForLab,
        ResultsReadyForDoctor,
        Completed,
        Inpatient,
    }
}
