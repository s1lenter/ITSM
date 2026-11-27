using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEventTypeRepository
{
    Task<IReadOnlyList<EventType>> GetAllAsync(CancellationToken cancellationToken);
    Task<EventType?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task AddAsync(EventType eventType, CancellationToken cancellationToken);
    Task UpdateAsync(EventType eventType, CancellationToken cancellationToken);
    Task DeleteAsync(EventType eventType, CancellationToken cancellationToken);
}
