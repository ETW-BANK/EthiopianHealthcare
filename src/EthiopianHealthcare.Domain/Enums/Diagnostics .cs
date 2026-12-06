using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Domain.Enums
{
    public enum ServiceDepartment
    {
        Laboratory,
        Radiology,
        Cardiology,
        Endoscopy
    }

    public enum DiagnosticStatus
    {
        Requested,
        InProgress,
        Completed
    }

    public enum ParameterInputType
    {
        Numeric,
        Dropdown,
        Text
    }
}
