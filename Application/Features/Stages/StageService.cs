using Application.Common.Results;
using Application.DTOs.Stages;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Stages;

public sealed class StageService : IStageService
{
    private readonly IStageRepository _repository;

    public StageService(IStageRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<StageResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var stages = await _repository.GetAllAsync(cancellationToken);
        return stages.Select(Map).ToArray();
    }

    public async Task<Result<StageResponse>> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var stage = await _repository.GetByIdAsync(id, cancellationToken);
        return stage is null
            ? Result<StageResponse>.Failure(Error.NotFound)
            : Result<StageResponse>.Success(Map(stage));
    }

    public async Task<StageResponse> CreateAsync(CreateStageRequest request, CancellationToken cancellationToken)
    {
        var stage = new Stage { Name = request.Name };
        await _repository.AddAsync(stage, cancellationToken);
        return Map(stage);
    }

    public async Task<Result<StageResponse>> UpdateAsync(long id, UpdateStageRequest request, CancellationToken cancellationToken)
    {
        var stage = await _repository.GetByIdAsync(id, cancellationToken);
        if (stage is null)
            return Result<StageResponse>.Failure(Error.NotFound);

        stage.Name = request.Name;
        await _repository.UpdateAsync(stage, cancellationToken);
        return Result<StageResponse>.Success(Map(stage));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var stage = await _repository.GetByIdAsync(id, cancellationToken);
        if (stage is null)
            return Result.Failure(Error.NotFound);

        await _repository.DeleteAsync(stage, cancellationToken);
        return Result.Success();
    }

    private static StageResponse Map(Stage stage) => new() { Id = stage.Id, Name = stage.Name };
}
