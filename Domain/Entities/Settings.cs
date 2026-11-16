using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Settings
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(50)]
    public string AssignmentMode { get; set; } = string.Empty;
    public Guid? ManualAssigneeId { get; set; } public User? ManualAssignee { get; set; }
    public bool SlaEnabled { get; set; }
}
