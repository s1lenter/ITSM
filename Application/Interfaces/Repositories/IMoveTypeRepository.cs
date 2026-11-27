using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMoveTypeRepository
{
    Task<IReadOnlyList<MoveType>> GetAllAsync(CancellationToken cancellationToken);
    Task<MoveType?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(MoveType moveType, CancellationToken cancellationToken);
    Task UpdateAsync(MoveType moveType, CancellationToken cancellationToken);
    Task DeleteAsync(MoveType moveType, CancellationToken cancellationToken);
}
