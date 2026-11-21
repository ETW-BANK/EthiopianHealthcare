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

        // 👇 THIS WAS MISSING 👇
        public async Task<string> RegisterPatientAsync(RegisterPatientRequest request, CancellationToken ct = default)
        {
            // Exact Match on Fayda
            if (!string.IsNullOrWhiteSpace(request.FaydaId))
            {
                var exactFayda = await _db.Persons.FirstOrDefaultAsync(p => p.FaydaId == request.FaydaId, ct);
                if (exactFayda != null) return exactFayda.Id;
            }

            // Exact Match on Passport
            if (!string.IsNullOrWhiteSpace(request.PassportNo))
            {
                var exactPassport = await _db.Persons.FirstOrDefaultAsync(p => p.PassportNo == request.PassportNo, ct);
                if (exactPassport != null) return exactPassport.Id;
            }

            // Fuzzy Match on Name + DOB
            var nameToCheck = request.FullName.Trim().ToLower();
            var possibleDuplicate = await _db.Persons
                .FirstOrDefaultAsync(p =>
                    p.DateOfBirth == request.DateOfBirth &&
                    p.FullName.ToLower().Contains(nameToCheck), ct);

            if (possibleDuplicate != null)
            {
                throw new InvalidOperationException(
                    $"A patient with a similar name ({possibleDuplicate.FullName}) and the exact same Date of Birth already exists. " +
                    $"Person ID: {possibleDuplicate.Id}. Please verify if this is the same person.");
            }

            // Create new Person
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
                CreatedBy = "RECEPTIONIST"
            };

            _db.Persons.Add(person);
            await _db.SaveChangesAsync(ct);

            return person.Id;
        }
        // 👆 END OF MISSING METHOD 👆

        public async Task<(string PersonId, string PatientNumber)> RegisterAndTriageAsync(
            RegisterPatientRequest request, string facilityId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // 1. Register the Person
            var personId = await RegisterPatientAsync(request, ct);

            // 2. Get the Facility
            var facility = await _db.Facilities.FindAsync(new object[] { facilityId }, ct)
                ?? throw new InvalidOperationException("Facility not found.");

            // 3. Check if they already have a number at this facility
            var existingNumber = await _db.PatientNumbers
                .FirstOrDefaultAsync(pn => pn.PersonId == personId && pn.IssuingFacilityId == facilityId, ct);

            string patientNumberStr;
            string patientNumberId;

            if (existingNumber != null)
            {
                patientNumberStr = existingNumber.Number;
                patientNumberId = existingNumber.Id;
            }
            else
            {
                // 4. Generate a new number
                var sequence = await _sequenceProvider.GetNextAsync(facilityId, ct);
                var prefix = facility.Type == Domain.Enums.FacilityType.Hospital ? "HSP" : "HLC";
                patientNumberStr = $"{prefix}-{facility.FacilityCode}-{sequence:D5}";

                var patientNumber = new Domain.Entities.PatientNumber
                {
                    Id = Guid.NewGuid().ToString(),
                    Number = patientNumberStr,
                    PersonId = personId,
                    IssuingFacilityId = facility.Id,
                    IssuingFacilityCode = facility.FacilityCode,
                    Sequence = (int)sequence,
                    IssuedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _db.PatientNumbers.Add(patientNumber);
                patientNumberId = patientNumber.Id;
            }

            // 5. Create the Encounter
            var encounter = new Domain.Entities.Encounter
            {
                Id = Guid.NewGuid().ToString(),
                PersonId = personId,
                FacilityId = facilityId,
                PatientNumberId = patientNumberId,
                StartedAt = DateTime.UtcNow,
                Status = Domain.Enums.EncounterStatus.WaitingForTriage,
                RecordedBy = "RECEPTIONIST",
                CreatedAt = DateTime.UtcNow
            };

            _db.Encounters.Add(encounter);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return (personId, patientNumberStr);
        }

        public async Task<IssueNumberResponse> IssuePatientNumberAsync(string personId, string facilityId, CancellationToken ct = default)
        {
            var person = await _db.Persons.FindAsync(new object[] { personId }, ct)
                ?? throw new InvalidOperationException("Person not found.");

            var facility = await _db.Facilities.FindAsync(new object[] { facilityId }, ct)
                ?? throw new InvalidOperationException("Facility not found.");

            if (facility.Type == Domain.Enums.FacilityType.Pharmacy)
                throw new InvalidOperationException("Pharmacies cannot issue patient numbers.");

            var sequence = await _sequenceProvider.GetNextAsync(facilityId, ct);
            string prefix = facility.Type == Domain.Enums.FacilityType.Hospital ? "HSP" : "HLC";
            string number = $"{prefix}-{facility.FacilityCode}-{sequence:D5}";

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
            var patientNumber = await _db.PatientNumbers
                .FirstOrDefaultAsync(pn => pn.PersonId == personId && pn.IssuingFacilityId == facilityId, ct)
                ?? throw new InvalidOperationException("Patient does not have a number at this facility.");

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