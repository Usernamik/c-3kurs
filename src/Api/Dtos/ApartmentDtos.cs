using Domain.Apartments;

namespace Api.Dtos;

public record ApartmentAmenityDto(Guid Id, string Name)
{
    public static ApartmentAmenityDto FromDomainModel(ApartmentAmenity link)
        => new(link.AmenityId.Value, link.Amenity is null ? string.Empty : link.Amenity.Name);
}

public record ApartmentAttributesDto(
    int? Floor = null,
    int? TotalFloors = null,
    int? YearBuilt = null,
    string? Address = null,
    decimal? Area = null,
    int? Rooms = null,
    decimal? Price = null)
{
    public static ApartmentAttributesDto FromDomainModel(ApartmentAttributes attributes)
        => new(
            attributes.Floor,
            attributes.TotalFloors,
            attributes.YearBuilt,
            attributes.Address,
            attributes.Area,
            attributes.Rooms,
            attributes.Price);

    public ApartmentAttributes ToDomainModel()
        => ApartmentAttributes.New(
            floor: Floor,
            totalFloors: TotalFloors,
            yearBuilt: YearBuilt,
            address: Address,
            area: Area,
            rooms: Rooms,
            price: Price);
}

public record ApartmentImageDto(Guid Id, string OriginalName)
{
    public static ApartmentImageDto FromDomainModel(ApartmentImage image)
        => new(image.Id.Value, image.OriginalName);
}

public record ApartmentDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    ApartmentAttributesDto Attributes,
    IReadOnlyList<ApartmentAmenityDto> Amenities)
{
    public static ApartmentDto FromDomainModel(Apartment apartment)
        => new(
            apartment.Id.Value,
            apartment.Title,
            apartment.Description,
            apartment.CreatedAt,
            apartment.UpdatedAt,
            ApartmentAttributesDto.FromDomainModel(apartment.Attributes),
            apartment.Amenities.Select(ApartmentAmenityDto.FromDomainModel).ToList());
}

public record CreateApartmentDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> AmenityIds,
    ApartmentAttributesDto? Attributes = null);

public record UpdateApartmentDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> AmenityIds,
    ApartmentAttributesDto? Attributes = null);
