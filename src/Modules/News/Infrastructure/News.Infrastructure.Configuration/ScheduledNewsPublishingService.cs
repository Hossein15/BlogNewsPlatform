using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using News.Application.Contracts;

namespace News.Infrastructure.Configuration;

public sealed class ScheduledNewsPublishingService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<ScheduledNewsPublishingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = serviceScopeFactory.CreateAsyncScope();
                var newsApplicationService = scope.ServiceProvider.GetRequiredService<INewsApplicationService>();
                var publishedCount = await newsApplicationService.PublishScheduledAsync(stoppingToken);

                if (publishedCount > 0)
                    logger.LogInformation("Published {ArticleCount} scheduled news articles.", publishedCount);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while publishing scheduled news articles.");
            }
        }
    }
}
