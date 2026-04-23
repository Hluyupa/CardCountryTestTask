using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;

namespace task.Logging;

public class UtcConsoleFormatter : ConsoleFormatter, IDisposable
{
    private UtcConsoleFormatterOptions _options;
    private readonly IDisposable? _optionsReloadToken;
    
    public UtcConsoleFormatter(IOptionsMonitor<UtcConsoleFormatterOptions> options) : base("utc-custom")
    {
        _options = options.CurrentValue;
        _optionsReloadToken = options.OnChange(updatedOptions => _options = updatedOptions);
    }

    public override void Write<TState>(
        in LogEntry<TState> logEntry,
        IExternalScopeProvider? scopeProvider,
        TextWriter textWriter)
    {
        var message = logEntry.Formatter?.Invoke(logEntry.State, logEntry.Exception);

        if (string.IsNullOrEmpty(message) && logEntry.Exception is null)
        {
            return;
        }

        var timestamp = (_options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now).ToString(_options.TimestampFormat ?? "yyyy-MM-ddTHH:mm:ss.fffZ");

        var level = GetLevel(logEntry.LogLevel);

        textWriter.Write(timestamp);
        textWriter.Write(' ');
        textWriter.Write(level);
        textWriter.Write(": ");

        if (!string.IsNullOrEmpty(message))
        {
            textWriter.Write(message);
        }

        if (logEntry.Exception is not null)
        {
            if (!string.IsNullOrEmpty(message))
            {
                textWriter.Write(' ');
            }

            textWriter.Write(logEntry.Exception);
        }

        textWriter.WriteLine();
    }

    private static string GetLevel(LogLevel logLevel)
    {
        return logLevel switch
        {
            LogLevel.Trace => "TRACE",
            LogLevel.Debug => "DEBUG",
            LogLevel.Information => "INFO",
            LogLevel.Warning => "WARN",
            LogLevel.Error => "ERROR",
            LogLevel.Critical => "CRITICAL",
            LogLevel.None => "NONE",
            _ => "INFO"
        };
    }
    
    public void Dispose()
    {
        _optionsReloadToken?.Dispose();
    }
}