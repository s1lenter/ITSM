using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class Warehouse
{
    [Key]
    public Guid Id { get; private set; } = Guid.NewGuid();
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    public ICollection<Asset> Assets { get; set; } = [];
}
