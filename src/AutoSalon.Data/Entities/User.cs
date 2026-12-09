using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Data.Entities;

public enum UserRole
{
    Manager,
    Client
}

/// <summary>
/// Учётная запись для входа в API. Пароль хранится только в виде хеша.
/// У пользователя с ролью Client есть связанная карточка клиента (один-к-одному).
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required, MaxLength(200)]
    public string PasswordHash { get; set; } = null!;

    public UserRole Role { get; set; }

    public int? ClientId { get; set; }
    public Client? Client { get; set; }
}
