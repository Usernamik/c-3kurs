namespace Domain.Apartments;

public class ApartmentImage
{
    public ApartmentImageId Id { get; }
    public string OriginalName { get; private set; }
    public ApartmentId ApartmentId { get; private set; }

    private ApartmentImage(ApartmentImageId id, string originalName, ApartmentId apartmentId)
        => (Id, OriginalName, ApartmentId) = (id, originalName, apartmentId);

    public static ApartmentImage New(ApartmentImageId id, string originalName, ApartmentId apartmentId)
        => new(id, originalName, apartmentId);
}
