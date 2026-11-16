using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Criticality
{
    [Key]
    public long Id { get; private set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = [];
    public ICollection<TicketTypeSla> SlaSettings { get; set; } = [];
    public ICollection<TicketEscalation> EscalationsFrom { get; set; } = [];
    public ICollection<TicketEscalation> EscalationsTo { get; set; } = [];
}
