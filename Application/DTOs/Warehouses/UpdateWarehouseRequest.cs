using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Warehouses;

public sealed class UpdateWarehouseRequest
{
    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;
}
