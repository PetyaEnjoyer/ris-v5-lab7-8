namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Три одинаковых класса, зарегистрированных с разным временем жизни,
/// чтобы показать различие Singleton / Scoped / Transient.
/// </summary>
public class OperationId
{
    public Guid Value { get; } = Guid.NewGuid();
}

public class SingletonOperation : OperationId;
public class ScopedOperation : OperationId;
public class TransientOperation : OperationId;
