using Application.Common.Results;
using Application.DTOs.Places;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.Places;

public sealed class PlaceService : IPlaceService
{
    private readonly IPlaceRepository _repository;
    public PlaceService(IPlaceRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<PlaceResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var places = await _repository.GetAllAsync(cancellationToken);
        return places.Select(Map).ToArray();
    }

    public async Task<Result<PlaceResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var place = await _repository.GetByIdAsync(id, cancellationToken);
        if (place is null)
        {
            return Result<PlaceResponse>.Failure(Error.NotFound);
        }
        return Result<PlaceResponse>.Success(Map(place));
    }

    public async Task<PlaceResponse> CreateAsync(CreatePlaceRequest request, CancellationToken cancellationToken)
    {
        var place = new Place { Name = request.Name };
        await _repository.AddAsync(place, cancellationToken);
        return Map(place);
    }

    public async Task<Result<PlaceResponse>> UpdateAsync(Guid id, UpdatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var place = await _repository.GetByIdAsync(id, cancellationToken);
        if (place is null)
        {
            return Result<PlaceResponse>.Failure(Error.NotFound);
        }
        place.Name = request.Name;
        await _repository.UpdateAsync(place, cancellationToken);
        return Result<PlaceResponse>.Success(Map(place));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var place = await _repository.GetByIdAsync(id, cancellationToken);
        if (place is null)
        {
            return Result.Failure(Error.NotFound);
        }
        await _repository.DeleteAsync(place, cancellationToken);
        return Result.Success();
    }

    private static PlaceResponse Map(Place place) => new() { Id = place.Id, Name = place.Name };
}
