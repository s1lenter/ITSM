using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EventTypes;

public sealed class UpdateEventTypeRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
