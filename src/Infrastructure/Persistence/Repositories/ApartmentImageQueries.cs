using Application.Common.Interfaces.Queries;
using Domain.Apartments;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ApartmentImageQueries(ApplicationDbContext context) : IApartmentImageQueries
{
    public async Task<IReadOnlyList<ApartmentImage>> GetByApartmentId(
        ApartmentId id,
        CancellationToken cancellationToken) =>
        await context.ApartmentImages
            .AsNoTracking()
            .Where(x => x.ApartmentId == id)
            .OrderBy(x => x.OriginalName)
            .ToListAsync(cancellationToken);

    public async Task<Option<ApartmentImage>> GetById(
        ApartmentImageId id,
        CancellationToken cancellationToken)
    {
        var entity = await context.ApartmentImages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<ApartmentImage>.None;
    }
}
