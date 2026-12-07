using Domain.Apartments;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IApartmentImageQueries
{
    Task<IReadOnlyList<ApartmentImage>> GetByApartmentId(
        ApartmentId id,
        CancellationToken cancellationToken);

    Task<Option<ApartmentImage>> GetById(ApartmentImageId id, CancellationToken cancellationToken);
}
