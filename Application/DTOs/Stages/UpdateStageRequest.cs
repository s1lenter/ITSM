using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Stages;

public sealed class UpdateStageRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
