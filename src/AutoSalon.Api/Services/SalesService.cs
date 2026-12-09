using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Repositories;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Services;

public interface ISalesService
{
    Task<PagedResult<SaleDto>> QueryAsync(SaleQuery query);
    Task<SaleDto> GetAsync(int id);
    Task<SaleDto> CreateAsync(SaleRequest request);
    Task DeleteAsync(int id);
    Task<SalesSummaryDto> GetSummaryAsync();
}

/// <summary>
/// Бизнес-логика продаж: проверка наличия, скидка, VIN, гарантия, возврат машины на склад при отмене.
/// </summary>
public class SalesService(ISaleRepository sales, ICarModelRepository models, IClientRepository clients,
                          ILogger<SalesService> logger) : ISalesService
{
    public const int WarrantyYears = 3;
    public const decimal MaxDiscountForCash = 10m;

    public async Task<PagedResult<SaleDto>> QueryAsync(SaleQuery query)
    {
        var q = query with { Page = Math.Max(1, query.Page), PageSize = Math.Clamp(query.PageSize, 1, 50) };
        var (items, total) = await sales.QueryAsync(q);
        return new PagedResult<SaleDto>(items.Select(s => s.ToDto()).ToList(), q.Page, q.PageSize, total);
    }

    public async Task<SaleDto> GetAsync(int id) =>
        (await sales.GetAsync(id) ?? throw new NotFoundException($"Продажа {id} не найдена")).ToDto();

    public async Task<SaleDto> CreateAsync(SaleRequest request)
    {
        var model = await models.GetAsync(request.CarModelId, tracking: true) ?? throw new NotFoundException($"Модель {request.CarModelId} не найдена");
        var client = await clients.FindAsync(request.ClientId) ?? throw new NotFoundException($"Клиент {request.ClientId} не найден");
        if (model.InStock <= 0)
            throw new BusinessRuleException($"{model.Brand.Name} {model.Name} нет в наличии");
        if (request.Payment is PaymentType.Credit or PaymentType.Leasing && request.DiscountPercent > 0)
            throw new BusinessRuleException("Скидка не предоставляется при покупке в кредит или лизинг");
        if (request.DiscountPercent > MaxDiscountForCash && request.Payment != PaymentType.Cash)
            throw new BusinessRuleException($"Скидка больше {MaxDiscountForCash}% возможна только при оплате наличными");

        string vin;
        do
            vin = "XW8ZZZ" + Random.Shared.NextInt64(10_000_000_000, 99_999_999_999);
        while (await sales.VinExistsAsync(vin));

        var now = DateTime.Now;
        var sale = new Sale
        {
            CarModel = model, Client = client, SaleDate = now, Color = request.Color, Payment = request.Payment, Vin = vin,
            Price = CalculatePrice(model.Price, request.DiscountPercent),
            Warranty = new Warranty { Number = $"W-{now:yyMM}-{Random.Shared.Next(1000, 9999)}", ValidUntil = now.AddYears(WarrantyYears), MileageLimitKm = 100_000 }
        };
        model.InStock--;
        sales.Add(sale);
        await sales.SaveChangesAsync(); // одна транзакция: продажа, гарантия и остаток
        logger.LogInformation("Продажа {Id}: {Car} клиенту {Client} за {Price}", sale.Id, $"{model.Brand.Name} {model.Name}", client.FullName, sale.Price);
        return sale.ToDto();
    }

    public static decimal CalculatePrice(decimal basePrice, decimal discountPercent) =>
        Math.Round(basePrice * (1 - discountPercent / 100m), 2);

    public async Task DeleteAsync(int id)
    {
        var sale = await sales.GetAsync(id) ?? throw new NotFoundException($"Продажа {id} не найдена");
        sale.CarModel.InStock++; // машина возвращается на склад
        sales.Remove(sale);      // гарантия удаляется каскадно
        await sales.SaveChangesAsync();
        logger.LogInformation("Продажа {Id} отменена", id);
    }

    public async Task<SalesSummaryDto> GetSummaryAsync()
    {
        var all = await sales.AllForSummaryAsync();
        var revenue = all.Sum(s => s.Price);
        var byBrand = all.GroupBy(s => s.CarModel.Brand.Name)
            .Select(g => new BrandRevenueDto(g.Key, g.Count(), g.Sum(s => s.Price)))
            .OrderByDescending(x => x.Revenue).ToList();
        var byMonth = all.GroupBy(s => (s.SaleDate.Year, s.SaleDate.Month))
            .OrderBy(g => g.Key)
            .Select(g => new MonthRevenueDto(g.Key.Year, g.Key.Month, g.Count(), g.Sum(s => s.Price))).ToList();
        return new SalesSummaryDto(all.Count, revenue, all.Count == 0 ? 0 : Math.Round(revenue / all.Count, 2), byBrand, byMonth);
    }
}
