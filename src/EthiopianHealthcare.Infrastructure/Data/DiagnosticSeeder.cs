using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EthiopianHealthcare.Infrastructure.Data
{
    public static class DiagnosticSeeder
    {
        public static async Task SeedAsync(HealthcareDbContext db)
        {
            if (await db.DiagnosticServices.AnyAsync()) return;

            var services = new List<DiagnosticService>();

            // --- 1. LABORATORY: Hematology ---
            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Complete Blood Count (CBC)",
                Department = ServiceDepartment.Laboratory,
                Category = "Haematology",
                RequiresParameters = true,
                Parameters = new List<DiagnosticParameter>
                {
                    new() { Id = Guid.NewGuid().ToString(), Name = "Hemoglobin", InputType = ParameterInputType.Numeric, Unit = "g/dL", MinNormal = 12, MaxNormal = 16 },
                    new() { Id = Guid.NewGuid().ToString(), Name = "White Blood Cells (WBC)", InputType = ParameterInputType.Numeric, Unit = "x10^9/L", MinNormal = 4, MaxNormal = 11 },
                    new() { Id = Guid.NewGuid().ToString(), Name = "Platelets", InputType = ParameterInputType.Numeric, Unit = "x10^9/L", MinNormal = 150, MaxNormal = 450 }
                }
            });

            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Malaria Blood Smear",
                Department = ServiceDepartment.Laboratory,
                Category = "Haematology",
                RequiresParameters = true,
                Parameters = new List<DiagnosticParameter>
                {
                    new() { Id = Guid.NewGuid().ToString(), Name = "Result", InputType = ParameterInputType.Dropdown, DropdownOptionsJson = "[\"Positive\", \"Negative\"]" },
                    new() { Id = Guid.NewGuid().ToString(), Name = "Species", InputType = ParameterInputType.Dropdown, DropdownOptionsJson = "[\"P. falciparum\", \"P. vivax\", \"Mixed\", \"N/A\"]" }
                }
            });

            // --- 2. LABORATORY: Biochemistry ---
            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Lipid Profile",
                Department = ServiceDepartment.Laboratory,
                Category = "Biochemistry",
                RequiresParameters = true,
                Parameters = new List<DiagnosticParameter>
                {
                    new() { Id = Guid.NewGuid().ToString(), Name = "Total Cholesterol", InputType = ParameterInputType.Numeric, Unit = "mmol/L", MinNormal = 0, MaxNormal = 5.2 },
                    new() { Id = Guid.NewGuid().ToString(), Name = "LDL", InputType = ParameterInputType.Numeric, Unit = "mmol/L", MinNormal = 0, MaxNormal = 3.0 },
                    new() { Id = Guid.NewGuid().ToString(), Name = "HDL", InputType = ParameterInputType.Numeric, Unit = "mmol/L", MinNormal = 1.0, MaxNormal = 2.0 },
                    new() { Id = Guid.NewGuid().ToString(), Name = "Triglycerides", InputType = ParameterInputType.Numeric, Unit = "mmol/L", MinNormal = 0, MaxNormal = 1.7 }
                }
            });

            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Blood Glucose",
                Department = ServiceDepartment.Laboratory,
                Category = "Biochemistry",
                RequiresParameters = true,
                Parameters = new List<DiagnosticParameter>
                {
                    new() { Id = Guid.NewGuid().ToString(), Name = "Glucose", InputType = ParameterInputType.Numeric, Unit = "mg/dL", MinNormal = 70, MaxNormal = 100 }
                }
            });

            // --- 3. RADIOLOGY ---
            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Chest X-Ray (PA View)",
                Department = ServiceDepartment.Radiology,
                Category = "X-Ray",
                RequiresParameters = false // Radiology uses reports, not numeric inputs
            });

            services.Add(new DiagnosticService
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Abdominal Ultrasound",
                Department = ServiceDepartment.Radiology,
                Category = "Ultrasound",
                RequiresParameters = false
            });

            db.DiagnosticServices.AddRange(services);
            await db.SaveChangesAsync();
        }
    }
}