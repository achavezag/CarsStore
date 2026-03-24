using FluentValidation;
using CS.Application.DTOs.Purchases;

namespace CS.Application.Validators;

public class PurchaseRequestValidator : AbstractValidator<PurchaseRequestDto>
{
    public PurchaseRequestValidator()
    {
        RuleFor(x => x.MakeId)
            .NotEmpty()
            .WithMessage("MakeId is required");

        RuleFor(x => x.Cars)
            .NotEmpty()
            .WithMessage("At least one car must be included");

        RuleForEach(x => x.Cars)
            .SetValidator(new PurchaseCarValidator());
    }
}