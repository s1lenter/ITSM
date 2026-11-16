using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class FormField
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public long TypeId { get; set; }
    public TicketType Type { get; set; } = null!;
    [Required, MaxLength(150)]
    public string Label { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string FieldType { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    [MaxLength(1000)]
    public string? DefaultValue { get; set; }
    [MaxLength(1000)]
    public string? Validation { get; set; }
    public Guid? RefBookId { get; set; }
    public Reference? RefBook { get; set; }
    public bool EngineerOnly { get; set; }
    public bool VisibleToAuthor { get; set; } = true;
    public bool IsSystem { get; set; }
    public int StartOrder { get; set; }
    public ICollection<TicketFieldValue> Values { get; set; } = [];
    public ICollection<FormFieldCondition> Conditions { get; set; } = [];
}
