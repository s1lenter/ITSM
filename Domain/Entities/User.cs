namespace Domain.Entities;

public class User
{
    public Guid Id { get; private set; }

    public ICollection<Asset> Assets { get; set; }
}
