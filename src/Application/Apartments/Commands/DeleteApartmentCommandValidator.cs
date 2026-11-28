using FluentValidation;

namespace Application.Apartments.Commands;

public class DeleteApartmentCommandValidator : AbstractValidator<DeleteApartmentCommand>
{
    public DeleteApartmentCommandValidator()
    {
        RuleFor(x => x.ApartmentId)
            .NotEmpty();
    }
}
