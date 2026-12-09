namespace AutoSalon.Api.Dtos;

/// <summary>
/// Страница результатов с метаданными пагинации.
/// </summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
