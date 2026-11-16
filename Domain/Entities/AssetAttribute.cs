using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class AssetAttribute
{
    [Key] public Guid Id { get; private set; } = Guid.NewGuid();
    [Required] public long ClassId { get; set; }
    public AssetClass Class { get; set; } = null!;
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string DataType { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public Guid? ReferenceId { get; set; }
    public Reference? Reference { get; set; }
    public ICollection<AssetAttributeValue> AttributeValues { get; set; } = [];
}
