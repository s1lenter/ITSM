namespace Domain.Entities;

public class AssetClass
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<Asset> Assets { get; set; }
    public ICollection<AssetAttribute> AssetAttributes { get; set; }

    public AssetClass()
    {
        Id = Guid.NewGuid();
    }
}
