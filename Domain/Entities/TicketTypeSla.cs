using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketTypeSla
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public long TypeId { get; set; }
    public TicketType Type { get; set; } = null!;
    [Required]
    public long CriticalityId { get; set; }
    public Criticality Criticality { get; set; } = null!;
    public int SlaResponseMin { get; set; }
    public int SlaResolutionMin { get; set; }
}
