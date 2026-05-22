using ApacheVpnWebHook.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ApacheVpnWebHook.Application.BackgroundServices;

public class TelegramUpdateBackgroundService(
    ILogger<TelegramUpdateBackgroundService> logger,
    ITelegramUpdateQueue queue,
    IServiceScopeFactory scopeFactory)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Telegram background worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var update = await queue.DequeueAsync(stoppingToken);

                using var scope = scopeFactory.CreateScope();

                var dispatcher =
                    scope.ServiceProvider
                        .GetRequiredService<ITelegramUpdateDispatcher>();

                await dispatcher.DispatchAsync(update);
            }
            catch (Exception exception)
            {
                logger.LogError(exception,
                    "Error occurred while processing telegram update");
            }
        }

        logger.LogInformation("Telegram background worker stopped");
    }
}