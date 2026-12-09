using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Data.Entities;

/// <summary>
/// Гарантийный талон, выданный при продаже (один-к-одному с Sale).
/// </summary>
public class Warranty
{
    public int Id { get; set; }

    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Number { get; set; } = null!;

    public DateTime ValidUntil { get; set; }

    // Добавлено второй миграцией: гарантия действует до этого пробега
    public int MileageLimitKm { get; set; }
}
