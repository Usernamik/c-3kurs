namespace Domain.Amenities;

public class Amenity
{
    public AmenityId Id { get; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }

    private Amenity(AmenityId id, string name, DateTime createdAt)
        => (Id, Name, CreatedAt) = (id, name, createdAt);

    public static Amenity New(AmenityId id, string name) => new(id, name, DateTime.UtcNow);

    public void UpdateName(string name) => Name = name;
}
