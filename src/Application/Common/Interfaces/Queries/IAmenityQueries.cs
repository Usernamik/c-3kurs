using Domain.Amenities;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IAmenityQueries
{
    Task<Option<Amenity>> GetById(AmenityId id, CancellationToken cancellationToken);
}
