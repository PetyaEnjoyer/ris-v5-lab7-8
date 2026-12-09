namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Имена политик авторизации.
/// </summary>
public static class Policies
{
    public const string Manager = "ManagerOnly";
    public const string Client = "ClientOnly";
}
