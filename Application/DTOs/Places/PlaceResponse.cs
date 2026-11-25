namespace Application.DTOs.Places;

public sealed class PlaceResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
