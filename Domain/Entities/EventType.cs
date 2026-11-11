namespace Domain.Entities;

public class EventType
{
    public Guid Id { get; private set; }
    public string Name { get; set; }

    public ICollection<AssetHistory> AssetHistory { get; set; }

    public EventType()
    {
        Id = Guid.NewGuid();
    }
}
