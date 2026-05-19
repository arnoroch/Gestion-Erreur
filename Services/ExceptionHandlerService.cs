using System.Collections.Concurrent;

namespace BlazorClaude.Services;

public class ExceptionLogEntry
{
    public DateTime OccurredAt { get; init; } = DateTime.Now;
    public string Message { get; init; } = string.Empty;
    public string? StackTrace { get; init; }
    public string ExceptionType { get; init; } = string.Empty;
    public string? Source { get; init; }
}

public class ExceptionHandlerService
{
    private readonly ILogger<ExceptionHandlerService> _logger;
    private readonly ConcurrentQueue<ExceptionLogEntry> _recentExceptions = new();
    private const int MaxEntries = 50;

    public event Action? OnExceptionLogged;

    public IReadOnlyCollection<ExceptionLogEntry> RecentExceptions => _recentExceptions.ToArray();

    public ExceptionHandlerService(ILogger<ExceptionHandlerService> logger)
    {
        _logger = logger;
    }

    public void LogException(Exception exception, string? source = null)
    {
        _logger.LogError(exception, "Exception interceptée depuis {Source}", source ?? "inconnu");

        var entry = new ExceptionLogEntry
        {
            Message = exception.Message,
            StackTrace = exception.StackTrace,
            ExceptionType = exception.GetType().Name,
            Source = source
        };

        _recentExceptions.Enqueue(entry);

        while (_recentExceptions.Count > MaxEntries)
            _recentExceptions.TryDequeue(out _);

        OnExceptionLogged?.Invoke();
    }

    public void ClearLog() => _recentExceptions.Clear();
}
