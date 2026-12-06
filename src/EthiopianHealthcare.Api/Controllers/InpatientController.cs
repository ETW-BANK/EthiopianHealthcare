using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EthiopianHealthcare.Api.Controllers
{
    public record CreateInpatientCareOrderRequest(
        string Type,
        string Instructions,
        string? MedicationName,
        string? Dose,
        string? Route,
        string? Frequency,
        string? IvFluid,
        decimal? IvVolumeMl,
        decimal? IvRateMlPerHour);

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InpatientController : ControllerBase
    {
        private readonly HealthcareDbContext _db;
        private readonly IHubContext<NotificationHub> _hubContext;

        public InpatientController(
            HealthcareDbContext db,
            IHubContext<NotificationHub> hubContext)
        {
            _db = db;
            _hubContext = hubContext;
        }
        public record CreateWardRequest(string Name, int NumberOfBeds, string RoomNumberPrefix, string? BuildingNumber, string? FloorNumber);

        [HttpPost("wards")]
        [Authorize(Roles = "FacilityAdmin")]
        public async Task<IActionResult> CreateWard([FromBody] CreateWardRequest request)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            var ward = new Domain.Entities.Ward
            {
                Id = Guid.NewGuid().ToString(),
                FacilityId = facilityId,
                Name = request.Name,
                BuildingNumber = request.BuildingNumber,
                FloorNumber = request.FloorNumber,
                Beds = Enumerable.Range(1, request.NumberOfBeds).Select(i => new Domain.Entities.Bed
                {
                    Id = Guid.NewGuid().ToString(),
                    BedNumber = $"B-{i:D2}",
                    RoomNumber = request.RoomNumberPrefix,
                    Status = "Available"
                }).ToList()
            };

            _db.Wards.Add(ward);
            await _db.SaveChangesAsync();
            return Ok(new { Message = $"Ward '{ward.Name}' created with {request.NumberOfBeds} beds." });
        }

        // --- NEW: NURSE/RECEPTION: Get Visual Bed Grid ---
        [HttpGet("beds")]
        [Authorize(Roles = "Nurse,Receptionist,Admin,Doctor")]
        public async Task<IActionResult> GetBeds()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;

            var beds = await _db.Beds
                .Include(b => b.Ward)
                .Where(b => b.Ward.FacilityId == facilityId)
                .Select(b => new {
                    BedId = b.Id,
                    WardName = b.Ward.Name,
                    RoomNumber = b.RoomNumber,
                    BedNumber = b.BedNumber,
                    Status = b.Status,
                    // Find the patient currently in this bed
                    OccupiedBy = _db.Encounters
                        .Where(e => e.BedId == b.Id && e.Status != Domain.Enums.EncounterStatus.Completed)
                        .Select(e => e.Person.FullName)
                        .FirstOrDefault(),
                    EncounterId = _db.Encounters
                        .Where(e => e.BedId == b.Id && e.Status != Domain.Enums.EncounterStatus.Completed)
                        .Select(e => e.Id)
                        .FirstOrDefault()
                })
                .OrderBy(b => b.WardName)
                .ThenBy(b => b.BedNumber)
                .ToListAsync();

            return Ok(beds);
        }

        // --- NEW: NURSE/RECEPTION: Assign Patient to Bed ---
        public record AssignBedRequest(string EncounterId, string BedId);

        [HttpPost("assign-bed")]
        [Authorize(Roles = "Nurse,Receptionist")]
        public async Task<IActionResult> AssignBed([FromBody] AssignBedRequest request)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var bed = await _db.Beds.Include(b => b.Ward).FirstOrDefaultAsync(b => b.Id == request.BedId && b.Ward.FacilityId == facilityId);

            if (bed == null || bed.Status != "Available")
                return BadRequest(new { Message = "Bed is not available or not found in this facility." });

            var encounter = await _db.Encounters.FirstOrDefaultAsync(e => e.Id == request.EncounterId && e.FacilityId == facilityId);
            if (encounter == null) return NotFound(new { Message = "Encounter not found." });

            // Update Bed
            bed.Status = "Occupied";

            // Update Encounter
            encounter.BedId = bed.Id;
            encounter.Status = Domain.Enums.EncounterStatus.Inpatient;

            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = $"Patient assigned to {bed.Ward.Name} - Room {bed.RoomNumber} - {bed.BedNumber}." });
        }

        // --- NEW: NURSE: Mark Bed as Clean (After Discharge) ---
        [HttpPost("beds/{bedId}/clean")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> CleanBed(string bedId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var bed = await _db.Beds.Include(b => b.Ward).FirstOrDefaultAsync(b => b.Id == bedId && b.Ward.FacilityId == facilityId);

            if (bed == null) return NotFound();

            // Find the patient who was just discharged
            var encounter = await _db.Encounters.FirstOrDefaultAsync(e => e.BedId == bed.Id && e.Status == Domain.Enums.EncounterStatus.Completed);
            if (encounter != null) encounter.BedId = null;

            bed.Status = "Available";
            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Bed is now available." });
        }
        [HttpGet("queue")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> GetNurseQueue()
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var encounters = await _db.Encounters
                .AsNoTracking()
                .Where(e => e.FacilityId == facilityId &&
                            e.IsAdmitted &&
                            e.Status != EncounterStatus.Completed)
                .Include(e => e.Person)
                .Include(e => e.PatientNumber)
                .Include(e => e.InpatientCareOrders)
                .OrderBy(e => e.AdmittedAt)
                .ToListAsync();

            var result = encounters.Select(e => new
            {
                EncounterId = e.Id,
                PatientName = e.Person.FullName,
                PatientNumber = e.PatientNumber.Number,
                e.Diagnosis,
                e.AdmittedAt,
                Orders = e.InpatientCareOrders
                    .OrderByDescending(o => o.OrderedAt)
                    .Select(o => new
                    {
                        OrderId = o.Id,
                        Type = o.Type.ToString(),
                        o.Instructions,
                        o.MedicationName,
                        o.Dose,
                        o.Route,
                        o.Frequency,
                        o.IvFluid,
                        o.IvVolumeMl,
                        o.IvRateMlPerHour,
                        o.OrderedAt,
                        Status = o.Status.ToString(),
                        o.CompletedAt
                    })
            });

            return Ok(result);
        }

        [HttpPost("{encounterId}/admit")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> AdmitPatient(string encounterId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var encounter = await _db.Encounters.FirstOrDefaultAsync(e =>
                e.Id == encounterId &&
                e.FacilityId == facilityId &&
                e.AssignedDoctorId == doctorId);

            if (encounter == null)
                return NotFound(new { Message = "Patient encounter not found." });
            if (encounter.Status == EncounterStatus.Completed)
                return BadRequest(new { Message = "A discharged patient cannot be admitted from this encounter." });
            if (encounter.IsAdmitted)
                return Conflict(new { Message = "Patient is already admitted." });

            encounter.IsAdmitted = true;
            encounter.AdmittedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Patient admitted successfully." });
        }

        [HttpPost("{encounterId}/orders")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CreateCareOrder(
            string encounterId,
            [FromBody] CreateInpatientCareOrderRequest request)
        {
            if (!Enum.TryParse<InpatientCareOrderType>(request.Type, true, out var orderType) ||
                !Enum.IsDefined(orderType))
            {
                return BadRequest(new { Message = "Choose a valid order type." });
            }

            if (string.IsNullOrWhiteSpace(request.Instructions))
                return BadRequest(new { Message = "Order instructions are required." });

            if (orderType == InpatientCareOrderType.Medication &&
                (string.IsNullOrWhiteSpace(request.MedicationName) ||
                 string.IsNullOrWhiteSpace(request.Dose) ||
                 string.IsNullOrWhiteSpace(request.Route) ||
                 string.IsNullOrWhiteSpace(request.Frequency)))
            {
                return BadRequest(new { Message = "Medication name, dose, route, and frequency are required." });
            }

            if (orderType == InpatientCareOrderType.Intravenous &&
                (string.IsNullOrWhiteSpace(request.IvFluid) ||
                 request.IvVolumeMl is null or <= 0 ||
                 request.IvRateMlPerHour is null or <= 0))
            {
                return BadRequest(new { Message = "IV fluid, volume, and rate are required and must be greater than zero." });
            }

            var facilityId = User.FindFirstValue("FacilityId")!;
            var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var encounter = await _db.Encounters.FirstOrDefaultAsync(e =>
                e.Id == encounterId &&
                e.FacilityId == facilityId &&
                e.AssignedDoctorId == doctorId &&
                e.IsAdmitted &&
                e.Status != EncounterStatus.Completed);

            if (encounter == null)
                return NotFound(new { Message = "Active inpatient encounter not found." });

            var order = new InpatientCareOrder
            {
                Id = Guid.NewGuid().ToString(),
                EncounterId = encounter.Id,
                Type = orderType,
                Instructions = request.Instructions.Trim(),
                MedicationName = orderType == InpatientCareOrderType.Medication ? request.MedicationName?.Trim() : null,
                Dose = orderType == InpatientCareOrderType.Medication ? request.Dose?.Trim() : null,
                Route = orderType == InpatientCareOrderType.Medication ? request.Route?.Trim() : null,
                Frequency = orderType == InpatientCareOrderType.Medication ? request.Frequency?.Trim() : null,
                IvFluid = orderType == InpatientCareOrderType.Intravenous ? request.IvFluid?.Trim() : null,
                IvVolumeMl = orderType == InpatientCareOrderType.Intravenous ? request.IvVolumeMl : null,
                IvRateMlPerHour = orderType == InpatientCareOrderType.Intravenous ? request.IvRateMlPerHour : null,
                OrderedByDoctorId = doctorId,
                OrderedAt = DateTime.UtcNow
            };

            _db.InpatientCareOrders.Add(order);
            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Inpatient care order sent to nursing." });
        }

        [HttpPost("orders/{orderId}/complete")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> CompleteCareOrder(string orderId)
        {
            var facilityId = User.FindFirstValue("FacilityId")!;
            var nurseId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var order = await _db.InpatientCareOrders
                .Include(o => o.Encounter)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.Encounter.FacilityId == facilityId);

            if (order == null)
                return NotFound(new { Message = "Inpatient care order not found." });
            if (!order.Encounter.IsAdmitted || order.Encounter.Status == EncounterStatus.Completed)
                return BadRequest(new { Message = "The patient is no longer admitted." });
            if (order.Status == InpatientCareOrderStatus.Completed)
                return Conflict(new { Message = "This order is already marked complete." });

            order.Status = InpatientCareOrderStatus.Completed;
            order.CompletedByNurseId = nurseId;
            order.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("QueueUpdated");

            return Ok(new { Message = "Order marked complete." });
        }
    }
}
