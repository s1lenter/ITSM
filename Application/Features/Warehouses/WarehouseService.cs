using Application.Common.Results;
using Application.DTOs.Warehouses;
using Application.Interfaces.Repositories;
using Domain.Entities;
namespace Application.Features.Warehouses;
public sealed class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _repository;
    public WarehouseService(IWarehouseRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<WarehouseResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var warehouses = await _repository.GetAllAsync(cancellationToken);
        return warehouses.Select(Map).ToArray();
    }

    public async Task<Result<WarehouseResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(id, cancellationToken);
        if (warehouse is null)
        {
            return Result<WarehouseResponse>.Failure(Error.NotFound);
        }
        return Result<WarehouseResponse>.Success(Map(warehouse));
    }

    public async Task<WarehouseResponse> CreateAsync(CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse { Name = request.Name };
        await _repository.AddAsync(warehouse, cancellationToken);
        return Map(warehouse);
    }

    public async Task<Result<WarehouseResponse>> UpdateAsync(Guid id, UpdateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(id, cancellationToken);
        if (warehouse is null)
        {
            return Result<WarehouseResponse>.Failure(Error.NotFound);
        }
        warehouse.Name = request.Name;
        await _repository.UpdateAsync(warehouse, cancellationToken);
        return Result<WarehouseResponse>.Success(Map(warehouse));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetByIdAsync(id, cancellationToken);
        if (warehouse is null)
        {
            return Result.Failure(Error.NotFound);
        }
        await _repository.DeleteAsync(warehouse, cancellationToken);
        return Result.Success();
    }

    private static WarehouseResponse Map(Warehouse warehouse) => new() { Id = warehouse.Id, Name = warehouse.Name };
}
