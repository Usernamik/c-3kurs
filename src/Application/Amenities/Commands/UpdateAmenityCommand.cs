using Application.Amenities.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Amenities.Commands;

public record UpdateAmenityCommand : IRequest<Either<AmenityException, Amenity>>
{
    public required Guid AmenityId { get; init; }
    public required string Name { get; init; }
}

public class UpdateAmenityCommandHandler(IAmenityRepository amenityRepository)
    : IRequestHandler<UpdateAmenityCommand, Either<AmenityException, Amenity>>
{
    public async Task<Either<AmenityException, Amenity>> Handle(
        UpdateAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var amenityId = new AmenityId(request.AmenityId);
        var name = request.Name.Trim();

        return await amenityRepository.GetById(amenityId, cancellationToken).MatchAsync(
            amenity => CheckNameIsFree(amenity, name, cancellationToken)
                .BindAsync(_ => UpdateEntity(amenity, name, cancellationToken)),
            () => new AmenityNotFoundException(amenityId));
    }

    private async Task<Either<AmenityException, Unit>> CheckNameIsFree(
        Amenity amenity,
        string name,
        CancellationToken cancellationToken)
    {
        var existing = await amenityRepository.GetByName(name, cancellationToken);

        return existing.Match<Either<AmenityException, Unit>>(
            other => other.Id == amenity.Id
                ? Unit.Default
                : new AmenityAlreadyExistsException(other.Id, name),
            () => Unit.Default);
    }

    private async Task<Either<AmenityException, Amenity>> UpdateEntity(
        Amenity amenity,
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            amenity.UpdateName(name);

            return await amenityRepository.Update(amenity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AmenityUnhandledException(amenity.Id, exception);
        }
    }
}
