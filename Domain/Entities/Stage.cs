namespace Domain.Entities;

public class Stage
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<Asset> Assets { get; set; }

    public Stage()
    {
        Id = Guid.NewGuid();
    }
}
