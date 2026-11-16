using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class AssetAttributeValue
{
    [Key] public Guid Id { get; private set; } = Guid.NewGuid();
    [Required] public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    [Required] public Guid AttributeId { get; set; }
    public AssetAttribute Attribute { get; set; } = null!;
    [MaxLength(4000)] public string? Value { get; set; }
}
