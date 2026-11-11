namespace Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<Asset> Assets { get; set; }

    public Department()
    {
        Id = Guid.NewGuid();
    }
}
