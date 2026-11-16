using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class ReferenceValue
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid ReferenceId { get; set; }
    public Reference Reference { get; set; } = null!;
    [Required, MaxLength(250)]
    public string Value { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public ICollection<AssetMovement> MovementsFrom { get; set; } = [];
    public ICollection<AssetMovement> MovementsTo { get; set; } = [];
}
