using Serilog;

namespace WorkerService;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    private static readonly Serilog.ILogger SerilogLogger = Log.ForContext<Worker>();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                //logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                SerilogLogger.Information("Worker running at: {time}", DateTimeOffset.Now);
            }

            await Task.Delay(1000, stoppingToken);
        }
    }
}
