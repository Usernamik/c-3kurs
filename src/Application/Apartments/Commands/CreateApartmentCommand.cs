using Application.Apartments.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using Domain.Apartments;
using LanguageExt;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Apartments.Commands;

public record CreateApartmentCommand : IRequest<Either<ApartmentException, Apartment>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> AmenityIds { get; init; }
    public ApartmentAttributes? Attributes { get; init; }
}

public class CreateApartmentCommandHandler(
    IApartmentRepository apartmentRepository,
    IAmenityRepository amenityRepository,
    IEmailSendingService emailSendingService,
    ILogger<CreateApartmentCommandHandler> logger)
    : IRequestHandler<CreateApartmentCommand, Either<ApartmentException, Apartment>>
{
    public async Task<Either<ApartmentException, Apartment>> Handle(
        CreateApartmentCommand request,
        CancellationToken cancellationToken)
    {
        var amenityIds = request.AmenityIds.Select(id => new AmenityId(id)).ToList();
        var missingAmenityIds = await FindMissingAmenityIds(amenityIds, cancellationToken);

        if (missingAmenityIds.Count > 0)
        {
            return new ApartmentGroupsNotFoundException(ApartmentId.Empty(), missingAmenityIds);
        }

        var title = request.Title.Trim();

        return await apartmentRepository.GetByTitle(title, cancellationToken).MatchAsync(
            existing => new ApartmentAlreadyExistsException(existing.Id, title),
            () => CreateEntity(title, request, amenityIds, cancellationToken));
    }

    private async Task<IReadOnlyList<AmenityId>> FindMissingAmenityIds(
        IReadOnlyList<AmenityId> amenityIds,
        CancellationToken cancellationToken)
    {
        var existingIds = await amenityRepository.GetExistingIds(amenityIds, cancellationToken);

        return amenityIds.Distinct().Except(existingIds).ToList();
    }

    private async Task<Either<ApartmentException, Apartment>> CreateEntity(
        string title,
        CreateApartmentCommand request,
        IReadOnlyList<AmenityId> amenityIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var apartment = Apartment.New(
                ApartmentId.New(),
                title,
                request.Description,
                request.Attributes ?? ApartmentAttributes.Empty(),
                amenityIds);

            var created = await apartmentRepository.Add(apartment, cancellationToken);
            await NotifyApartmentCreated(created, cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new ApartmentUnhandledException(ApartmentId.Empty(), exception);
        }
    }

    private async Task NotifyApartmentCreated(Apartment apartment, CancellationToken cancellationToken)
    {
        try
        {
            await emailSendingService.SendApartmentCreatedAsync(apartment, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Failed to send a notification about the created apartment {ApartmentId}.",
                apartment.Id.Value);
        }
    }
}
