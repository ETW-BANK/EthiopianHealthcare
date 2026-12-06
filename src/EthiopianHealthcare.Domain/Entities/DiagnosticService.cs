using EthiopianHealthcare.Domain.Enums;

namespace EthiopianHealthcare.Domain.Entities
{
    public class DiagnosticService
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!; // e.g., "CBC", "Chest X-Ray"

        public ServiceDepartment Department { get; set; }
        public string Category { get; set; } = default!; // e.g., "Haematology", "X-Ray"

        // Radiology doesn't need specific parameter inputs (it uses reports)
        // Lab tests do.
        public bool RequiresParameters { get; set; } = true;

        public List<DiagnosticParameter> Parameters { get; set; } = new();
    }

    public class DiagnosticParameter
    {
        public string Id { get; set; } = default!;
        public string DiagnosticServiceId { get; set; } = default!;
        public DiagnosticService DiagnosticService { get; set; } = default!;

        public string Name { get; set; } = default!; // e.g., "Hemoglobin", "Color"
        public ParameterInputType InputType { get; set; }

        // For Numeric
        public string? Unit { get; set; } // e.g., "g/dL"
        public double? MinNormal { get; set; }
        public double? MaxNormal { get; set; }

        // For Dropdown (JSON array of options)
        public string? DropdownOptionsJson { get; set; }
    }
}
