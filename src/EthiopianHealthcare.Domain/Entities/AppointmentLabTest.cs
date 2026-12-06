namespace EthiopianHealthcare.Domain.Entities;

public class AppointmentLabTest
{
    public string Id { get; set; } = default!;

    public string AppointmentId { get; set; } = default!;
    public Appointment Appointment { get; set; } = default!;

    public string TestName { get; set; } = default!;
}
