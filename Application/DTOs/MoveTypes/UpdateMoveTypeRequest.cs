using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.MoveTypes;

public sealed class UpdateMoveTypeRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
