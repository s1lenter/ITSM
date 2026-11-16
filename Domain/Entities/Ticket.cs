using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Ticket
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    public int Number { get; set; }
    [Required]
    public long TypeId { get; set; }
    public TicketType Type { get; set; } = null!;
    [Required]
    public Guid AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public Guid? AssigneeId { get; set; }
    public User? Assignee { get; set; }
    [Required]
    public long StatusId { get; set; }
    public TicketStatus Status { get; set; } = null!;
    [Required]
    public long CriticalityId { get; set; }
    public Criticality Criticality { get; set; } = null!;
    public Guid? AssetId { get; set; }
    public Asset? Asset { get; set; }
    [Required, MaxLength(250)]
    public string Subject { get; set; } = string.Empty;
    [Required, MaxLength(10000)]
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? FirstResponseAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    [MaxLength(100)]
    public string? RepairResult { get; set; }
    [MaxLength(4000)]
    public string? RepairNotes { get; set; }

    public ICollection<TicketMessage> Messages { get; set; } = [];
    public ICollection<TicketFieldValue> FieldValues { get; set; } = [];
    public ICollection<TicketStatusLog> StatusLogs { get; set; } = [];
    public ICollection<TicketEscalation> Escalations { get; set; } = [];
}
