using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketStatusTransition
{
    [Key]
    public long Id { get; private set; }
    [Required]
    public long FromStatusId { get; set; }
    public TicketStatus FromStatus { get; set; } = null!;
    [Required]
    public long ToStatusId { get; set; }
    public TicketStatus ToStatus { get; set; } = null!;
}
