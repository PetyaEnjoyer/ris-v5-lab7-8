using AutoSalon.Api.Dtos;
using AutoSalon.Data;
using AutoSalon.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSalon.Api.Repositories;

// Репозитории — единственный слой, который обращается к AutoSalonDbContext.
// SQLite не умеет сортировать и сравнивать decimal, поэтому в запросах цена приводится к double.

public interface IBrandRepository
{
    Task<List<(Brand Brand, int Models)>> GetAllAsync();
    Task<Brand?> FindAsync(int id);
    Task<bool> NameExistsAsync(string name, int? exceptId = null);
    Task<bool> HasModelsAsync(int id);
    void Add(Brand brand);
    void Remove(Brand brand);
    Task SaveChangesAsync();
}

public class BrandRepository(AutoSalonDbContext db) : IBrandRepository
{
    public async Task<List<(Brand, int)>> GetAllAsync() =>
        (await db.Brands.AsNoTracking().OrderBy(b => b.Name).Select(b => new { b, Count = b.Models.Count }).ToListAsync())
        .Select(x => (x.b, x.Count)).ToList();

    public Task<Brand?> FindAsync(int id) => db.Brands.FirstOrDefaultAsync(b => b.Id == id);
    public Task<bool> NameExistsAsync(string name, int? exceptId) => db.Brands.AnyAsync(b => b.Name == name && b.Id != exceptId);
    public Task<bool> HasModelsAsync(int id) => db.CarModels.AnyAsync(m => m.BrandId == id);
    public void Add(Brand brand) => db.Brands.Add(brand);
    public void Remove(Brand brand) => db.Brands.Remove(brand);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public interface ICarModelRepository
{
    Task<(List<CarModel> Items, int Total)> QueryAsync(CarModelQuery query);
    Task<CarModel?> GetAsync(int id, bool tracking = false);
    Task<List<Feature>> GetFeaturesAsync(IEnumerable<int> ids);
    Task<bool> HasSalesAsync(int id);
    void Add(CarModel model);
    void Remove(CarModel model);
    Task SaveChangesAsync();
}

public class CarModelRepository(AutoSalonDbContext db) : ICarModelRepository
{
    public async Task<(List<CarModel>, int)> QueryAsync(CarModelQuery q)
    {
        IQueryable<CarModel> query = db.CarModels.AsNoTracking().Include(m => m.Brand).Include(m => m.Features);

        // Фильтрация: каждое условие добавляется, только если параметр передан
        if (q.BrandId is { } brandId) query = query.Where(m => m.BrandId == brandId);
        if (q.BodyType is { } body) query = query.Where(m => m.BodyType == body);
        if (q.MinPrice is { } min) query = query.Where(m => (double)m.Price >= (double)min);
        if (q.MaxPrice is { } max) query = query.Where(m => (double)m.Price <= (double)max);
        if (q.InStockOnly == true) query = query.Where(m => m.InStock > 0);
        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(m => EF.Functions.Like(m.Name, $"%{q.Search}%") || EF.Functions.Like(m.Brand.Name, $"%{q.Search}%"));

        var total = await query.CountAsync();

        // Сортировка по имени поля из запроса
        query = (q.SortBy?.ToLowerInvariant(), q.Desc) switch
        {
            ("price", false) => query.OrderBy(m => (double)m.Price),
            ("price", true) => query.OrderByDescending(m => (double)m.Price),
            ("year", false) => query.OrderBy(m => m.Year).ThenBy(m => m.Name),
            ("year", true) => query.OrderByDescending(m => m.Year).ThenBy(m => m.Name),
            ("name", true) => query.OrderByDescending(m => m.Brand.Name).ThenByDescending(m => m.Name),
            _ => query.OrderBy(m => m.Brand.Name).ThenBy(m => m.Name)
        };

        // Пагинация
        var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return (items, total);
    }

    public Task<CarModel?> GetAsync(int id, bool tracking)
    {
        var query = db.CarModels.Include(m => m.Brand).Include(m => m.Features).AsQueryable();
        return (tracking ? query : query.AsNoTracking()).FirstOrDefaultAsync(m => m.Id == id);
    }

    public Task<List<Feature>> GetFeaturesAsync(IEnumerable<int> ids) => db.Features.Where(f => ids.Contains(f.Id)).ToListAsync();
    public Task<bool> HasSalesAsync(int id) => db.Sales.AnyAsync(s => s.CarModelId == id);
    public void Add(CarModel model) => db.CarModels.Add(model);
    public void Remove(CarModel model) => db.CarModels.Remove(model);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public interface IClientRepository
{
    Task<(List<(Client Client, int Purchases)> Items, int Total)> PageAsync(string? search, int page, int pageSize);
    Task<Client?> FindAsync(int id);
    Task<int> PurchasesCountAsync(int id);
    Task<bool> PhoneExistsAsync(string phone, int? exceptId = null);
    void Add(Client client);
    Task SaveChangesAsync();
}

public class ClientRepository(AutoSalonDbContext db) : IClientRepository
{
    public async Task<(List<(Client, int)>, int)> PageAsync(string? search, int page, int pageSize)
    {
        var query = db.Clients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => EF.Functions.Like(c.FullName, $"%{search}%") || c.Phone.Contains(search));
        var total = await query.CountAsync();
        var rows = await query.OrderBy(c => c.FullName).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(c => new { c, Count = c.Purchases.Count }).ToListAsync();
        return (rows.Select(r => (r.c, r.Count)).ToList(), total);
    }

    public Task<Client?> FindAsync(int id) => db.Clients.FirstOrDefaultAsync(c => c.Id == id);
    public Task<int> PurchasesCountAsync(int id) => db.Sales.CountAsync(s => s.ClientId == id);
    public Task<bool> PhoneExistsAsync(string phone, int? exceptId) => db.Clients.AnyAsync(c => c.Phone == phone && c.Id != exceptId);
    public void Add(Client client) => db.Clients.Add(client);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public interface ISaleRepository
{
    Task<(List<Sale> Items, int Total)> QueryAsync(SaleQuery query);
    Task<Sale?> GetAsync(int id);
    Task<bool> VinExistsAsync(string vin);
    Task<List<Sale>> AllForSummaryAsync();
    void Add(Sale sale);
    void Remove(Sale sale);
    Task SaveChangesAsync();
}

public class SaleRepository(AutoSalonDbContext db) : ISaleRepository
{
    private IQueryable<Sale> WithDetails() =>
        db.Sales.Include(s => s.Client).Include(s => s.CarModel).ThenInclude(m => m.Brand).Include(s => s.Warranty);

    public async Task<(List<Sale>, int)> QueryAsync(SaleQuery q)
    {
        var query = WithDetails().AsNoTracking();
        if (q.From is { } from) query = query.Where(s => s.SaleDate >= from);
        if (q.To is { } to) query = query.Where(s => s.SaleDate <= to);
        if (q.ClientId is { } clientId) query = query.Where(s => s.ClientId == clientId);
        if (q.BrandId is { } brandId) query = query.Where(s => s.CarModel.BrandId == brandId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(s => s.SaleDate).Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return (items, total);
    }

    public Task<Sale?> GetAsync(int id) => WithDetails().FirstOrDefaultAsync(s => s.Id == id);
    public Task<bool> VinExistsAsync(string vin) => db.Sales.AnyAsync(s => s.Vin == vin);
    public Task<List<Sale>> AllForSummaryAsync() => db.Sales.AsNoTracking().Include(s => s.CarModel).ThenInclude(m => m.Brand).ToListAsync();
    public void Add(Sale sale) => db.Sales.Add(sale);
    public void Remove(Sale sale) => db.Sales.Remove(sale);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    void Add(User user);
    Task SaveChangesAsync();
}

public class UserRepository(AutoSalonDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email) => db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
    public Task<bool> EmailExistsAsync(string email) => db.Users.AnyAsync(u => u.Email == email.ToLower());
    public void Add(User user) => db.Users.Add(user);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
