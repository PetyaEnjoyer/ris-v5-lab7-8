using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoSalon.Data.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AutoSalon.Api.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) Create(User user);
}

/// <summary>
/// Выпуск JWT. В токен кладутся id пользователя, e-mail, роль и (для клиента) id карточки клиента.
/// </summary>
public class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    public const string ClientIdClaim = "client_id";
    public const string RoleClaim = "role";

    public (string Token, DateTime ExpiresAt) Create(User user)
    {
        var jwt = options.Value;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(RoleClaim, user.Role.ToString())
        };
        if (user.ClientId is { } clientId)
            claims.Add(new Claim(ClientIdClaim, clientId.ToString()));

        var expires = DateTime.UtcNow.AddMinutes(jwt.ExpiresMinutes);
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, expires: expires, signingCredentials: credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
