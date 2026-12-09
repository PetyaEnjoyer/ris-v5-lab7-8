using System.ComponentModel.DataAnnotations;

namespace AutoSalon.Api.Dtos;

public record LoginRequest(
    [property: Required(ErrorMessage = "Поле обязательно"), EmailAddress(ErrorMessage = "Некорректный e-mail")] string Email,
    [property: Required(ErrorMessage = "Поле обязательно")] string Password);

public record RegisterRequest(
    [property: Required(ErrorMessage = "Поле обязательно"), StringLength(100, MinimumLength = 5, ErrorMessage = "Длина от {2} до {1} символов")] string FullName,
    [property: Required(ErrorMessage = "Поле обязательно"), RegularExpression(@"^\+375(25|29|33|44)\d{7}$", ErrorMessage = "Телефон в формате +375XXXXXXXXX")] string Phone,
    [property: Required(ErrorMessage = "Поле обязательно"), EmailAddress(ErrorMessage = "Некорректный e-mail")] string Email,
    [property: Required(ErrorMessage = "Поле обязательно"), StringLength(64, MinimumLength = 8, ErrorMessage = "Пароль от 8 до 64 символов")] string Password);

public record TokenResponse(string AccessToken, DateTime ExpiresAt, string Role);
