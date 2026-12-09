using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Data.Entities;

/// <summary>
/// Опция комплектации (климат-контроль, камера заднего вида и т.п.).
/// </summary>
public class Feature
{
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string Name { get; set; } = null!;

    public List<CarModel> Models { get; set; } = new();
}
