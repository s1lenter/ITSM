namespace Domain.Entities;

public class Asset
{
    public Guid Id { get; private set; }
    public string Code { get; set; }
    public string Name { get; set; }

    public Guid ClassId { get; set; }
    public AssetClass AssetClass { get; set; } = null!;

    public Guid StageId { get; set; }
    public Stage Stage { get; set; } = null!;

    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public Guid PlaceId { get; set; }
    public Place Place { get; set; } = null!;

    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public Guid HolderUserId { get; set; }
    public User HolderUser { get; set; }

    public ICollection<AssetAttributeValue> AssetAttributeValues { get; set; } = new  List<AssetAttributeValue>();
    public ICollection<AssetMovement> AssetMovements { get; set; } = new  List<AssetMovement>();
    public ICollection<AssetHistory> AssetHistories { get; set; } = new  List<AssetHistory>();

    public Asset()
    {
        Id = Guid.NewGuid();
    }
}
