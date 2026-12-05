using FluentValidation;

namespace Application.Apartments.Commands;

public class UpdateApartmentCommandValidator : AbstractValidator<UpdateApartmentCommand>
{
    public UpdateApartmentCommandValidator()
    {
        RuleFor(x => x.ApartmentId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.AmenityIds)
            .NotEmpty();

        RuleForEach(x => x.AmenityIds)
            .NotEmpty();

        When(x => x.Attributes is not null, () =>
        {
            RuleFor(x => x.Attributes!.Address)
                .MaximumLength(255)
                .When(x => x.Attributes!.Address is not null);

            RuleFor(x => x.Attributes!.Area)
                .GreaterThan(0)
                .When(x => x.Attributes!.Area.HasValue);

            RuleFor(x => x.Attributes!.Rooms)
                .GreaterThan(0)
                .When(x => x.Attributes!.Rooms.HasValue);

            RuleFor(x => x.Attributes!.Price)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Attributes!.Price.HasValue);

            RuleFor(x => x.Attributes!.Floor)
                .GreaterThan(0)
                .When(x => x.Attributes!.Floor.HasValue);

            RuleFor(x => x.Attributes!.TotalFloors)
                .GreaterThan(0)
                .When(x => x.Attributes!.TotalFloors.HasValue);

            RuleFor(x => x.Attributes!.YearBuilt)
                .InclusiveBetween(1800, DateTime.UtcNow.Year)
                .When(x => x.Attributes!.YearBuilt.HasValue);
        });
    }
}
