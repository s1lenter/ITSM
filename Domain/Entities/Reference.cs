using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Reference
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public ICollection<ReferenceValue> Values { get; set; } = [];
    public ICollection<AssetAttribute> AssetAttributes { get; set; } = [];
    public ICollection<FormField> FormFields { get; set; } = [];
}
