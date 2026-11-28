using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AmenityRepository(ApplicationDbContext context) : IAmenityRepository
{
    public async Task<Option<Amenity>> GetById(AmenityId id, CancellationToken cancellationToken)
    {
        var entity = await context.Amenities
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<Amenity>.None;
    }

    public async Task<Option<Amenity>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Amenities
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity is not null ? entity : Option<Amenity>.None;
    }

    public async Task<IReadOnlyList<AmenityId>> GetExistingIds(
        IReadOnlyCollection<AmenityId> ids,
        CancellationToken cancellationToken)
    {
        var existingIds = new List<AmenityId>();

        foreach (var id in ids.Distinct())
        {
            var exists = await context.Amenities
                .AsNoTracking()
                .AnyAsync(x => x.Id == id, cancellationToken);

            if (exists)
            {
                existingIds.Add(id);
            }
        }

        return existingIds;
    }

    public async Task<Amenity> Add(Amenity amenity, CancellationToken cancellationToken)
    {
        await context.Amenities.AddAsync(amenity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return amenity;
    }
}
