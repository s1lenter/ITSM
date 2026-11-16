using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketFieldValue
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    [Required]
    public Guid FieldId { get; set; }
    public FormField Field { get; set; } = null!;
    [MaxLength(4000)]
    public string? Value { get; set; }
    public ICollection<Attachment> Attachments { get; set; } = [];
}
