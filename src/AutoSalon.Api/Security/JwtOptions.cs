namespace AutoSalon.Api.Security;

/// <summary>
/// Настройки JWT из секции "Jwt" конфигурации (IOptions&lt;JwtOptions&gt;).
/// Key в appsettings.json не хранится: он берётся из user-secrets или переменной окружения Jwt__Key.
/// </summary>
public class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "AutoSalon.Api";
    public string Audience { get; set; } = "AutoSalon.Clients";
    public int ExpiresMinutes { get; set; } = 60;
    public string Key { get; set; } = "";
}
