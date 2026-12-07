using FluentValidation;

namespace Application.Apartments.Commands;

public class DeleteApartmentImageCommandValidator : AbstractValidator<DeleteApartmentImageCommand>
{
    public DeleteApartmentImageCommandValidator()
    {
        RuleFor(x => x.ImageId)
            .NotEmpty();
    }
}
