namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Исключения бизнес-логики; ApiExceptionHandler превращает их в ответы ProblemDetails.
/// </summary>
public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);

public class BusinessRuleException(string message) : Exception(message);
