using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Sufficit.Asterisk.Manager;
using Sufficit.Asterisk.Manager.Connection;

internal sealed class ReconnectorLog : ILoggerProvider, ILogger
{
    private readonly ConcurrentQueue<(LogLevel Level, string Message)> _entries = new();

    public ILogger CreateLogger(string categoryName) =>
        categoryName == typeof(ConnectionReconnector).FullName || categoryName == typeof(AsteriskManagerProvider).FullName
            ? this : NullLogger.Instance;

    public bool Contains(LogLevel level, string text) =>
        _entries.Any(e => e.Level == level && e.Message.Contains(text, StringComparison.OrdinalIgnoreCase));

    public bool HasWarnings => _entries.Any(e => e.Level >= LogLevel.Warning);
    public void Clear() => _entries.Clear();
    public bool IsEnabled(LogLevel logLevel) => true;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error,
        Func<TState, Exception?, string> format) => _entries.Enqueue((level, format(state, error)));
    public void Dispose() { }
}
