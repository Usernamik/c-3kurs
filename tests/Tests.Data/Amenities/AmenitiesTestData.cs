using Domain.Amenities;

namespace Tests.Data.Amenities;

public static class AmenitiesTestData
{
    public static Amenity FirstTestAmenity() => Amenity.New(AmenityId.New(), "Balcony");

    public static Amenity SecondTestAmenity() => Amenity.New(AmenityId.New(), "Parking");

    public static Amenity ThirdTestAmenity() => Amenity.New(AmenityId.New(), "Elevator");
}
