using Retention.Infrastructure.Persistence;

namespace Retention.Api.Services;

internal sealed class CustomerStatusWorker(
    IServiceScopeFactory scopes, ILogger<CustomerStatusWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nextRun = DateTime.UtcNow.Date.AddDays(1);
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
                await db.RefreshCustomerStatusesAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Customer status refresh failed. Retrying in one minute.");
                nextRun = DateTime.UtcNow.AddMinutes(1);
            }

            var delay = nextRun - DateTime.UtcNow;
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, stoppingToken);
        }
    }
}
