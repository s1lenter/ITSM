using Application.Common.Results;
using Application.DTOs.Stages;

namespace Application.Features.Stages;

public interface IStageService
{
    Task<IReadOnlyList<StageResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<StageResponse>> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<StageResponse> CreateAsync(CreateStageRequest request, CancellationToken cancellationToken);
    Task<Result<StageResponse>> UpdateAsync(long id, UpdateStageRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(long id, CancellationToken cancellationToken);
}
