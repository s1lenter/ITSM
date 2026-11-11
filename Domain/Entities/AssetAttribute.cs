namespace Domain.Entities;

public class AssetAttribute
{
    public Guid Id { get; private set; }
    public string Name { get; set; }
    public string DataType { get; set; }
    public bool IsRequired { get; set; }

    public Guid ClassId { get; set; }
    public AssetClass Class { get; set; } = null!;

    public Guid ReferenceId { get; set; }
    public Reference Reference { get; set; } = null!;

    public ICollection<AssetAttributeValue> AttributeValues { get; set; }

    public AssetAttribute()
    {
        Id = Guid.NewGuid();
    }
}
