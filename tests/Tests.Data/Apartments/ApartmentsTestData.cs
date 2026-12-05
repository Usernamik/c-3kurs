using Domain.Amenities;
using Domain.Apartments;

namespace Tests.Data.Apartments;

public static class ApartmentsTestData
{
    public static Apartment FirstTestApartment(AmenityId amenityId) => Apartment.New(
        ApartmentId.New(),
        "Two-room apartment on Khreshchatyk",
        "Bright two-room apartment in the city centre with a renovated kitchen.",
        ApartmentAttributes.New(5, 9, 2015, "Khreshchatyk 22", 68.5m, 2, 145000m),
        [amenityId]);

    public static Apartment SecondTestApartment(AmenityId amenityId) => Apartment.New(
        ApartmentId.New(),
        "Three-room apartment near the park",
        "Spacious three-room apartment with a park view and a large balcony.",
        ApartmentAttributes.New(3, 16, 2008, "Parkova 8", 104m, 3, 210000m),
        [amenityId]);

    public static Apartment ThirdTestApartment(AmenityId amenityId) => Apartment.New(
        ApartmentId.New(),
        "Studio apartment in a new building",
        "Compact studio apartment in a freshly built residential complex.",
        ApartmentAttributes.New(12, 24, 2023, "Nova 15", 38m, 1, 92000m),
        [amenityId]);
}
