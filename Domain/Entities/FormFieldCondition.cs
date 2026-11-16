using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class FormFieldCondition
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid FieldId { get; set; }
    public FormField Field { get; set; } = null!;
    [Required]
    public Guid DependsOnFieldId { get; set; }
    public FormField DependsOnField { get; set; } = null!;
    [Required, MaxLength(30)]
    public string Operator { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string? ExpectedValue { get; set; }
}
