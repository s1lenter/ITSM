using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Departments;

public sealed class CreateDepartmentRequest
{
    [Required, MaxLength(150)]
    public string Name { get; init; } = string.Empty;
}
