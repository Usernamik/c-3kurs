using Application.Common.Interfaces.Queries;
using Domain.Amenities;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AmenityQueries(ApplicationDbContext context) : IAmenityQueries
{
    public async Task<IReadOnlyList<Amenity>> GetAll(CancellationToken cancellationToken) =>
        await context.Amenities
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public async Task<Option<Amenity>> GetById(AmenityId id, CancellationToken cancellationToken)
    {
        var entity = await context.Amenities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<Amenity>.None;
    }
}
