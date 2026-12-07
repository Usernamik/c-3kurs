using Application.Apartments.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Apartments;
using LanguageExt;
using MediatR;

namespace Application.Apartments.Commands;

public record DeleteApartmentCommand : IRequest<Either<ApartmentException, Apartment>>
{
    public required Guid ApartmentId { get; init; }
}

public class DeleteApartmentCommandHandler(
    IApartmentRepository apartmentRepository,
    IFileStorage fileStorage)
    : IRequestHandler<DeleteApartmentCommand, Either<ApartmentException, Apartment>>
{
    public async Task<Either<ApartmentException, Apartment>> Handle(
        DeleteApartmentCommand request,
        CancellationToken cancellationToken)
    {
        var apartmentId = new ApartmentId(request.ApartmentId);

        return await apartmentRepository.GetById(apartmentId, cancellationToken).MatchAsync(
            apartment => DeleteEntity(apartment, cancellationToken),
            () => new ApartmentNotFoundException(apartmentId));
    }

    private async Task<Either<ApartmentException, Apartment>> DeleteEntity(
        Apartment apartment,
        CancellationToken cancellationToken)
    {
        try
        {
            foreach (var image in apartment.Images)
            {
                var extension = Path.GetExtension(image.OriginalName).ToLowerInvariant();
                var path = $"{apartment.Id.Value}/{image.Id.Value}{extension}";

                await fileStorage.DeleteAsync(path, cancellationToken);
            }

            await apartmentRepository.Delete(apartment, cancellationToken);

            return apartment;
        }
        catch (Exception exception)
        {
            return new ApartmentUnhandledException(apartment.Id, exception);
        }
    }
}
