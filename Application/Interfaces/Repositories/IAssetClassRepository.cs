using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IAssetClassRepository
{
    Task<IReadOnlyList<AssetClass>> GetAllAsync(CancellationToken cancellationToken);
    Task<AssetClass?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task AddAsync(AssetClass assetClass, CancellationToken cancellationToken);
    Task UpdateAsync(AssetClass assetClass, CancellationToken cancellationToken);
    Task DeleteAsync(AssetClass assetClass, CancellationToken cancellationToken);
}
