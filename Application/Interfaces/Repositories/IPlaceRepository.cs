using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPlaceRepository
{
    Task<IReadOnlyList<Place>> GetAllAsync(CancellationToken cancellationToken);
    Task<Place?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Place place, CancellationToken cancellationToken);
    Task UpdateAsync(Place place, CancellationToken cancellationToken);
    Task DeleteAsync(Place place, CancellationToken cancellationToken);
}
