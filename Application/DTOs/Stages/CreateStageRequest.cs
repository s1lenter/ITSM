using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Stages;

public sealed class CreateStageRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
