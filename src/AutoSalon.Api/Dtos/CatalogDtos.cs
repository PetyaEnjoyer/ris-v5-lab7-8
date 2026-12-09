using System.ComponentModel.DataAnnotations;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Dtos;

public record BrandDto(int Id, string Name, string Country, int ModelsCount);

public record BrandRequest(
    [property: Required(ErrorMessage = "Поле обязательно"), StringLength(50, MinimumLength = 2, ErrorMessage = "Длина от {2} до {1} символов")] string Name,
    [property: Required(ErrorMessage = "Поле обязательно"), StringLength(50, ErrorMessage = "Не длиннее {1} символов")] string Country);

public record CarModelDto(int Id, int BrandId, string Brand, string Name, string BodyType, int Year,
                          decimal Price, int InStock, IReadOnlyList<string> Features);

public record CarModelRequest(
    [property: Range(1, int.MaxValue, ErrorMessage = "Укажите марку")] int BrandId,
    [property: Required(ErrorMessage = "Поле обязательно"), StringLength(80, MinimumLength = 1, ErrorMessage = "Длина от {2} до {1} символов")] string Name,
    BodyType BodyType,
    [property: Range(2000, 2030, ErrorMessage = "Значение от {1} до {2}")] int Year,
    [property: Range(1000, 10_000_000, ErrorMessage = "Значение от {1} до {2}")] decimal Price,
    [property: Range(0, 1000, ErrorMessage = "Значение от {1} до {2}")] int InStock,
    IReadOnlyList<int>? FeatureIds);

/// <summary>
/// Параметры фильтрации, сортировки и пагинации каталога (из строки запроса).
/// </summary>
public record CarModelQuery(int? BrandId, BodyType? BodyType, decimal? MinPrice, decimal? MaxPrice, bool? InStockOnly,
                            string? Search, string? SortBy, bool Desc = false, int Page = 1, int PageSize = 10);
