using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketEscalation
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    [MaxLength(100)]
    public string? Trigger { get; set; }
    public Guid? InitiatedById { get; set; }
    public User? InitiatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public long? PreviousCriticalityId { get; set; }
    public Criticality? PreviousCriticality { get; set; }
    public long? NewCriticalityId { get; set; }
    public Criticality? NewCriticality { get; set; }
    [MaxLength(1000)]
    public string? NotificationRecipients { get; set; }
}
