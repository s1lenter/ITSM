namespace Domain.Entities;

public class AssetAttributeValue
{
    public Guid Id { get; private set; }
    public string Value { get; set; }

    public Guid AssetId { get; set; }
    public Asset Asset { get; set; }

    public Guid AttributeId { get; set; }
    public AssetAttribute Attribute { get; set; }

    public AssetAttributeValue()
    {
        Id = Guid.NewGuid();
    }
}
