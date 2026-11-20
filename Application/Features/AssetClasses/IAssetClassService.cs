using Application.Common.Results;
using Application.DTOs.AssetClasses;

namespace Application.Features.AssetClasses;

public interface IAssetClassService
{
    Task<IReadOnlyList<AssetClassResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<AssetClassResponse>> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<AssetClassResponse> CreateAsync(CreateAssetClassRequest request, CancellationToken cancellationToken);
    Task<Result<AssetClassResponse>> UpdateAsync(long id, UpdateAssetClassRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(long id, CancellationToken cancellationToken);
}
