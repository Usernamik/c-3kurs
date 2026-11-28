using Application.Common.Interfaces.Queries;
using Domain.Apartments;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ApartmentQueries(ApplicationDbContext context) : IApartmentQueries
{
    public async Task<IReadOnlyList<Apartment>> GetAll(CancellationToken cancellationToken) =>
        await context.Apartments
            .AsNoTracking()
            .Include(x => x.Amenities)
            .ThenInclude(link => link.Amenity)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Option<Apartment>> GetById(ApartmentId id, CancellationToken cancellationToken)
    {
        var entity = await context.Apartments
            .AsNoTracking()
            .Include(x => x.Amenities)
            .ThenInclude(link => link.Amenity)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<Apartment>.None;
    }
}
