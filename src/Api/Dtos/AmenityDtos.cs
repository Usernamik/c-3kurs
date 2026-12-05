using Domain.Amenities;

namespace Api.Dtos;

public record AmenityDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static AmenityDto FromDomainModel(Amenity amenity)
        => new(amenity.Id.Value, amenity.Name, amenity.CreatedAt);
}

public record CreateAmenityDto(string Name);

public record UpdateAmenityDto(string Name);
