using AutoSalon.Api.Infrastructure;

namespace AutoSalon.Api.Endpoints;

public static class DiagnosticsEndpoints
{
    public static void MapDiagnosticsEndpoints(this IEndpointRouteBuilder app)
    {
        // Одна и та же зависимость запрашивается дважды в пределах запроса:
        // Singleton — один объект на всё приложение, Scoped — один на запрос, Transient — новый при каждом запросе к DI.
        app.MapGet("/api/diagnostics/lifetimes", (IServiceProvider sp,
                SingletonOperation singleton, ScopedOperation scoped, TransientOperation transient) => new
            {
                singleton = new[] { singleton.Value, sp.GetRequiredService<SingletonOperation>().Value },
                scoped = new[] { scoped.Value, sp.GetRequiredService<ScopedOperation>().Value },
                transient = new[] { transient.Value, sp.GetRequiredService<TransientOperation>().Value }
            })
           .WithTags("Diagnostics").AllowAnonymous();

        app.MapGet("/api/health", () => TypedResults.Ok(new { status = "ok", time = DateTime.Now })).WithTags("Diagnostics").AllowAnonymous();
    }
}
