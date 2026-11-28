using Application.Amenities.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using MediatR;

namespace Application.Amenities.Commands;

public record CreateAmenityCommand : IRequest<Either<AmenityException, Amenity>>
{
    public required string Name { get; init; }
}

public class CreateAmenityCommandHandler(IAmenityRepository amenityRepository)
    : IRequestHandler<CreateAmenityCommand, Either<AmenityException, Amenity>>
{
    public async Task<Either<AmenityException, Amenity>> Handle(
        CreateAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        return await amenityRepository.GetByName(name, cancellationToken).MatchAsync(
            amenity => new AmenityAlreadyExistsException(amenity.Id, amenity.Name),
            () => CreateEntity(name, cancellationToken));
    }

    private async Task<Either<AmenityException, Amenity>> CreateEntity(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var amenity = Amenity.New(AmenityId.New(), name);

            return await amenityRepository.Add(amenity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new AmenityUnhandledException(AmenityId.Empty(), exception);
        }
    }
}
