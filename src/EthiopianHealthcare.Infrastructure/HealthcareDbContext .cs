
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;



namespace EthiopianHealthcare.Infrastructure
{
    public class HealthcareDbContext : DbContext
    {
        public HealthcareDbContext(DbContextOptions<HealthcareDbContext> options)
            : base(options) { }

        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Facility> Facilities => Set<Facility>();
        public DbSet<PatientNumber> PatientNumbers => Set<PatientNumber>();
        public DbSet<Encounter> Encounters => Set<Encounter>();
        public DbSet<EthiopianHealthcare.Domain.Entities.Prescription> Prescriptions => Set<EthiopianHealthcare.Domain.Entities.Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
        public DbSet<PharmacySuggestion> PharmacySuggestions => Set<PharmacySuggestion>();
        public DbSet<SuggestionItem> SuggestionItems => Set<SuggestionItem>();
        public DbSet<PrescriptionEvent> PrescriptionEvents => Set<PrescriptionEvent>();
        public DbSet<PatientNumberCounter> PatientNumberCounters => Set<PatientNumberCounter>();
        public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
        public DbSet<VitalsRecord> VitalsRecords => Set<VitalsRecord>();
        public DbSet<LabRequest> LabRequests => Set<LabRequest>();
        public DbSet<LabResult> LabResults => Set<LabResult>();
        public DbSet<InpatientCareOrder> InpatientCareOrders => Set<InpatientCareOrder>();
        public DbSet<Ward> Wards => Set<Ward>();
        public DbSet<Bed> Beds => Set<Bed>();
        // Add to DbSets
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<AppointmentLabTest> AppointmentLabTests => Set<AppointmentLabTest>();

        public DbSet<DiagnosticService> DiagnosticServices => Set<DiagnosticService>();
        public DbSet<DiagnosticParameter> DiagnosticParameters => Set<DiagnosticParameter>();
        public DbSet<DiagnosticRequest> DiagnosticRequests => Set<DiagnosticRequest>();
        public DbSet<DiagnosticResult> DiagnosticResults => Set<DiagnosticResult>();
        public DbSet<DiagnosticResultDetail> DiagnosticResultDetails => Set<DiagnosticResultDetail>();

        protected override void OnModelCreating(ModelBuilder b)
        {


            // ── Person ─────────────────────────────────────────────────
            b.Entity<Person>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);        // ULID

                e.Property(x => x.FullName).HasMaxLength(200).IsRequired();

                // Partial unique indexes: only enforce when the attribute is present
                e.HasIndex(x => x.FaydaId)
                    .IsUnique()
                    .HasFilter("\"FaydaId\" IS NOT NULL");

                e.HasIndex(x => x.PassportNo)
                    .IsUnique()
                    .HasFilter("\"PassportNo\" IS NOT NULL");

                e.HasIndex(x => x.KebeleId)
                    .IsUnique()
                    .HasFilter("\"KebeleId\" IS NOT NULL");

                e.HasIndex(x => x.RefugeeId)
                    .IsUnique()
                    .HasFilter("\"RefugeeId\" IS NOT NULL");
                e.HasIndex(x => x.DriverLicenseNo)
    .IsUnique()
    .HasFilter("\"DriverLicenseNo\" IS NOT NULL");
                // Dedup lookup
                e.HasIndex(x => new { x.FullName, x.DateOfBirth });
            });

            b.Entity<StaffMember>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.HasIndex(x => x.Email).IsUnique(); // Emails must be unique

                e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
                e.Property(x => x.Role).HasMaxLength(50).IsRequired();

                // A staff member must belong to a facility
                e.HasOne(x => x.Facility)
                    .WithMany()
                    .HasForeignKey(x => x.FacilityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            // ── Facility ───────────────────────────────────────────────
            b.Entity<Facility>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
                e.Property(x => x.FacilityCode).HasMaxLength(10).IsRequired();
                e.HasIndex(x => x.FacilityCode).IsUnique();
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            });

            // ── PatientNumber ──────────────────────────────────────────
            b.Entity<PatientNumber>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
                e.Property(x => x.Number).HasMaxLength(40).IsRequired();
                e.Property(x => x.IssuingFacilityCode).HasMaxLength(10).IsRequired();

                // The number typed at a pharmacy must be globally unique
                e.HasIndex(x => x.Number).IsUnique();

                // A facility can't issue the same sequence twice
                e.HasIndex(x => new { x.IssuingFacilityId, x.Sequence }).IsUnique();

                e.HasOne(x => x.Person)
                    .WithMany(p => p.PatientNumbers)
                    .HasForeignKey(x => x.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.IssuingFacility)
                    .WithMany(f => f.IssuedPatientNumbers)
                    .HasForeignKey(x => x.IssuingFacilityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            b.Entity<Ward>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasOne(x => x.Facility).WithMany().HasForeignKey(x => x.FacilityId).OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<Bed>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasOne(x => x.Ward).WithMany(w => w.Beds).HasForeignKey(x => x.WardId).OnDelete(DeleteBehavior.Cascade);
            });
            // ── Encounter ──────────────────────────────────────────────
            b.Entity<Encounter>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
                e.Property(x => x.AssignedDoctorId).HasMaxLength(36);
                e.HasOne(x => x.Person)
                    .WithMany(p => p.Encounters)
                    .HasForeignKey(x => x.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Facility)
                    .WithMany(f => f.Encounters)
                    .HasForeignKey(x => x.FacilityId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.PatientNumber)
                    .WithMany()
                    .HasForeignKey(x => x.PatientNumberId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.PersonId, x.StartedAt });
                e.HasIndex(x => new { x.FacilityId, x.IsAdmitted, x.Status });
                e.HasOne(x => x.Bed).WithMany().HasForeignKey(x => x.BedId).OnDelete(DeleteBehavior.SetNull);

            });

            b.Entity<InpatientCareOrder>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
                e.Property(x => x.Instructions).IsRequired();
                e.Property(x => x.OrderedByDoctorId).HasMaxLength(36).IsRequired();
                e.Property(x => x.CompletedByNurseId).HasMaxLength(36);
                e.HasOne(x => x.Encounter)
                    .WithMany(en => en.InpatientCareOrders)
                    .HasForeignKey(x => x.EncounterId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.EncounterId, x.Status, x.OrderedAt });
            });

            b.Entity<VitalsRecord>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                // 1-to-1 relationship with Encounter
                e.HasOne(x => x.Encounter)
                    .WithOne(en => en.Vitals)
                    .HasForeignKey<VitalsRecord>(x => x.EncounterId)
                    .OnDelete(DeleteBehavior.Cascade); // If an encounter is deleted, delete its vitals

                // Make sure an encounter can only have ONE vitals record
                e.HasIndex(x => x.EncounterId).IsUnique();
            });

            // ── Prescription ───────────────────────────────────────────
            b.Entity<EthiopianHealthcare.Domain.Entities.Prescription>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Person)
                    .WithMany(p => p.Prescriptions)
                    .HasForeignKey(x => x.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Encounter)
                    .WithMany(en => en.Prescriptions)
                    .HasForeignKey(x => x.EncounterId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.IssuingFacility)
                    .WithMany()
                    .HasForeignKey(x => x.IssuingFacilityId)
                    .OnDelete(DeleteBehavior.Restrict);
                // 👇 ADD THIS BLOCK
                e.HasOne(x => x.Prescriber)
                    .WithMany()
                    .HasForeignKey(x => x.PrescriberId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.PersonId, x.PrescribedAt });
                e.HasIndex(x => x.Status);
            });

            b.Entity<PrescriptionItem>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Prescription)
                    .WithMany(p => p.Items)
                    .HasForeignKey(x => x.PrescriptionId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => new { x.PrescriptionId, x.Version });
            });

            // ── PharmacySuggestion ─────────────────────────────────────
            b.Entity<PharmacySuggestion>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Prescription)
                    .WithMany(p => p.Suggestions)
                    .HasForeignKey(x => x.PrescriptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.PharmacyFacility)
                    .WithMany()
                    .HasForeignKey(x => x.PharmacyFacilityId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 👇 ADD THIS BLOCK
                e.HasOne(x => x.Pharmacist)
                    .WithMany()
                    .HasForeignKey(x => x.PharmacistId)
                    .OnDelete(DeleteBehavior.Restrict);

                // ONE pending suggestion per prescription
                e.HasIndex(x => x.PrescriptionId)
                    .IsUnique()
                    .HasFilter("\"Status\" = 0");   // 0 = Pending
            });

            b.Entity<SuggestionItem>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Suggestion)
                    .WithMany(s => s.ProposedItems)
                    .HasForeignKey(x => x.SuggestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            b.Entity<PatientNumberCounter>(e =>
            {
                e.HasKey(x => x.FacilityId);
                e.HasOne(x => x.Facility)
                    .WithOne()
                    .HasForeignKey<PatientNumberCounter>(x => x.FacilityId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            // ── PrescriptionEvent ──────────────────────────────────────
            b.Entity<PrescriptionEvent>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Prescription)
                    .WithMany(p => p.Events)
                    .HasForeignKey(x => x.PrescriptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.PrescriptionId, x.OccurredAt });

                // Only one Closed event per prescription
                e.HasIndex(x => x.PrescriptionId)
                    .IsUnique()
                    .HasFilter($"\"ToStatus\" = {(int)PrescriptionStatus.Closed}");
            });

            // ── LabRequest & LabResult ─────────────────────────────────
            b.Entity<LabRequest>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);

                e.HasOne(x => x.Encounter)
                    .WithMany(en => en.LabRequests)
                    .HasForeignKey(x => x.EncounterId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Result)
                    .WithOne(r => r.LabRequest)
                    .HasForeignKey<LabResult>(r => r.LabRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<LabResult>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
            });

            b.Entity<Appointment>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasOne(x => x.Person).WithMany().HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Facility).WithMany().HasForeignKey(x => x.FacilityId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Doctor).WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.CreatedByDoctor).WithMany().HasForeignKey(x => x.CreatedByDoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasMany(x => x.LabTests).WithOne(x => x.Appointment).HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Cascade);

                // Index for fast lookup by person and status
                e.HasIndex(x => new { x.PersonId, x.Status, x.ScheduledDate });
            });

            b.Entity<AppointmentLabTest>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(36);
                e.Property(x => x.TestName).IsRequired();
                e.HasIndex(x => x.AppointmentId);
            });
            // In OnModelCreating
            b.Entity<DiagnosticService>(e => {
                e.HasKey(x => x.Id);
                e.HasMany(x => x.Parameters).WithOne(p => p.DiagnosticService).HasForeignKey(p => p.DiagnosticServiceId).OnDelete(DeleteBehavior.Cascade);
            });

            b.Entity<DiagnosticRequest>(e => {
                e.HasKey(x => x.Id);
                e.HasOne(x => x.Encounter).WithMany(x => x.DiagnosticRequests).HasForeignKey(x => x.EncounterId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.DiagnosticService).WithMany().HasForeignKey(x => x.DiagnosticServiceId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Result).WithOne(r => r.DiagnosticRequest).HasForeignKey<DiagnosticResult>(r => r.DiagnosticRequestId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
