namespace Domain.Entities;

public class AssetMovement
{
    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; set; }

    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public Guid MoveTypeId { get; set; }
    public MoveType MoveType { get; set; } = null!;

    public Guid PerformerId { get; set; }
    public User Performer { get; set; } = null!;

    public Guid FromUserId { get; set; }
    public User FromUser { get; set; } = null!;

    public Guid ToUserId { get; set; }
    public User ToUser { get; set; } = null!;

    public Guid FromValueId { get; set; }
    public ReferenceValue FromValue { get; set; } = null!;

    public Guid ToValueId { get; set; }
    public ReferenceValue ToValue { get; set; } = null!;

    public ICollection<AssetHistory> AssetHistory { get; set; }

    public AssetMovement()
    {
        Id = new Guid();
    }
}
