using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSalon.Data.Entities;

/// <summary>
/// Марка автомобиля. Связь один-ко-многим с моделями.
/// </summary>
[Table("Brands")]
public class Brand
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Country { get; set; } = null!;

    public List<CarModel> Models { get; set; } = new();
}
