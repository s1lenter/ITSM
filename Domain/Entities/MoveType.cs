using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class MoveType
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<AssetMovement> AssetMovements { get; set; } = [];
}
