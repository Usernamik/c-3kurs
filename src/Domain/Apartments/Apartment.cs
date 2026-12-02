using Domain.Amenities;

namespace Domain.Apartments;

public class Apartment
{
    private readonly List<ApartmentAmenity> _amenities = [];
    private readonly List<ApartmentImage> _images = [];

    public ApartmentId Id { get; } = ApartmentId.Empty();
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public ApartmentAttributes Attributes { get; private set; }
    public IReadOnlyCollection<ApartmentAmenity> Amenities => _amenities.AsReadOnly();
    public IReadOnlyCollection<ApartmentImage> Images => _images.AsReadOnly();

    private Apartment()
    {
        Title = string.Empty;
        Description = string.Empty;
        Attributes = ApartmentAttributes.Empty();
    }

    private Apartment(
        ApartmentId id,
        string title,
        string description,
        DateTime createdAt,
        DateTime? updatedAt,
        ApartmentAttributes attributes)
        => (Id, Title, Description, CreatedAt, UpdatedAt, Attributes) =
            (id, title, description, createdAt, updatedAt, attributes);

    public static Apartment New(
        ApartmentId id,
        string title,
        string description,
        ApartmentAttributes attributes,
        IEnumerable<AmenityId> amenityIds)
    {
        var apartment = new Apartment(id, title, description, DateTime.UtcNow, null, attributes);
        apartment.SyncAmenities(amenityIds);

        return apartment;
    }

    public ApartmentImage AddImage(ApartmentImageId id, string originalName)
    {
        var image = ApartmentImage.New(id, originalName, Id);
        _images.Add(image);

        return image;
    }

    public void UpdateDetails(string title, string description, ApartmentAttributes attributes)
    {
        Title = title;
        Description = description;
        Attributes = attributes;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SyncAmenities(IEnumerable<AmenityId> amenityIds)
    {
        var targetIds = amenityIds.Distinct().ToList();

        _amenities.RemoveAll(link => !targetIds.Contains(link.AmenityId));

        foreach (var amenityId in targetIds.Where(id => _amenities.All(link => link.AmenityId != id)))
        {
            _amenities.Add(ApartmentAmenity.New(Id, amenityId));
        }
    }
}
