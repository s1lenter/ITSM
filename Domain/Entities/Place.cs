namespace Domain.Entities;

public class Place
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<Asset> Assets { get; set; }

    public Place()
    {
        Id = Guid.NewGuid();
    }
}
