using FluentValidation;

namespace Application.Apartments.Commands;

public class UploadApartmentImageCommandValidator : AbstractValidator<UploadApartmentImageCommand>
{
    public UploadApartmentImageCommandValidator()
    {
        RuleFor(x => x.ApartmentId)
            .NotEmpty();

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255);

        RuleFor(x => x.Content)
            .NotNull();
    }
}
