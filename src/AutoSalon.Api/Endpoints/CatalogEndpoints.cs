using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Services;

namespace AutoSalon.Api.Endpoints;

public static class CatalogEndpoints
{
    public static void MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        // Каталог смотрят все, изменяет только менеджер
        var brands = app.MapGroup("/api/brands").WithTags("Brands");
        brands.MapGet("/", async (ICatalogService catalog) => TypedResults.Ok(await catalog.GetBrandsAsync()))
              .AllowAnonymous();
        brands.MapPost("/", async (BrandRequest request, ICatalogService catalog) =>
              {
                  var created = await catalog.CreateBrandAsync(request);
                  return TypedResults.Created($"/api/brands/{created.Id}", created);
              })
              .Validate<BrandRequest>().RequireAuthorization(Policies.Manager);
        brands.MapPut("/{id:int}", async (int id, BrandRequest request, ICatalogService catalog) =>
                  TypedResults.Ok(await catalog.UpdateBrandAsync(id, request)))
              .Validate<BrandRequest>().RequireAuthorization(Policies.Manager);
        brands.MapDelete("/{id:int}", async (int id, ICatalogService catalog) =>
              {
                  await catalog.DeleteBrandAsync(id);
                  return TypedResults.NoContent();
              })
              .RequireAuthorization(Policies.Manager);

        var models = app.MapGroup("/api/models").WithTags("Car models");
        models.MapGet("/", async ([AsParameters] CarModelQuery query, ICatalogService catalog) =>
                  TypedResults.Ok(await catalog.GetModelsAsync(query)))
              .AllowAnonymous()
              .WithSummary("Каталог с фильтрами (brandId, bodyType, minPrice, maxPrice, inStockOnly, search), сортировкой (sortBy=price|year|name, desc) и пагинацией");
        models.MapGet("/{id:int}", async (int id, ICatalogService catalog) => TypedResults.Ok(await catalog.GetModelAsync(id)))
              .AllowAnonymous();
        models.MapPost("/", async (CarModelRequest request, ICatalogService catalog) =>
              {
                  var created = await catalog.CreateModelAsync(request);
                  return TypedResults.Created($"/api/models/{created.Id}", created);
              })
              .Validate<CarModelRequest>().RequireAuthorization(Policies.Manager);
        models.MapPut("/{id:int}", async (int id, CarModelRequest request, ICatalogService catalog) =>
                  TypedResults.Ok(await catalog.UpdateModelAsync(id, request)))
              .Validate<CarModelRequest>().RequireAuthorization(Policies.Manager);
        models.MapDelete("/{id:int}", async (int id, ICatalogService catalog) =>
              {
                  await catalog.DeleteModelAsync(id);
                  return TypedResults.NoContent();
              })
              .RequireAuthorization(Policies.Manager);
    }
}
