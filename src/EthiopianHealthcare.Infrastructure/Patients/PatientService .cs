using EthiopianHealthcare.Application.Numbering;
using EthiopianHealthcare.Application.Patients;
using EthiopianHealthcare.Domain.Entities;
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

        public async Task<string> RegisterPatientAsync(RegisterPatientRequest request, bool forceRegister, CancellationToken ct = default)
        {
            // 1. HARD DUPLICATE CHECK (Always runs, even if forceRegister is true)
            var existingById = await _db.Persons.FirstOrDefaultAsync(p =>
                (request.FaydaId != null && p.FaydaId == request.FaydaId) ||
                (request.PassportNo != null && p.PassportNo == request.PassportNo) ||
                (request.KebeleId != null && p.KebeleId == request.KebeleId) ||
                (request.DriverLicenseNo != null && p.DriverLicenseNo == request.DriverLicenseNo), ct);

            if (existingById != null)
            {
                throw new InvalidOperationException("ID_EXISTS:" + existingById.Id);
            }

            // 2. SOFT DUPLICATE CHECK (Skips if forceRegister is true)
            if (!forceRegister && !string.IsNullOrEmpty(request.Phone))
            {
                var potentialMatches = await _db.Persons
                    .Where(p => p.Phone == request.Phone)
                    .ToListAsync(ct);

                foreach (var match in potentialMatches)
                {
                    var name1 = match.FullName.Replace(" ", "").ToLower();
                    var name2 = request.FullName.Replace(" ", "").ToLower();
                    var dobMatch = match.DateOfBirth.Year == request.DateOfBirth.Year &&
                                   match.DateOfBirth.Month == request.DateOfBirth.Month &&
                                   match.DateOfBirth.Day == request.DateOfBirth.Day;

                    if (name1 == name2 && dobMatch)
                    {
                        throw new InvalidOperationException("ID_EXISTS:" + match.Id);
                    }
                }
            }

            // 3. CREATE THE PERSON
            var person = new Person
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                DateOfBirth = request.DateOfBirth,
                Sex = request.Sex,
                FaydaId = request.FaydaId,
                PassportNo = request.PassportNo,
                Phone = request.Phone,
                Region = request.Region,
                KebeleId = request.KebeleId,
                DriverLicenseNo = request.DriverLicenseNo,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "Receptionist"
            };

            _db.Persons.Add(person);
            await _db.SaveChangesAsync(ct);

            return person.Id;
        }
        // 👆 END OF MISSING METHOD 👆

        public async Task<(string PersonId, string PatientNumber)> RegisterAndTriageAsync(RegisterPatientRequest request, bool forceRegister, string facilityId, CancellationToken ct = default)

        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // 1. Register the Person
            var personId = await RegisterPatientAsync(request, forceRegister, ct);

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
            var facility = await _db.Facilities.FindAsync(new object[] { facilityId }, ct)
                ?? throw new InvalidOperationException("Facility not found.");

            // 1. Check if they are ALREADY in the queue (not completed)
            var existingEncounter = await _db.Encounters
                .FirstOrDefaultAsync(e => e.PersonId == personId &&
                                          e.FacilityId == facilityId &&
                                          e.Status != Domain.Enums.EncounterStatus.Completed, ct);

            if (existingEncounter != null)
            {
                // They are already waiting, in triage, or with a doctor. 
                // Just return the existing encounter ID so the UI doesn't create a duplicate.
                return existingEncounter.Id;
            }

            // 2. If not, find their patient number
            var patientNumber = await _db.PatientNumbers
                .FirstOrDefaultAsync(pn => pn.PersonId == personId && pn.IssuingFacilityId == facilityId, ct);

            // Auto-issue a number if they don't have one at this facility yet
            if (patientNumber == null)
            {
                var sequence = await _sequenceProvider.GetNextAsync(facilityId, ct);
                string prefix = facility.Type == Domain.Enums.FacilityType.Hospital ? "HSP" : "HLC";
                string number = $"{prefix}-{facility.FacilityCode}-{sequence:D5}";

                patientNumber = new PatientNumber
                {
                    Id = Guid.NewGuid().ToString(),
                    Number = number,
                    PersonId = personId,
                    IssuingFacilityId = facility.Id,
                    IssuingFacilityCode = facility.FacilityCode,
                    Sequence = (int)sequence,
                    IssuedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _db.PatientNumbers.Add(patientNumber);
            }

            // 3. Create a new encounter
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
        public async Task UpdatePatientAsync(string personId, UpdatePatientRequest request, CancellationToken ct = default)
        {
            var person = await _db.Persons.FindAsync(new object[] { personId }, ct)
                 ?? throw new InvalidOperationException("Patient not found.");

            // Only update if a new value is provided
            if (!string.IsNullOrWhiteSpace(request.FaydaId)) person.FaydaId = request.FaydaId;
            if (!string.IsNullOrWhiteSpace(request.KebeleId)) person.KebeleId = request.KebeleId;
            if (!string.IsNullOrWhiteSpace(request.DriverLicenseNo)) person.DriverLicenseNo = request.DriverLicenseNo;
            if (!string.IsNullOrWhiteSpace(request.Phone)) person.Phone = request.Phone;
            if (!string.IsNullOrWhiteSpace(request.PassportNo)) person.PassportNo = request.PassportNo;

            person.UpdatedAt = DateTime.UtcNow;
            person.UpdatedBy = "Receptionist";

            await _db.SaveChangesAsync(ct);
        }

       
    }
}