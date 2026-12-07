using Domain.Amenities;
using Domain.Apartments;

namespace Application.Apartments.Exceptions;

public abstract class ApartmentException(ApartmentId apartmentId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public ApartmentId ApartmentId { get; } = apartmentId;
}

public class ApartmentAlreadyExistsException(ApartmentId apartmentId, string title)
    : ApartmentException(apartmentId, $"Apartment with title '{title}' already exists under id {apartmentId}");

public class ApartmentNotFoundException(ApartmentId apartmentId)
    : ApartmentException(apartmentId, $"Apartment not found under id {apartmentId}");

public class ApartmentImageNotFoundException(ApartmentImageId imageId)
    : ApartmentException(ApartmentId.Empty(), $"Image not found under id {imageId}");

public class ApartmentGroupsNotFoundException(ApartmentId apartmentId, IReadOnlyCollection<AmenityId> missingAmenityIds)
    : ApartmentException(
        apartmentId,
        $"Amenities not found: {string.Join(", ", missingAmenityIds.Select(amenityId => amenityId.Value))}")
{
    public IReadOnlyCollection<AmenityId> MissingAmenityIds { get; } = missingAmenityIds;
}

public class ApartmentUnhandledException(ApartmentId apartmentId, Exception? innerException = null)
    : ApartmentException(apartmentId, $"Unhandled exception under id {apartmentId}", innerException);
