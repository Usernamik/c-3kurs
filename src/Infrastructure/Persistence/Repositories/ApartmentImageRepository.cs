using Application.Common.Interfaces.Repositories;
using Domain.Apartments;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ApartmentImageRepository(ApplicationDbContext context) : IApartmentImageRepository
{
    public async Task<Option<ApartmentImage>> GetById(
        ApartmentImageId id,
        CancellationToken cancellationToken)
    {
        var entity = await context.ApartmentImages
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is not null ? entity : Option<ApartmentImage>.None;
    }

    public async Task<ApartmentImage> Delete(
        ApartmentImage image,
        CancellationToken cancellationToken)
    {
        context.ApartmentImages.Remove(image);
        await context.SaveChangesAsync(cancellationToken);

        return image;
    }
}
