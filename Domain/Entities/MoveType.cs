namespace Domain.Entities;

public class MoveType
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<AssetMovement> AssetMovements { get; set; }

    public MoveType()
    {
        Id = Guid.NewGuid();
    }
}
