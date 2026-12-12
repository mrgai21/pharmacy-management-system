using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Settings;

namespace Pharmacy.Api.Services;

public sealed class InventoryAlertWorker(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<InventoryAlertWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = Math.Clamp(configuration.GetValue("InventoryAlerts:ScanIntervalSeconds", 120), 1, 3600);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(interval));
        do
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var sp = scope.ServiceProvider;
                var settings = sp.GetRequiredService<IReferenceDataRepository>();
                var days = SettingsPolicy.ExpiryDays(await settings.GetSettingAsync(SettingsPolicy.ExpiryAlertDays, stoppingToken));
                await sp.GetRequiredService<IInventoryAlertRepository>().RefreshAsync(
                    sp.GetRequiredService<IDateTimeProvider>().UtcNow, days, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception exception) { logger.LogError(exception, "Could not refresh the inventory alert list."); }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
