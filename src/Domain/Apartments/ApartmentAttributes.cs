namespace Domain.Apartments;

public class ApartmentAttributes
{
    public int? Floor { get; init; }
    public int? TotalFloors { get; init; }
    public int? YearBuilt { get; init; }

    public static ApartmentAttributes Empty() => new();

    public static ApartmentAttributes New(int? floor, int? totalFloors, int? yearBuilt) => new()
    {
        Floor = floor,
        TotalFloors = totalFloors,
        YearBuilt = yearBuilt
    };
}
