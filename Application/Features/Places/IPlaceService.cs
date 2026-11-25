using Application.Common.Results;
using Application.DTOs.Places;

namespace Application.Features.Places;

public interface IPlaceService
{
    Task<IReadOnlyList<PlaceResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<PlaceResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<PlaceResponse> CreateAsync(CreatePlaceRequest request, CancellationToken cancellationToken);
    Task<Result<PlaceResponse>> UpdateAsync(Guid id, UpdatePlaceRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
