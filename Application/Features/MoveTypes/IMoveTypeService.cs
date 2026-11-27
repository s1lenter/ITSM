using Application.Common.Results;
using Application.DTOs.MoveTypes;

namespace Application.Features.MoveTypes;

public interface IMoveTypeService
{
    Task<IReadOnlyList<MoveTypeResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<MoveTypeResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<MoveTypeResponse> CreateAsync(CreateMoveTypeRequest request, CancellationToken cancellationToken);
    Task<Result<MoveTypeResponse>> UpdateAsync(Guid id, UpdateMoveTypeRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
