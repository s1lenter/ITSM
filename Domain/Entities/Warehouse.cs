namespace Domain.Entities;

public class Warehouse
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<Asset> Assets { get; set; }

    public Warehouse()
    {
        Id = Guid.NewGuid();
    }
}
