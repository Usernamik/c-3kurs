using Application.Apartments.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Apartments;
using LanguageExt;
using MediatR;

namespace Application.Apartments.Commands;

public record UploadApartmentImageCommand : IRequest<Either<ApartmentException, ApartmentImage>>
{
    public required Guid ApartmentId { get; init; }
    public required string FileName { get; init; }
    public required Stream Content { get; init; }
}

public class UploadApartmentImageCommandHandler(
    IApartmentRepository apartmentRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadApartmentImageCommand, Either<ApartmentException, ApartmentImage>>
{
    public async Task<Either<ApartmentException, ApartmentImage>> Handle(
        UploadApartmentImageCommand request,
        CancellationToken cancellationToken)
    {
        var apartmentId = new ApartmentId(request.ApartmentId);

        return await apartmentRepository.GetById(apartmentId, cancellationToken).MatchAsync(
            apartment => Upload(apartment, request, cancellationToken),
            () => new ApartmentNotFoundException(apartmentId));
    }

    private async Task<Either<ApartmentException, ApartmentImage>> Upload(
        Apartment apartment,
        UploadApartmentImageCommand request,
        CancellationToken cancellationToken)
    {
        var imageId = ApartmentImageId.New();
        var extension = Path.GetExtension(Path.GetFileName(request.FileName)).ToLowerInvariant();
        string? savedPath = null;

        try
        {
            savedPath = await fileStorage.SaveAsync(
                apartment.Id.Value,
                imageId.Value,
                extension,
                request.Content,
                cancellationToken);

            var image = apartment.AddImage(imageId, Path.GetFileName(request.FileName));
            await apartmentRepository.Update(apartment, cancellationToken);

            return image;
        }
        catch (Exception exception)
        {
            if (savedPath is not null)
            {
                await fileStorage.DeleteAsync(savedPath, CancellationToken.None);
            }

            return new ApartmentUnhandledException(apartment.Id, exception);
        }
    }
}
