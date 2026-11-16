using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class AuditLog
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    [Required, MaxLength(150)]
    public string EntityName { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    [Required, MaxLength(100)]
    public string Action { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string? OldValue { get; set; }
    [MaxLength(4000)]
    public string? NewValue { get; set; }
    public DateTime CreatedAt { get; set; }
}
