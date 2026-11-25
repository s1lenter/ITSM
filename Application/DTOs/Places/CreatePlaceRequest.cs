using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Places;

public sealed class CreatePlaceRequest
{
    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;
}
