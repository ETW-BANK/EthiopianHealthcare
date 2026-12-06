using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Patients
{
    public class RegisterPatientValidator : AbstractValidator<RegisterPatientRequest>
    {
        public RegisterPatientValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Patient name is required.")
                .MaximumLength(200);

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Date of Birth cannot be in the future.");

            //RuleFor(x => x.Phone)
            //    .Matches(@"^\+?[0-9]{9,15}$").When(x => !string.IsNullOrEmpty(x.Phone))
            //    .WithMessage("Invalid phone number format.");

            //// At least one form of ID is highly recommended for deduplication
            //RuleFor(x => x)
            //    .Must(x => !string.IsNullOrEmpty(x.FaydaId) || !string.IsNullOrEmpty(x.PassportNo))
            //    .WithMessage("At least one ID (Fayda or Passport) is strongly recommended to prevent duplicates.");
        }
    }
}
