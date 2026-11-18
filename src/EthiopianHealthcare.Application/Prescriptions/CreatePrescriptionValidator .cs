using FluentValidation;

namespace EthiopianHealthcare.Application.Prescriptions
{
    public class CreatePrescriptionValidator : AbstractValidator<CreatePrescriptionRequest>
    {
        public CreatePrescriptionValidator()
        {
            RuleFor(x => x.PatientNumber).NotEmpty();

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("A prescription must contain at least one medication.");

            RuleForEach(x => x.Items).ChildRules(items =>
            {
                items.RuleFor(i => i.DrugName).NotEmpty();
                items.RuleFor(i => i.Dose).NotEmpty();
                items.RuleFor(i => i.Quantity)
                    .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
                items.RuleFor(i => i.DurationDays)
                    .GreaterThan(0).WithMessage("Duration must be at least 1 day.");
            });
        }
    }
}
