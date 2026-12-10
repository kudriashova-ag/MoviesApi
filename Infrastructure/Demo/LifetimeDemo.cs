namespace MoviesApi.Infractructure.Demo;

public interface IOperation
{
    string OperationId { get; }
}

// Три «порожні» інтерфейси лише для того, щоб зареєструвати один клас трьома способами.
public interface ITransientOperation : IOperation { }
public interface IScopedOperation : IOperation { }
public interface ISingletonOperation : IOperation { }

public sealed class Operation : ITransientOperation, IScopedOperation, ISingletonOperation
{
    // Номер з'являється в момент створення об'єкта. Новий об'єкт → новий номер.
    public string OperationId { get; } = Guid.NewGuid().ToString("N")[..6];
}

// Другий «споживач» тих самих залежностей. Контролер отримує Operation напряму,
// а OperationReporter — теж через свій конструктор. Чи дістанеться їм ОДИН і той самий об'єкт?
public sealed class OperationReporter
{
    public OperationReporter(
    ITransientOperation transient,
    IScopedOperation scoped,
    ISingletonOperation singleton)
    {
        Transient = transient.OperationId;
        Scoped = scoped.OperationId;
        Singleton = singleton.OperationId;
    }

    public string Transient { get; }
    public string Scoped { get; }
    public string Singleton { get; }
}

/// <summary>Номери одного життєвого циклу: у контролері, у сервісі-«споживачі» і чи це той самий об'єкт.</summary>
public sealed record LifetimeIds(string InController, string InReporter, bool SameObject);

/// <summary>Результат демо: номери для Transient, Scoped і Singleton.</summary>
public sealed record LifetimesReport(LifetimeIds Transient, LifetimeIds Scoped, LifetimeIds Singleton);

