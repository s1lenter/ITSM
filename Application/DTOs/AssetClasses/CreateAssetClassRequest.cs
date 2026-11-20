using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AssetClasses;

public sealed class CreateAssetClassRequest
{
    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;
}
