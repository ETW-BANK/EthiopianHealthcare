namespace EthiopianHealthcare.Domain.Enums
{
    public enum AppointmentType
    {
        DoctorConsultation,
        LabTest,
        NurseProcedure,
        PharmacyRefill,
        Radiology
    }

    public enum AppointmentStatus
    {
        Scheduled,
        CheckedIn,
        Completed,
        Cancelled
    }
}