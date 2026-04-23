using Application.Abstract;
using Application.Services;
using Microsoft.Extensions.Options;
using task.Options;

namespace task;

public class Worker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TerminalImportOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IServiceScopeFactory scopeFactory,
        IOptions<TerminalImportOptions> options,
        TimeProvider timeProvider,
        ILogger<Worker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nowUtc = _timeProvider.GetUtcNow();
            var nextRunUtc = GetNextRunUtc(nowUtc, _options.DailyRunTimeUtc);
            var delay = nextRunUtc - nowUtc;
            
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }
            
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var importService = scope.ServiceProvider.GetRequiredService<ITerminalImportService>();

                _logger.LogInformation("Запуск ежедневного импорта терминалов");
                await importService.ImportAsync(stoppingToken);
                _logger.LogInformation("Ежедневный импорт терминалов завершён");
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка во время выполнения ежедневного импорта");
            }
        }
    }
    
    private static DateTimeOffset GetNextRunUtc(DateTimeOffset nowUtc, TimeOnly runTimeUtc)
    {
        var candidate = new DateTimeOffset(
            nowUtc.Year,
            nowUtc.Month,
            nowUtc.Day,
            runTimeUtc.Hour,
            runTimeUtc.Minute,
            runTimeUtc.Second,
            TimeSpan.Zero);

        return candidate > nowUtc ? candidate : candidate.AddDays(1);
    }
}