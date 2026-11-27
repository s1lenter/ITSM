namespace Application.DTOs.EventTypes;

public sealed class EventTypeResponse
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
