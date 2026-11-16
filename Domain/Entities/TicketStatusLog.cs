using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketStatusLog
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    [Required]
    public long FromStatusId { get; set; }
    public TicketStatus FromStatus { get; set; } = null!;
    [Required]
    public long ToStatusId { get; set; }
    public TicketStatus ToStatus { get; set; } = null!;
    public Guid? ChangedById { get; set; }
    public User? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; }
}
