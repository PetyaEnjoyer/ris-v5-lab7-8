using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSalon.Data.Entities;

public enum BodyType
{
    Sedan,
    Hatchback,
    Crossover,
    Suv,
    Wagon
}

/// <summary>
/// Модель автомобиля, которую продаёт салон.
/// </summary>
public class CarModel
{
    public int Id { get; set; }

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    [Required, MaxLength(80)]
    public string Name { get; set; } = null!;

    public BodyType BodyType { get; set; }

    public int Year { get; set; }

    [Column("BasePrice", TypeName = "decimal(12,2)")]
    public decimal Price { get; set; }

    // Сколько машин этой модели есть в наличии
    public int InStock { get; set; }

    // Многие-ко-многим: комплектация включает набор опций, опция встречается во многих моделях
    public List<Feature> Features { get; set; } = new();

    public List<Sale> Sales { get; set; } = new();
}
