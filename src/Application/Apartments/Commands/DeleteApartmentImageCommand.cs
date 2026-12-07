using Application.Apartments.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Apartments;
using LanguageExt;
using MediatR;

namespace Application.Apartments.Commands;

public record DeleteApartmentImageCommand : IRequest<Either<ApartmentException, ApartmentImage>>
{
    public required Guid ImageId { get; init; }
}

public class DeleteApartmentImageCommandHandler(
    IApartmentImageRepository imageRepository,
    IFileStorage fileStorage)
    : IRequestHandler<DeleteApartmentImageCommand, Either<ApartmentException, ApartmentImage>>
{
    public async Task<Either<ApartmentException, ApartmentImage>> Handle(
        DeleteApartmentImageCommand request,
        CancellationToken cancellationToken)
    {
        var imageId = new ApartmentImageId(request.ImageId);

        return await imageRepository.GetById(imageId, cancellationToken).MatchAsync(
            image => DeleteEntity(image, cancellationToken),
            () => new ApartmentImageNotFoundException(imageId));
    }

    private async Task<Either<ApartmentException, ApartmentImage>> DeleteEntity(
        ApartmentImage image,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(image.OriginalName).ToLowerInvariant();
        var path = $"{image.ApartmentId.Value}/{image.Id.Value}{extension}";

        try
        {
            await fileStorage.DeleteAsync(path, cancellationToken);
            await imageRepository.Delete(image, cancellationToken);

            return image;
        }
        catch (Exception exception)
        {
            return new ApartmentUnhandledException(image.ApartmentId, exception);
        }
    }
}
