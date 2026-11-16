using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketStatus
{
    [Key]
    public long Id { get; private set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; } public bool IsFinal { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = [];
    public ICollection<TicketStatusTransition> TransitionsFrom { get; set; } = [];
    public ICollection<TicketStatusTransition> TransitionsTo { get; set; } = [];
    public ICollection<TicketStatusLog> LogsFrom { get; set; } = [];
    public ICollection<TicketStatusLog> LogsTo { get; set; } = [];
}
