using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Repositories;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Services;

public interface ICatalogService
{
    Task<IReadOnlyList<BrandDto>> GetBrandsAsync();
    Task<BrandDto> CreateBrandAsync(BrandRequest request);
    Task<BrandDto> UpdateBrandAsync(int id, BrandRequest request);
    Task DeleteBrandAsync(int id);
    Task<PagedResult<CarModelDto>> GetModelsAsync(CarModelQuery query);
    Task<CarModelDto> GetModelAsync(int id);
    Task<CarModelDto> CreateModelAsync(CarModelRequest request);
    Task<CarModelDto> UpdateModelAsync(int id, CarModelRequest request);
    Task DeleteModelAsync(int id);
}

public class CatalogService(IBrandRepository brands, ICarModelRepository models, ILogger<CatalogService> logger) : ICatalogService
{
    public async Task<IReadOnlyList<BrandDto>> GetBrandsAsync() =>
        (await brands.GetAllAsync()).Select(x => x.Brand.ToDto(x.Models)).ToList();

    public async Task<BrandDto> CreateBrandAsync(BrandRequest request)
    {
        if (await brands.NameExistsAsync(request.Name))
            throw new ConflictException($"Марка {request.Name} уже есть");
        var brand = new Brand { Name = request.Name, Country = request.Country };
        brands.Add(brand);
        await brands.SaveChangesAsync();
        logger.LogInformation("Добавлена марка {Brand}", brand.Name);
        return brand.ToDto(0);
    }

    public async Task<BrandDto> UpdateBrandAsync(int id, BrandRequest request)
    {
        var brand = await brands.FindAsync(id) ?? throw new NotFoundException($"Марка {id} не найдена");
        if (await brands.NameExistsAsync(request.Name, id))
            throw new ConflictException($"Марка {request.Name} уже есть");
        brand.Name = request.Name;
        brand.Country = request.Country;
        await brands.SaveChangesAsync();
        return brand.ToDto(0);
    }

    public async Task DeleteBrandAsync(int id)
    {
        var brand = await brands.FindAsync(id) ?? throw new NotFoundException($"Марка {id} не найдена");
        if (await brands.HasModelsAsync(id))
            throw new ConflictException($"У марки {brand.Name} есть модели — сначала удалите их");
        brands.Remove(brand);
        await brands.SaveChangesAsync();
    }

    public async Task<PagedResult<CarModelDto>> GetModelsAsync(CarModelQuery query)
    {
        var normalized = query with { Page = Math.Max(1, query.Page), PageSize = Math.Clamp(query.PageSize, 1, 50) };
        var (items, total) = await models.QueryAsync(normalized);
        return new PagedResult<CarModelDto>(items.Select(m => m.ToDto()).ToList(), normalized.Page, normalized.PageSize, total);
    }

    public async Task<CarModelDto> GetModelAsync(int id) =>
        (await models.GetAsync(id) ?? throw new NotFoundException($"Модель {id} не найдена")).ToDto();

    public async Task<CarModelDto> CreateModelAsync(CarModelRequest request)
    {
        var brand = await brands.FindAsync(request.BrandId) ?? throw new NotFoundException($"Марка {request.BrandId} не найдена");
        var model = new CarModel
        {
            Brand = brand, Name = request.Name, BodyType = request.BodyType, Year = request.Year,
            Price = request.Price, InStock = request.InStock,
            Features = await models.GetFeaturesAsync(request.FeatureIds ?? [])
        };
        models.Add(model);
        await models.SaveChangesAsync();
        logger.LogInformation("Добавлена модель {Brand} {Model} за {Price}", brand.Name, model.Name, model.Price);
        return model.ToDto();
    }

    public async Task<CarModelDto> UpdateModelAsync(int id, CarModelRequest request)
    {
        var model = await models.GetAsync(id, tracking: true) ?? throw new NotFoundException($"Модель {id} не найдена");
        if (model.BrandId != request.BrandId)
            model.Brand = await brands.FindAsync(request.BrandId) ?? throw new NotFoundException($"Марка {request.BrandId} не найдена");
        model.Name = request.Name;
        model.BodyType = request.BodyType;
        model.Year = request.Year;
        model.Price = request.Price;
        model.InStock = request.InStock;
        if (request.FeatureIds is not null)
            model.Features = await models.GetFeaturesAsync(request.FeatureIds);
        await models.SaveChangesAsync();
        return model.ToDto();
    }

    public async Task DeleteModelAsync(int id)
    {
        var model = await models.GetAsync(id, tracking: true) ?? throw new NotFoundException($"Модель {id} не найдена");
        if (await models.HasSalesAsync(id))
            throw new ConflictException($"Модель {model.Name} уже продавалась — удалить её нельзя, можно обнулить остаток");
        models.Remove(model);
        await models.SaveChangesAsync();
    }
}
