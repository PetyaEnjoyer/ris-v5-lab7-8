using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Фильтр конечной точки: проверяет DTO по атрибутам DataAnnotations
/// и при ошибках возвращает 400 с ValidationProblemDetails (аналог ModelState в MVC).
/// </summary>
public class ValidationFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var dto = context.Arguments.OfType<T>().FirstOrDefault();
        if (dto is null)
            return TypedResults.Problem("Тело запроса отсутствует", statusCode: StatusCodes.Status400BadRequest);

        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true))
        {
            var errors = results
                .SelectMany(r => r.MemberNames.DefaultIfEmpty("").Select(m => (Member: m, r.ErrorMessage)))
                .GroupBy(x => x.Member)
                .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage ?? "Некорректное значение").ToArray());
            return TypedResults.ValidationProblem(errors, title: "Ошибка валидации");
        }
        return await next(context);
    }
}

public static class ValidationExtensions
{
    public static RouteHandlerBuilder Validate<T>(this RouteHandlerBuilder builder) where T : class =>
        builder.AddEndpointFilter<ValidationFilter<T>>().ProducesValidationProblem();
}
