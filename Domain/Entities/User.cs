using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class User
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(100)]
    public string Login { get; set; } = string.Empty;
    [Required, MaxLength(500)]
    public string Password { get; set; } = string.Empty;
    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string Role { get; set; } = string.Empty;
    public bool IsManager { get; set; }
    public bool IsExternal { get; set; }
    public bool IsActive { get; set; } = true;
    [MaxLength(100)]
    public string? FirstName { get; set; }
    [MaxLength(100)]
    public string? LastName { get; set; }
    [MaxLength(100)]
    public string? MiddleName { get; set; }
    public ICollection<Asset> Assets { get; set; } = [];
    public ICollection<Ticket> AuthoredTickets { get; set; } = [];
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<TicketMessage> Messages { get; set; } = [];
    public ICollection<AssetMovement> PerformedMovements { get; set; } = [];
    public ICollection<AssetHistory> AssetHistories { get; set; } = [];
    public ICollection<TicketEscalation> InitiatedEscalations { get; set; } = [];
}
