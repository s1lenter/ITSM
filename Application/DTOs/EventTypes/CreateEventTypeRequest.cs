using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.EventTypes;

public sealed class CreateEventTypeRequest
{
    [Required, MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
