namespace Domain.Entities;

public class Reference
{
    public Guid Id { get; private set; }
    public string Name { get; set; }
    public bool IsSystem { get; set; }

    public AssetAttribute AssetAttribute { get; set; }

    public Reference()
    {
        Id = Guid.NewGuid();
    }
}
