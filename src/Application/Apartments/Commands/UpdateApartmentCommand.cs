using Application.Apartments.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using Domain.Apartments;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Apartments.Commands;

public record UpdateApartmentCommand : IRequest<Either<ApartmentException, Apartment>>
{
    public required Guid ApartmentId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> AmenityIds { get; init; }
    public ApartmentAttributes? Attributes { get; init; }
}

public class UpdateApartmentCommandHandler(
    IApartmentRepository apartmentRepository,
    IAmenityRepository amenityRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateApartmentCommand, Either<ApartmentException, Apartment>>
{
    public async Task<Either<ApartmentException, Apartment>> Handle(
        UpdateApartmentCommand request,
        CancellationToken cancellationToken)
    {
        var apartmentId = new ApartmentId(request.ApartmentId);
        var amenityIds = request.AmenityIds.Select(id => new AmenityId(id)).ToList();

        return await unitOfWork.ExecuteInTransactionAsync<ApartmentException, Apartment>(
            async token =>
            {
                var missingAmenityIds = await FindMissingAmenityIds(amenityIds, token);

                if (missingAmenityIds.Count > 0)
                {
                    return new ApartmentGroupsNotFoundException(apartmentId, missingAmenityIds);
                }

                return await apartmentRepository.GetById(apartmentId, token).MatchAsync(
                    apartment => CheckTitleIsFree(apartment, request.Title.Trim(), token)
                        .BindAsync(_ => UpdateEntity(apartment, request, amenityIds, token)),
                    () => new ApartmentNotFoundException(apartmentId));
            },
            cancellationToken);
    }

    private async Task<IReadOnlyList<AmenityId>> FindMissingAmenityIds(
        IReadOnlyList<AmenityId> amenityIds,
        CancellationToken cancellationToken)
    {
        var existingIds = await amenityRepository.GetExistingIds(amenityIds, cancellationToken);

        return amenityIds.Distinct().Except(existingIds).ToList();
    }

    private async Task<Either<ApartmentException, Unit>> CheckTitleIsFree(
        Apartment apartment,
        string title,
        CancellationToken cancellationToken)
    {
        var existing = await apartmentRepository.GetByTitle(title, cancellationToken);

        return existing.Match<Either<ApartmentException, Unit>>(
            other => other.Id == apartment.Id
                ? Unit.Default
                : new ApartmentAlreadyExistsException(other.Id, title),
            () => Unit.Default);
    }

    private async Task<Either<ApartmentException, Apartment>> UpdateEntity(
        Apartment apartment,
        UpdateApartmentCommand request,
        IReadOnlyList<AmenityId> amenityIds,
        CancellationToken cancellationToken)
    {
        try
        {
            apartment.UpdateDetails(
                request.Title.Trim(),
                request.Description,
                request.Attributes ?? ApartmentAttributes.Empty());
            apartment.SyncAmenities(amenityIds);

            return await apartmentRepository.Update(apartment, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ApartmentUnhandledException(apartment.Id, exception);
        }
    }
}
