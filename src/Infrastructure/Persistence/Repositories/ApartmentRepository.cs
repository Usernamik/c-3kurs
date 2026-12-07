using Application.Common.Interfaces.Repositories;
using Domain.Apartments;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ApartmentRepository(ApplicationDbContext context) : IApartmentRepository
{
    public async Task<Option<Apartment>> GetById(ApartmentId id, CancellationToken cancellationToken)
    {
        var entity = await IncludeAmenities(context.Apartments)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<Apartment>.None;
    }

    public async Task<Option<Apartment>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Apartments
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity is not null ? entity : Option<Apartment>.None;
    }

    public async Task<Apartment> Add(Apartment apartment, CancellationToken cancellationToken)
    {
        await context.Apartments.AddAsync(apartment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        await LoadAmenitiesAsync(apartment, cancellationToken);

        return apartment;
    }

    public async Task<Apartment> Update(Apartment apartment, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        await LoadAmenitiesAsync(apartment, cancellationToken);

        return apartment;
    }

    public async Task Delete(Apartment apartment, CancellationToken cancellationToken)
    {
        context.Apartments.Remove(apartment);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Apartment> IncludeAmenities(IQueryable<Apartment> query) =>
        query
            .Include(x => x.Amenities)
            .ThenInclude(link => link.Amenity);

    private async Task LoadAmenitiesAsync(Apartment apartment, CancellationToken cancellationToken) =>
        await context.Entry(apartment)
            .Collection(x => x.Amenities)
            .Query()
            .Include(link => link.Amenity)
            .LoadAsync(cancellationToken);
}
