using System.Text;
using System.Text.Json.Serialization;
using AutoSalon.Api.Endpoints;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Repositories;
using AutoSalon.Api.Security;
using AutoSalon.Api.Services;
using AutoSalon.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------- Конфигурация ----------
// Источники по порядку приоритета: appsettings.json → appsettings.{Environment}.json → user-secrets (Development) → переменные окружения
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.Section))
    .Validate(o => Encoding.UTF8.GetByteCount(o.Key) >= 32,
              "Не задан секрет Jwt:Key (минимум 32 байта). Задайте его: dotnet user-secrets set Jwt:Key <ключ> или переменная окружения Jwt__Key")
    .ValidateOnStart();
var jwt = builder.Configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();

// ---------- Сервисы (DI) ----------
builder.Services.AddDbContext<AutoSalonDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("AutoSalon")));                // Scoped: один контекст на запрос

builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ICarModelRepository, CarModelRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddSingleton<ITokenService, JwtTokenService>();       // без состояния — один экземпляр
builder.Services.AddTransient<IPasswordHasher, Pbkdf2PasswordHasher>(); // лёгкий объект — новый при каждом запросе

builder.Services.AddSingleton<SingletonOperation>();
builder.Services.AddScoped<ScopedOperation>();
builder.Services.AddTransient<TransientOperation>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ---------- Аутентификация и авторизация ----------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // имена claim как в токене (email, role, client_id)
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            RoleClaimType = JwtTokenService.RoleClaim,
            NameClaimType = "email"
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.Manager, p => p.RequireRole("Manager"))
    .AddPolicy(Policies.Client, p => p.RequireRole("Client").RequireClaim(JwtTokenService.ClientIdClaim));

// ---------- CORS: разрешённые источники берутся из конфигурации (понадобится Blazor-клиенту) ----------
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

// ---------- Swagger / OpenAPI с кнопкой Authorize для JWT ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "AutoSalon API", Version = "v1", Description = "REST API автосалона (ЛР 7–8)" });
    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Вставьте токен из /api/auth/login",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", scheme);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = [] });
});

var app = builder.Build();

// ---------- Подготовка БД: миграции и начальные данные ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AutoSalonDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
    UserSeeder.Seed(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher>());
}

// ---------- Конвейер middleware (порядок важен) ----------
app.UseExceptionHandler();                    // 1. перехват исключений из всех следующих звеньев
app.UseStatusCodePages();                     // 2. тело ProblemDetails для пустых ответов 401/403/404
app.UseMiddleware<RequestTimingMiddleware>(); // 3. журнал и время каждого запроса
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();                         // 4. документация только в среде разработки
    app.UseSwaggerUI();
}
app.UseCors("Frontend");                      // 5. CORS — до аутентификации
app.UseAuthentication();                      // 6. кто пользователь (разбор JWT)
app.UseAuthorization();                       // 7. что ему можно (роли и политики)

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapAuthEndpoints();
app.MapCatalogEndpoints();
app.MapSalesEndpoints();
app.MapDiagnosticsEndpoints();

app.Run();

// Нужен для интеграционных тестов (WebApplicationFactory<Program>)
public partial class Program;
