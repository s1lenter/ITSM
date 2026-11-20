using Application.Common.Results;
using Application.DTOs.AssetClasses;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.AssetClasses;

public sealed class AssetClassService : IAssetClassService
{
    private readonly IAssetClassRepository _repository;

    public AssetClassService(IAssetClassRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<AssetClassResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return items.Select(Map).ToArray();
    }

    public async Task<Result<AssetClassResponse>> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        return item is null
            ? Result<AssetClassResponse>.Failure(Error.NotFound)
            : Result<AssetClassResponse>.Success(Map(item));
    }

    public async Task<AssetClassResponse> CreateAsync(CreateAssetClassRequest request, CancellationToken cancellationToken)
    {
        var item = new AssetClass { Name = request.Name };
        await _repository.AddAsync(item, cancellationToken);
        return Map(item);
    }

    public async Task<Result<AssetClassResponse>> UpdateAsync(long id, UpdateAssetClassRequest request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return Result<AssetClassResponse>.Failure(Error.NotFound);

        item.Name = request.Name;
        await _repository.UpdateAsync(item, cancellationToken);
        return Result<AssetClassResponse>.Success(Map(item));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return Result.Failure(Error.NotFound);

        await _repository.DeleteAsync(item, cancellationToken);
        return Result.Success();
    }

    private static AssetClassResponse Map(AssetClass item) => new() { Id = item.Id, Name = item.Name };
}
