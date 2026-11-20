using EthiopianHealthcare.Application.Lab;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Infrastructure.Lab
{
    public class LabService : ILabService
    {
        private readonly HealthcareDbContext _db;

        public LabService(HealthcareDbContext db) => _db = db;

        public async Task<List<LabQueueDto>> GetLabQueueAsync(string facilityId, CancellationToken ct = default)
        {
            return await _db.LabRequests
                .AsNoTracking()
                .Include(lr => lr.Encounter)
                    .ThenInclude(e => e.Person)
                .Include(lr => lr.Encounter)
                    .ThenInclude(e => e.PatientNumber)
                .Where(lr => lr.Encounter.FacilityId == facilityId && lr.Status == LabStatus.Requested)
                .OrderBy(lr => lr.RequestedAt)
                .Select(lr => new LabQueueDto(
                    lr.Id,
                    lr.Encounter.Person.FullName,
                    lr.Encounter.PatientNumber.Number,
                    lr.TestName,
                    lr.RequestedAt
                ))
                .ToListAsync(ct);
        }

        public async Task UploadResultAsync(UploadResultRequest request, string labTechId, CancellationToken ct = default)
        {
            var labRequest = await _db.LabRequests
                .Include(lr => lr.Encounter)
                .FirstOrDefaultAsync(lr => lr.Id == request.LabRequestId, ct)
                ?? throw new InvalidOperationException("Lab request not found.");

            if (labRequest.Status != LabStatus.Requested)
                throw new InvalidOperationException("This lab request has already been processed.");

            // 1. Create the result
            var result = new LabResult
            {
                Id = Guid.NewGuid().ToString(),
                LabRequestId = labRequest.Id,
                ResultValue = request.ResultValue,
                Remarks = request.Remarks,
                UploadedByLabTechId = labTechId,
                UploadedAt = DateTime.UtcNow
            };

            _db.LabResults.Add(result);

            // 2. Update the request status
            labRequest.Status = LabStatus.ResultReady;

            // 3. Send the patient back to the Doctor
            labRequest.Encounter.Status = EncounterStatus.ResultsReadyForDoctor;

            await _db.SaveChangesAsync(ct);
        }
    }
}
