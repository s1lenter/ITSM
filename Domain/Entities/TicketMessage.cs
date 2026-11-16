using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class TicketMessage
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required]
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    [Required]
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    [Required, MaxLength(10000)]
    public string Text { get; set; } = string.Empty;
    public bool IsInternal { get; set; } public DateTime CreatedAt { get; set; }
    public ICollection<Attachment> Attachments { get; set; } = [];
}
