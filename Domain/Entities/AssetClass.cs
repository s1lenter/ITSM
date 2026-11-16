using System.ComponentModel.DataAnnotations;
namespace Domain.Entities;
public class AssetClass
{
    [Key]
    public long Id { get; private set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Asset> Assets { get; set; } = [];
    public ICollection<AssetAttribute> AssetAttributes { get; set; } = [];
}
