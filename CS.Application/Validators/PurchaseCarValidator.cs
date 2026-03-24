using FluentValidation;
using CS.Application.DTOs.Purchases;

namespace CS.Application.Validators;

public class PurchaseCarValidator : AbstractValidator<PurchaseCarDto>
{
    public PurchaseCarValidator()
    {
        RuleFor(x => x.ModelId)
            .NotEmpty()
            .WithMessage("ModelId is required");

        RuleFor(x => x.Year)
            .InclusiveBetween(1950, DateTime.UtcNow.Year + 1)
            .WithMessage("Year is not valid");

        RuleFor(x => x.Color)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Mileage)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0)
            .WithMessage("UnitPrice must be greater than zero");

        RuleFor(x => x.Quantity)
            .GreaterThan(0);
    }
}