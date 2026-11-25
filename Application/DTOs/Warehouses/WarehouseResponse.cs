namespace Application.DTOs.Warehouses;

public sealed class WarehouseResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
