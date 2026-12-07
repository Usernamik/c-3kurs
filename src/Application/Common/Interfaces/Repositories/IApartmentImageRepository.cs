using Domain.Apartments;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IApartmentImageRepository
{
    Task<Option<ApartmentImage>> GetById(ApartmentImageId id, CancellationToken cancellationToken);
    Task<ApartmentImage> Delete(ApartmentImage image, CancellationToken cancellationToken);
}
