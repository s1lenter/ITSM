namespace Domain.Entities;

public class ReferenceValue
{
    public Guid Id { get; private set; }
    public string Value { get; set; }
    public bool IsArchived { get; set; }

    public Guid ReferenceId { get; set; }
    public Reference Reference { get; set; }

    public ICollection<AssetMovement> FromId { get; set; }
    public ICollection<AssetMovement> ToId { get; set; }

    public ReferenceValue()
    {
        Id = Guid.NewGuid();
    }
}
