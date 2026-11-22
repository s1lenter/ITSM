using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IStageRepository
{
    Task<IReadOnlyList<Stage>> GetAllAsync(CancellationToken cancellationToken);
    Task<Stage?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task AddAsync(Stage stage, CancellationToken cancellationToken);
    Task UpdateAsync(Stage stage, CancellationToken cancellationToken);
    Task DeleteAsync(Stage stage, CancellationToken cancellationToken);
}
