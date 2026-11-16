using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Asset
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Code { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public long ClassId { get; set; }
    public AssetClass AssetClass { get; set; } = null!;

    [Required]
    public long StageId { get; set; }
    public Stage Stage { get; set; } = null!;

    public Guid? WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public Guid? PlaceId { get; set; }
    public Place? Place { get; set; }

    public long? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? HolderUserId { get; set; }
    [ForeignKey(nameof(HolderUserId))]
    public User? HolderUser { get; set; }

    public ICollection<AssetAttributeValue> AssetAttributeValues { get; set; } = [];
    public ICollection<AssetMovement> AssetMovements { get; set; } = [];
    public ICollection<AssetHistory> AssetHistories { get; set; } = [];
    public ICollection<Ticket> Tickets { get; set; } = [];
}
