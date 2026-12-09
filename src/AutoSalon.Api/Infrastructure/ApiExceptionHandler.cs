using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Глобальная обработка исключений: единый формат ошибок ProblemDetails (RFC 7807).
/// </summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger, IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Ресурс не найден"),
            ConflictException => (StatusCodes.Status409Conflict, "Конфликт данных"),
            BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, "Нарушено бизнес-правило"),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Некорректный запрос"),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера")
        };
        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Необработанное исключение при {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            logger.LogWarning("{Title}: {Message}", title, exception.Message);

        context.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == 500 ? "Произошла ошибка, подробности в журнале сервера" : exception.Message
            }
        });
    }
}
