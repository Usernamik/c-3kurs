namespace Domain.Apartments;

public record ApartmentImageId(Guid Value)
{
    public static ApartmentImageId Empty() => new(Guid.Empty);
    public static ApartmentImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
