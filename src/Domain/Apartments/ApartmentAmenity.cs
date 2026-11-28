using Domain.Amenities;

namespace Domain.Apartments;

public class ApartmentAmenity
{
    public ApartmentId ApartmentId { get; private set; } = null!;
    public AmenityId AmenityId { get; private set; } = null!;
    public Apartment Apartment { get; private set; } = null!;
    public Amenity Amenity { get; private set; } = null!;

    private ApartmentAmenity()
    {
    }

    private ApartmentAmenity(ApartmentId apartmentId, AmenityId amenityId)
        => (ApartmentId, AmenityId) = (apartmentId, amenityId);

    internal static ApartmentAmenity New(ApartmentId apartmentId, AmenityId amenityId)
        => new(apartmentId, amenityId);
}
