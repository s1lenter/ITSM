using Application.Common.Results;
using Application.DTOs.MoveTypes;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.MoveTypes;

public sealed class MoveTypeService : IMoveTypeService
{
    private readonly IMoveTypeRepository _repository;

    public MoveTypeService(IMoveTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<MoveTypeResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var moveTypes = await _repository.GetAllAsync(cancellationToken);
        return moveTypes.Select(Map).ToArray();
    }

    public async Task<Result<MoveTypeResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var moveType = await _repository.GetByIdAsync(id, cancellationToken);
        if (moveType is null)
        {
            return Result<MoveTypeResponse>.Failure(Error.NotFound);
        }

        return Result<MoveTypeResponse>.Success(Map(moveType));
    }

    public async Task<MoveTypeResponse> CreateAsync(CreateMoveTypeRequest request, CancellationToken cancellationToken)
    {
        var moveType = new MoveType { Name = request.Name };
        await _repository.AddAsync(moveType, cancellationToken);
        return Map(moveType);
    }

    public async Task<Result<MoveTypeResponse>> UpdateAsync(Guid id, UpdateMoveTypeRequest request, CancellationToken cancellationToken)
    {
        var moveType = await _repository.GetByIdAsync(id, cancellationToken);
        if (moveType is null)
        {
            return Result<MoveTypeResponse>.Failure(Error.NotFound);
        }

        moveType.Name = request.Name;
        await _repository.UpdateAsync(moveType, cancellationToken);
        return Result<MoveTypeResponse>.Success(Map(moveType));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var moveType = await _repository.GetByIdAsync(id, cancellationToken);
        if (moveType is null)
        {
            return Result.Failure(Error.NotFound);
        }

        await _repository.DeleteAsync(moveType, cancellationToken);
        return Result.Success();
    }

    private static MoveTypeResponse Map(MoveType moveType)
    {
        return new MoveTypeResponse { Id = moveType.Id, Name = moveType.Name };
    }
}
