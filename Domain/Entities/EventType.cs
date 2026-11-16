using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class EventType
{
    [Key]
    public long Id { get; private set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<AssetHistory> AssetHistory { get; set; } = [];
}
