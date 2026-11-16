using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class AssetMovement
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    [Required]
    public Guid MoveTypeId { get; set; }
    public MoveType MoveType { get; set; } = null!;
    [Required]
    public Guid PerformedById { get; set; }
    public User Performer { get; set; } = null!;
    public Guid? FromUserId { get; set; }
    public User? FromUser { get; set; }
    public Guid? ToUserId { get; set; }
    public User? ToUser { get; set; }
    public Guid? FromValueId { get; set; }
    public ReferenceValue? FromValue { get; set; }
    public Guid? ToValueId { get; set; }
    public ReferenceValue? ToValue { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<AssetHistory> AssetHistory { get; set; } = [];
}
