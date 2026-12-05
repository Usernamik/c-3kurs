using Application.Amenities.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Amenities.Commands;

public record DeleteAmenityCommand : IRequest<Either<AmenityException, Amenity>>
{
    public required Guid AmenityId { get; init; }
}

public class DeleteAmenityCommandHandler(IAmenityRepository amenityRepository)
    : IRequestHandler<DeleteAmenityCommand, Either<AmenityException, Amenity>>
{
    public async Task<Either<AmenityException, Amenity>> Handle(
        DeleteAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var amenityId = new AmenityId(request.AmenityId);

        return await amenityRepository.GetById(amenityId, cancellationToken).MatchAsync(
            amenity => CheckNotInUse(amenity, cancellationToken)
                .BindAsync(_ => DeleteEntity(amenity, cancellationToken)),
            () => new AmenityNotFoundException(amenityId));
    }

    private async Task<Either<AmenityException, Unit>> CheckNotInUse(
        Amenity amenity,
        CancellationToken cancellationToken)
    {
        var inUse = await amenityRepository.IsInUse(amenity.Id, cancellationToken);

        return inUse ? new AmenityInUseException(amenity.Id) : Unit.Default;
    }

    private async Task<Either<AmenityException, Amenity>> DeleteEntity(
        Amenity amenity,
        CancellationToken cancellationToken)
    {
        try
        {
            return await amenityRepository.Delete(amenity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AmenityUnhandledException(amenity.Id, exception);
        }
    }
}
