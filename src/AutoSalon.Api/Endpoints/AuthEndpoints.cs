using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AutoSalon.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth").AllowAnonymous();

        group.MapPost("/login", async Task<Results<Ok<TokenResponse>, UnauthorizedHttpResult>> (LoginRequest request, IAuthService auth) =>
                await auth.LoginAsync(request) is { } token ? TypedResults.Ok(token) : TypedResults.Unauthorized())
            .Validate<LoginRequest>()
            .WithSummary("Вход: возвращает JWT");

        group.MapPost("/register", async (RegisterRequest request, IAuthService auth) =>
                TypedResults.Created("/api/clients/me", await auth.RegisterClientAsync(request)))
            .Validate<RegisterRequest>()
            .WithSummary("Регистрация покупателя (роль Client)");
    }
}
