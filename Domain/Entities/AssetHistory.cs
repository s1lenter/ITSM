using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class AssetHistory
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    [Required]
    public long EventTypeId { get; set; }
    public EventType EventType { get; set; } = null!;
    public Guid? ActorId { get; set; }
    public User? Actor { get; set; }
    public Guid? MovementId { get; set; }
    public AssetMovement? Movement { get; set; }
    public Guid? TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    [MaxLength(4000)]
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
}
