using System.Diagnostics;

namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Собственный middleware: замеряет время обработки запроса и пишет его в журнал и заголовок ответа.
/// </summary>
public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });
        await next(context);
        logger.LogInformation("{Method} {Path}{Query} -> {Status} за {Elapsed} мс (пользователь: {User})",
            context.Request.Method, context.Request.Path, context.Request.QueryString, context.Response.StatusCode,
            sw.ElapsedMilliseconds, context.User.Identity?.Name ?? context.User.FindFirst("email")?.Value ?? "аноним");
    }
}
