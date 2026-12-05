namespace Domain.Apartments;

public class ApartmentAttributes
{
    public string? Address { get; init; }
    public decimal? Area { get; init; }
    public int? Rooms { get; init; }
    public decimal? Price { get; init; }
    public int? Floor { get; init; }
    public int? TotalFloors { get; init; }
    public int? YearBuilt { get; init; }

    public static ApartmentAttributes Empty() => new();

    public static ApartmentAttributes New(
        int? floor = null,
        int? totalFloors = null,
        int? yearBuilt = null,
        string? address = null,
        decimal? area = null,
        int? rooms = null,
        decimal? price = null) => new()
    {
        Floor = floor,
        TotalFloors = totalFloors,
        YearBuilt = yearBuilt,
        Address = address,
        Area = area,
        Rooms = rooms,
        Price = price
    };
}
