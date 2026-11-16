using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketType
{
    [Key]
    public long Id { get; private set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    public bool IsSystem { get; set; }
    public bool OnPortal { get; set; } = true;
    public int SlaResponseMin { get; set; }
    public int SlaResolutionMin { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = [];
    public ICollection<FormField> FormFields { get; set; } = [];
    public ICollection<TicketTypeSla> SlaSettings { get; set; } = [];
}
