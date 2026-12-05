using System.IO;
using Microsoft.Extensions.Logging;

namespace BankingSystem.Wpf.Infrastructure;

public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly string path;
    private readonly object gate = new();

    public FileLoggerProvider(string path)
    {
        this.path = path;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
    }

    public ILogger CreateLogger(string categoryName) => new FileLogger(this, categoryName);
    public void Dispose() { }

    private sealed class FileLogger(FileLoggerProvider owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information && logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) { return; }
            string line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} [{logLevel}] {category}: {formatter(state, exception)}";
            if (exception is not null) { line += $" | {exception.GetType().Name}: {exception.Message}"; }
            lock (owner.gate)
            {
                try { File.AppendAllText(owner.path, line + Environment.NewLine); }
                catch (IOException) { System.Diagnostics.Debug.WriteLine(line); }
                catch (UnauthorizedAccessException) { System.Diagnostics.Debug.WriteLine(line); }
            }
        }
    }
}

