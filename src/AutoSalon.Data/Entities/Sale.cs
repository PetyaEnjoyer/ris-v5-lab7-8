using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Data.Entities;

public enum PaymentType
{
    Cash,
    Card,
    Credit,
    Leasing
}

/// <summary>
/// Продажа автомобиля клиенту.
/// </summary>
public class Sale
{
    public int Id { get; set; }

    public int CarModelId { get; set; }
    public CarModel CarModel { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public DateTime SaleDate { get; set; }

    public decimal Price { get; set; }

    [Required, MaxLength(17)]
    public string Vin { get; set; } = null!;

    [MaxLength(30)]
    public string? Color { get; set; }

    public PaymentType Payment { get; set; }

    // Один-к-одному: у каждой продажи ровно один гарантийный талон
    public Warranty? Warranty { get; set; }
}
