using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Attachment
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid? MessageId { get; set; }
    public TicketMessage? Message { get; set; }
    public Guid? FieldValueId { get; set; }
    public TicketFieldValue? FieldValue { get; set; }
    [Required, MaxLength(255)]
    public string FileName { get; set; } = string.Empty;
    [Required, MaxLength(1000)]
    public string StoragePath { get; set; } = string.Empty;
}
