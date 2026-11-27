using Application.Common.Results;
using Application.DTOs.EventTypes;

namespace Application.Features.EventTypes;

public interface IEventTypeService
{
    Task<IReadOnlyList<EventTypeResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Result<EventTypeResponse>> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<EventTypeResponse> CreateAsync(CreateEventTypeRequest request, CancellationToken cancellationToken);
    Task<Result<EventTypeResponse>> UpdateAsync(long id, UpdateEventTypeRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(long id, CancellationToken cancellationToken);
}
