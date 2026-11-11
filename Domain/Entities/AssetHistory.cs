namespace Domain.Entities;

public class AssetHistory
{
    public Guid Id { get; private set; }
    public string Details { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public Guid EventTypeId { get; set; }
    public EventType EventType { get; set; } = null!;

    public Guid ActorId { get; set; }
    public User Actor { get; set; } = null!;

    public Guid MovementId { get; set; }
    public AssetMovement Movement { get; set; } = null!;

    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; }

    public AssetHistory()
    {
        Id = Guid.NewGuid();
    }
}
