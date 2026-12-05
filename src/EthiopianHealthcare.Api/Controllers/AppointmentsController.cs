 
    using EthiopianHealthcare.Domain.Entities;
    using EthiopianHealthcare.Domain.Enums;
    using EthiopianHealthcare.Infrastructure;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;

    namespace EthiopianHealthcare.Api.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        [Authorize]
        public class AppointmentsController : ControllerBase
        {
            private readonly HealthcareDbContext _db;
            public AppointmentsController(HealthcareDbContext db) => _db = db;

            public record CreateAppointmentRequest(
                string PersonId,
                AppointmentType Type,
                string? DoctorId,
                DateTime ScheduledDate,
                string? PreVisitInstructions);

            [HttpPost]
            [Authorize(Roles = "Doctor")]
            public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
            {
                var facilityId = User.FindFirstValue("FacilityId")!;
                var currentDoctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                // If it's a doctor consultation, default to the current doctor if not specified
                string? finalDoctorId = request.Type == AppointmentType.DoctorConsultation
                    ? (request.DoctorId ?? currentDoctorId)
                    : null;

                var appointment = new Appointment
                {
                    Id = Guid.NewGuid().ToString(),
                    PersonId = request.PersonId,
                    FacilityId = facilityId,
                    Type = request.Type,
                    DoctorId = finalDoctorId,
                    ScheduledDate = request.ScheduledDate,
                    PreVisitInstructions = request.PreVisitInstructions,
                    Status = AppointmentStatus.Scheduled
                };

                _db.Appointments.Add(appointment);
                await _db.SaveChangesAsync();

                return Ok(new { Message = "Appointment scheduled successfully.", AppointmentId = appointment.Id });
            }

            [HttpGet("person/{personId}")]
            [Authorize(Roles = "Receptionist,Doctor,Nurse")]
            public async Task<IActionResult> GetPersonAppointments(string personId)
            {
                var facilityId = User.FindFirstValue("FacilityId")!;

                var appointments = await _db.Appointments
                    .Include(a => a.Doctor)
                    .Where(a => a.PersonId == personId && a.FacilityId == facilityId && a.Status == AppointmentStatus.Scheduled)
                    .OrderBy(a => a.ScheduledDate)
                    .Select(a => new
                    {
                        a.Id,
                        a.Type,
                        DoctorName = a.Doctor != null ? a.Doctor.FullName : null,
                        a.ScheduledDate,
                        a.PreVisitInstructions,
                        Status = a.Status.ToString()
                    })
                    .ToListAsync();

                return Ok(appointments);
            }

            [HttpPost("{id}/check-in")]
            [Authorize(Roles = "Receptionist,Admin")]
            public async Task<IActionResult> CheckInAppointment(string id)
            {
                var facilityId = User.FindFirstValue("FacilityId")!;
                var appointment = await _db.Appointments
                    .FirstOrDefaultAsync(a => a.Id == id && a.FacilityId == facilityId);

                if (appointment == null) return NotFound("Appointment not found.");
                if (appointment.Status != AppointmentStatus.Scheduled)
                    return BadRequest("Appointment is already checked in or cancelled.");

                // Mark appointment as CheckedIn
                appointment.Status = AppointmentStatus.CheckedIn;

                // Find the patient's number for this facility
                var patientNumber = await _db.PatientNumbers
                    .FirstOrDefaultAsync(pn => pn.PersonId == appointment.PersonId && pn.IssuingFacilityId == facilityId);

                if (patientNumber == null) return BadRequest("Patient does not have a number at this facility.");

                // Determine initial Encounter Status based on Appointment Type
                var initialStatus = appointment.Type switch
                {
                    AppointmentType.LabTest => EncounterStatus.WaitingForLab,
                    AppointmentType.PharmacyRefill => EncounterStatus.WaitingForLab, // Using Lab for Pharmacy queue for now
                    _ => EncounterStatus.WaitingForTriage // Default for Doctor/Nurse
                };

                // Create the new Encounter
                var encounter = new Encounter
                {
                    Id = Guid.NewGuid().ToString(),
                    PersonId = appointment.PersonId,
                    FacilityId = facilityId,
                    PatientNumberId = patientNumber.Id,
                    StartedAt = DateTime.UtcNow,
                    Status = initialStatus,
                    RecordedBy = "Receptionist (Appointment Check-in)",
                    AssignedDoctorId = appointment.DoctorId, // Assign the doctor if applicable
                    CreatedAt = DateTime.UtcNow
                };

                _db.Encounters.Add(encounter);
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Appointment checked in. Patient routed.",
                    EncounterId = encounter.Id,
                    Type = appointment.Type.ToString()
                });
            }
        }
    }
