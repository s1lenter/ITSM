using Application.Common.Results;
using Application.DTOs.Warehouses;
namespace Application.Features.Warehouses;
public interface IWarehouseService
{
    Task<IReadOnlyList<WarehouseResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<WarehouseResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<WarehouseResponse> CreateAsync(CreateWarehouseRequest request, CancellationToken cancellationToken);
    Task<Result<WarehouseResponse>> UpdateAsync(Guid id, UpdateWarehouseRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
