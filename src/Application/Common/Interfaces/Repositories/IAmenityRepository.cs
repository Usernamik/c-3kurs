using Domain.Amenities;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IAmenityRepository
{
    Task<Option<Amenity>> GetById(AmenityId id, CancellationToken cancellationToken);
    Task<Option<Amenity>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<AmenityId>> GetExistingIds(
        IReadOnlyCollection<AmenityId> ids,
        CancellationToken cancellationToken);
    Task<bool> IsInUse(AmenityId id, CancellationToken cancellationToken);
    Task<Amenity> Add(Amenity amenity, CancellationToken cancellationToken);
    Task<Amenity> Update(Amenity amenity, CancellationToken cancellationToken);
    Task<Amenity> Delete(Amenity amenity, CancellationToken cancellationToken);
}
