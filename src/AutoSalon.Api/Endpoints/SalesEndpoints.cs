using System.Security.Claims;
using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Security;
using AutoSalon.Api.Services;

namespace AutoSalon.Api.Endpoints;

public static class SalesEndpoints
{
    public static void MapSalesEndpoints(this IEndpointRouteBuilder app)
    {
        var clients = app.MapGroup("/api/clients").WithTags("Clients");
        clients.MapGet("/", async (string? search, int? page, int? pageSize, IClientService service) =>
                   TypedResults.Ok(await service.GetPageAsync(search, page ?? 1, pageSize ?? 10)))
               .RequireAuthorization(Policies.Manager);
        clients.MapGet("/{id:int}", async (int id, IClientService service) => TypedResults.Ok(await service.GetAsync(id)))
               .RequireAuthorization(Policies.Manager);
        // Клиент видит и меняет только свою карточку: id берётся из токена, а не из URL
        clients.MapGet("/me", async (ClaimsPrincipal user, IClientService service) =>
                   TypedResults.Ok(await service.GetAsync(user.ClientId())))
               .RequireAuthorization(Policies.Client);
        clients.MapPut("/me", async (ClientUpdateRequest request, ClaimsPrincipal user, IClientService service) =>
                   TypedResults.Ok(await service.UpdateContactsAsync(user.ClientId(), request)))
               .Validate<ClientUpdateRequest>().RequireAuthorization(Policies.Client);

        var sales = app.MapGroup("/api/sales").WithTags("Sales").RequireAuthorization();
        sales.MapGet("/", async ([AsParameters] SaleQuery query, ISalesService service) => TypedResults.Ok(await service.QueryAsync(query)))
             .RequireAuthorization(Policies.Manager);
        sales.MapGet("/my", async (ClaimsPrincipal user, ISalesService service, int page = 1, int pageSize = 10) =>
                 TypedResults.Ok(await service.QueryAsync(new SaleQuery(null, null, user.ClientId(), null, page, pageSize))))
             .RequireAuthorization(Policies.Client);
        sales.MapGet("/{id:int}", async (int id, ISalesService service) => TypedResults.Ok(await service.GetAsync(id)))
             .RequireAuthorization(Policies.Manager);
        sales.MapPost("/", async (SaleRequest request, ISalesService service) =>
             {
                 var sale = await service.CreateAsync(request);
                 return TypedResults.Created($"/api/sales/{sale.Id}", sale);
             })
             .Validate<SaleRequest>().RequireAuthorization(Policies.Manager);
        sales.MapDelete("/{id:int}", async (int id, ISalesService service) =>
             {
                 await service.DeleteAsync(id);
                 return TypedResults.NoContent();
             })
             .RequireAuthorization(Policies.Manager);

        app.MapGet("/api/reports/summary", async (ISalesService service) => TypedResults.Ok(await service.GetSummaryAsync()))
           .WithTags("Reports").RequireAuthorization(Policies.Manager);
    }

    private static int ClientId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(JwtTokenService.ClientIdClaim), out var id)
            ? id
            : throw new BusinessRuleException("С учётной записью не связана карточка клиента");
}
