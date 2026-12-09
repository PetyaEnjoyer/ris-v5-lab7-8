using System.ComponentModel.DataAnnotations;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Dtos;

public record ClientDto(int Id, string FullName, string Phone, string? Email, DateTime RegisteredAt, int Purchases);

public record ClientUpdateRequest(
    [property: Required(ErrorMessage = "Поле обязательно"), RegularExpression(@"^\+375(25|29|33|44)\d{7}$", ErrorMessage = "Телефон в формате +375XXXXXXXXX")] string Phone,
    [property: EmailAddress(ErrorMessage = "Некорректный e-mail")] string? Email);

public record SaleDto(int Id, DateTime SaleDate, int ClientId, string Client, int CarModelId, string Car, string? Color,
                      decimal Price, string Payment, string Vin, string? WarrantyNumber, DateTime? WarrantyUntil);

public record SaleRequest(
    [property: Range(1, int.MaxValue, ErrorMessage = "Укажите модель")] int CarModelId,
    [property: Range(1, int.MaxValue, ErrorMessage = "Укажите клиента")] int ClientId,
    [property: StringLength(30, ErrorMessage = "Не длиннее {1} символов")] string? Color,
    PaymentType Payment,
    [property: Range(0, 30, ErrorMessage = "Скидка от 0 до 30 %")] decimal DiscountPercent = 0);

public record SaleQuery(DateTime? From, DateTime? To, int? ClientId, int? BrandId, int Page = 1, int PageSize = 10);

public record SalesSummaryDto(int SalesCount, decimal Revenue, decimal AverageCheck,
                              IReadOnlyList<BrandRevenueDto> ByBrand, IReadOnlyList<MonthRevenueDto> ByMonth);

public record BrandRevenueDto(string Brand, int Sold, decimal Revenue);

public record MonthRevenueDto(int Year, int Month, int Sold, decimal Revenue);
