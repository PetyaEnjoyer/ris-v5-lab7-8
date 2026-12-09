using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Data.Entities;

/// <summary>
/// Клиент автосалона.
/// </summary>
public class Client
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = null!;

    [MaxLength(100)]
    public string? Email { get; set; }

    public DateTime RegisteredAt { get; set; }

    public List<Sale> Purchases { get; set; } = new();
}
