using Application.Common.Results;
using Application.DTOs.EventTypes;
using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Application.Features.EventTypes;

public sealed class EventTypeService : IEventTypeService
{
    private readonly IEventTypeRepository _repository;

    public EventTypeService(IEventTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EventTypeResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var eventTypes = await _repository.GetAllAsync(cancellationToken);
        return eventTypes.Select(Map).ToArray();
    }

    public async Task<Result<EventTypeResponse>> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var eventType = await _repository.GetByIdAsync(id, cancellationToken);
        if (eventType is null)
        {
            return Result<EventTypeResponse>.Failure(Error.NotFound);
        }

        return Result<EventTypeResponse>.Success(Map(eventType));
    }

    public async Task<EventTypeResponse> CreateAsync(CreateEventTypeRequest request, CancellationToken cancellationToken)
    {
        var eventType = new EventType { Name = request.Name };
        await _repository.AddAsync(eventType, cancellationToken);
        return Map(eventType);
    }

    public async Task<Result<EventTypeResponse>> UpdateAsync(long id, UpdateEventTypeRequest request, CancellationToken cancellationToken)
    {
        var eventType = await _repository.GetByIdAsync(id, cancellationToken);
        if (eventType is null)
        {
            return Result<EventTypeResponse>.Failure(Error.NotFound);
        }

        eventType.Name = request.Name;
        await _repository.UpdateAsync(eventType, cancellationToken);
        return Result<EventTypeResponse>.Success(Map(eventType));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var eventType = await _repository.GetByIdAsync(id, cancellationToken);
        if (eventType is null)
        {
            return Result.Failure(Error.NotFound);
        }

        await _repository.DeleteAsync(eventType, cancellationToken);
        return Result.Success();
    }

    private static EventTypeResponse Map(EventType eventType)
    {
        return new EventTypeResponse { Id = eventType.Id, Name = eventType.Name };
    }
}
