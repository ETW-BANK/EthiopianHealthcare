using EthiopianHealthcare.Application.Numbering;
using EthiopianHealthcare.Application.Patients;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;


namespace EthiopianHealthcare.Infrastructure.Patients
{
    public class PatientService : IPatientService
    {
        private readonly HealthcareDbContext _db;
        private readonly IPatientSequenceProvider _sequenceProvider;

        public PatientService(HealthcareDbContext db, IPatientSequenceProvider sequenceProvider)
        {
            _db = db;
            _sequenceProvider = sequenceProvider;
        }

        public async Task<string> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken ct = default)
        {
            // 1. Exact Match on Fayda
            if (!string.IsNullOrWhiteSpace(request.FaydaId))
            {
                var exactFayda = await _db.Persons.FirstOrDefaultAsync(p => p.FaydaId == request.FaydaId, ct);
                if (exactFayda != null) return exactFayda.Id;
            }

            // 2. Exact Match on Passport
            if (!string.IsNullOrWhiteSpace(request.PassportNo))
            {
                var exactPassport = await _db.Persons.FirstOrDefaultAsync(p => p.PassportNo == request.PassportNo, ct);
                if (exactPassport != null) return exactPassport.Id;
            }

            // 3. Fuzzy Match on Name + DOB (The Safety Net)
            // We check if a person exists with the same Date of Birth, 
            // and a very similar name (using a simple Contains check for now).
            var nameToCheck = request.FullName.Trim().ToLower();
            var possibleDuplicate = await _db.Persons
                .FirstOrDefaultAsync(p =>
                    p.DateOfBirth == request.DateOfBirth &&
                    p.FullName.ToLower().Contains(nameToCheck), ct);

            if (possibleDuplicate != null)
            {
                // 🚨 In a real system, you don't silently merge. You throw an error 
                // and force the receptionist to verify the patient's identity!
                throw new InvalidOperationException(
                    $"A patient with a similar name ({possibleDuplicate.FullName}) and the exact same Date of Birth already exists. " +
                    $"Person ID: {possibleDuplicate.Id}. Please verify if this is the same person.");
            }

            // 4. Create a brand new person
            var person = new Person
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Sex = request.Sex,
                FaydaId = request.FaydaId,
                PassportNo = request.PassportNo,
                Phone = request.Phone,
                Region = request.Region,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _db.Persons.Add(person);
            await _db.SaveChangesAsync(ct);

            return person.Id;
        }

        public async Task<IssueNumberResponse> IssuePatientNumberAsync(string personId, string facilityId, CancellationToken ct = default)
        {
            var person = await _db.Persons.FindAsync(new object[] { personId }, ct)
                ?? throw new InvalidOperationException("Person not found.");

            var facility = await _db.Facilities.FindAsync(new object[] { facilityId }, ct)
                ?? throw new InvalidOperationException("Facility not found.");

            if (facility.Type == Domain.Enums.FacilityType.Pharmacy)
                throw new InvalidOperationException("Pharmacies cannot issue patient numbers.");

            // 1. Get the next sequence number for this facility (e.g., 1)
            var sequence = await _sequenceProvider.GetNextAsync(facilityId, ct);

            // 2. Format the number (e.g., HSP-BL01-00001-7)
            // (Using the Luhn logic we defined earlier. For simplicity here, I'll append the sequence)
            string prefix = facility.Type == Domain.Enums.FacilityType.Hospital ? "HSP" : "HLC";
            string number = $"{prefix}-{facility.FacilityCode}-{sequence:D5}";

            // Note: You can re-add your Luhn check-digit logic here later if you wish.

            // 3. Save to database
            var patientNumber = new PatientNumber
            {
                Id = Guid.NewGuid().ToString(),
                Number = number,
                PersonId = person.Id,
                IssuingFacilityId = facility.Id,
                IssuingFacilityCode = facility.FacilityCode,
                Sequence = (int)sequence,
                IssuedAt = DateTime.UtcNow,
                IsActive = true
            };

            _db.PatientNumbers.Add(patientNumber);
            await _db.SaveChangesAsync(ct);

            return new IssueNumberResponse(number, person.Id);
        }

        public async Task<string> StartVisitAsync(string personId, string facilityId, CancellationToken ct = default)
        {
            // 1. Find the patient's active patient number
            var patientNumber = await _db.PatientNumbers
                .FirstOrDefaultAsync(pn => pn.PersonId == personId && pn.IssuingFacilityId == facilityId, ct)
                ?? throw new InvalidOperationException("Patient does not have a number at this facility.");

            // 2. Create the Encounter
            var encounter = new Domain.Entities.Encounter
            {
                Id = Guid.NewGuid().ToString(),
                PersonId = personId,
                FacilityId = facilityId,
                PatientNumberId = patientNumber.Id,
                StartedAt = DateTime.UtcNow,
                Status = Domain.Enums.EncounterStatus.WaitingForTriage,
                RecordedBy = "RECEPTIONIST",
                CreatedAt = DateTime.UtcNow
            };

            _db.Encounters.Add(encounter);
            await _db.SaveChangesAsync(ct);

            return encounter.Id;
        }
    }
}