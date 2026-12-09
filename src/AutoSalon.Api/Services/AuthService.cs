using AutoSalon.Api.Dtos;
using AutoSalon.Api.Infrastructure;
using AutoSalon.Api.Repositories;
using AutoSalon.Api.Security;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Services;

public interface IAuthService
{
    Task<TokenResponse?> LoginAsync(LoginRequest request);
    Task<TokenResponse> RegisterClientAsync(RegisterRequest request);
}

public class AuthService(IUserRepository users, IClientRepository clients, IPasswordHasher hasher,
                         ITokenService tokens, ILogger<AuthService> logger) : IAuthService
{
    public async Task<TokenResponse?> LoginAsync(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Неудачная попытка входа для {Email}", request.Email);
            return null;
        }
        var (token, expires) = tokens.Create(user);
        logger.LogInformation("Пользователь {Email} вошёл с ролью {Role}", user.Email, user.Role);
        return new TokenResponse(token, expires, user.Role.ToString());
    }

    /// <summary>
    /// Самостоятельная регистрация покупателя: создаются карточка клиента и учётная запись с ролью Client.
    /// </summary>
    public async Task<TokenResponse> RegisterClientAsync(RegisterRequest request)
    {
        if (await users.EmailExistsAsync(request.Email))
            throw new ConflictException($"Пользователь {request.Email} уже зарегистрирован");
        if (await clients.PhoneExistsAsync(request.Phone))
            throw new ConflictException($"Клиент с телефоном {request.Phone} уже есть в базе");

        var user = new User
        {
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = hasher.Hash(request.Password),
            Role = UserRole.Client,
            Client = new Client { FullName = request.FullName, Phone = request.Phone, Email = request.Email, RegisteredAt = DateTime.Now }
        };
        users.Add(user);
        await users.SaveChangesAsync();
        logger.LogInformation("Зарегистрирован клиент {Email} (ClientId={ClientId})", user.Email, user.ClientId);
        var (token, expires) = tokens.Create(user);
        return new TokenResponse(token, expires, user.Role.ToString());
    }
}
