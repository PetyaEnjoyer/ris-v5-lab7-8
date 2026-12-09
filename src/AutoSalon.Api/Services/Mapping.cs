using AutoSalon.Api.Dtos;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Services;

/// <summary>
/// Ручной маппинг сущностей EF Core в DTO: наружу не уходят навигационные свойства и хеши паролей.
/// </summary>
public static class Mapping
{
    public static BrandDto ToDto(this Brand b, int modelsCount) => new(b.Id, b.Name, b.Country, modelsCount);

    public static CarModelDto ToDto(this CarModel m) =>
        new(m.Id, m.BrandId, m.Brand.Name, m.Name, m.BodyType.ToString(), m.Year, m.Price, m.InStock,
            m.Features.Select(f => f.Name).OrderBy(n => n).ToList());

    public static ClientDto ToDto(this Client c, int purchases) =>
        new(c.Id, c.FullName, c.Phone, c.Email, c.RegisteredAt, purchases);

    public static SaleDto ToDto(this Sale s) =>
        new(s.Id, s.SaleDate, s.ClientId, s.Client.FullName, s.CarModelId, $"{s.CarModel.Brand.Name} {s.CarModel.Name}",
            s.Color, s.Price, s.Payment.ToString(), s.Vin, s.Warranty?.Number, s.Warranty?.ValidUntil);
}
