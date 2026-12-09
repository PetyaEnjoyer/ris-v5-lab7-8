using AutoSalon.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSalon.Data;

/// <summary>
/// Заполнение пустой базы начальными данными.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AutoSalonDbContext db)
    {
        if (db.Brands.Any())
            return;

        var features = new[] { "Климат-контроль", "Камера заднего вида", "Подогрев сидений", "Адаптивный круиз", "Панорамная крыша", "Кожаный салон", "Фаркоп" }
            .Select(n => new Feature { Name = n }).ToList();
        Feature F(string name) => features.First(f => f.Name == name);

        var toyota = new Brand { Name = "Toyota", Country = "Япония" };
        var vw = new Brand { Name = "Volkswagen", Country = "Германия" };
        var geely = new Brand { Name = "Geely", Country = "Китай" };
        var skoda = new Brand { Name = "Skoda", Country = "Чехия" };
        var bmw = new Brand { Name = "BMW", Country = "Германия" };

        var models = new List<CarModel>
        {
            new() { Brand = toyota, Name = "Camry", BodyType = BodyType.Sedan, Year = 2025, Price = 98_500, InStock = 3, Features = [F("Климат-контроль"), F("Камера заднего вида"), F("Адаптивный круиз")] },
            new() { Brand = toyota, Name = "RAV4", BodyType = BodyType.Crossover, Year = 2026, Price = 112_000, InStock = 2, Features = [F("Климат-контроль"), F("Подогрев сидений"), F("Адаптивный круиз")] },
            new() { Brand = vw, Name = "Polo", BodyType = BodyType.Sedan, Year = 2025, Price = 52_900, InStock = 5, Features = [F("Климат-контроль")] },
            new() { Brand = vw, Name = "Tiguan", BodyType = BodyType.Crossover, Year = 2026, Price = 104_700, InStock = 1, Features = [F("Климат-контроль"), F("Камера заднего вида"), F("Панорамная крыша")] },
            new() { Brand = geely, Name = "Coolray", BodyType = BodyType.Crossover, Year = 2026, Price = 64_900, InStock = 6, Features = [F("Камера заднего вида"), F("Подогрев сидений")] },
            new() { Brand = geely, Name = "Monjaro", BodyType = BodyType.Suv, Year = 2026, Price = 119_900, InStock = 2, Features = [F("Климат-контроль"), F("Панорамная крыша"), F("Кожаный салон"), F("Адаптивный круиз")] },
            new() { Brand = skoda, Name = "Octavia", BodyType = BodyType.Wagon, Year = 2025, Price = 71_300, InStock = 4, Features = [F("Климат-контроль"), F("Подогрев сидений")] },
            new() { Brand = bmw, Name = "X5", BodyType = BodyType.Suv, Year = 2025, Price = 289_000, InStock = 1, Features = [F("Климат-контроль"), F("Кожаный салон"), F("Панорамная крыша"), F("Адаптивный круиз"), F("Камера заднего вида")] }
        };

        var clients = new List<Client>
        {
            new() { FullName = "Александров Игорь Петрович", Phone = "+375291234501", Email = "alexandrov@mail.by", RegisteredAt = new DateTime(2025, 10, 2) },
            new() { FullName = "Белова Светлана Андреевна", Phone = "+375331234502", RegisteredAt = new DateTime(2025, 12, 15) },
            new() { FullName = "Гончаренко Виктор Сергеевич", Phone = "+375441234503", Email = "gvs@gmail.com", RegisteredAt = new DateTime(2026, 2, 20) },
            new() { FullName = "Дмитриева Юлия Олеговна", Phone = "+375291234504", RegisteredAt = new DateTime(2026, 4, 11) },
            new() { FullName = "Ерёменко Павел Николаевич", Phone = "+375251234505", Email = "pavel.e@tut.by", RegisteredAt = new DateTime(2026, 6, 3) }
        };

        var sales = new List<Sale>();
        void Sell(int model, int client, DateTime date, PaymentType pay, string color, int suffix)
        {
            var sale = new Sale
            {
                CarModel = models[model], Client = clients[client], SaleDate = date, Price = models[model].Price,
                Vin = $"XW8ZZZ{suffix:D11}", Color = color, Payment = pay
            };
            sale.Warranty = new Warranty { Number = $"W-{date:yyMM}-{suffix:D4}", ValidUntil = date.AddYears(3), MileageLimitKm = 100_000 };
            sales.Add(sale);
        }
        Sell(0, 0, new DateTime(2025, 10, 5), PaymentType.Credit, "белый", 1);
        Sell(2, 1, new DateTime(2025, 12, 20), PaymentType.Cash, "серый", 2);
        Sell(4, 2, new DateTime(2026, 2, 25), PaymentType.Card, "синий", 3);
        Sell(6, 3, new DateTime(2026, 4, 18), PaymentType.Leasing, "чёрный", 4);
        Sell(1, 0, new DateTime(2026, 6, 9), PaymentType.Credit, "красный", 5);
        Sell(4, 4, new DateTime(2026, 7, 14), PaymentType.Cash, "белый", 6);
        Sell(7, 2, new DateTime(2026, 9, 1), PaymentType.Leasing, "чёрный", 7);

        db.AddRange(features);
        db.AddRange(models);
        db.AddRange(clients);
        db.AddRange(sales);
        db.SaveChanges();
    }
}
