using Microsoft.Extensions.Options;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Reports.Commands.ShareFinancialReport;

namespace Pharmacy.Api.BackgroundServices;

/// <summary>How often the pharmacy pushes the owner's copy, and whether it does it at all.</summary>
public sealed class OwnerSyncSettings
{
    public const string SectionName = "OwnerSync";

    public bool Enabled { get; set; } = true;

    /// <summary>How long to wait between attempts. A failed attempt simply waits for the next one.</summary>
    public int PollSeconds { get; set; } = 600;
}

/// <summary>
/// Keeps the owner's online copy current the way a messaging app does: it tries on its own, and when the
/// line is down it waits and tries again. The copy is the pharmacy's whole state, not a stream of events,
/// so the newest attempt is always the one worth sending: once the connection is back, the owner sees the
/// numbers as they are, not a backlog of old ones.
/// </summary>
public sealed class OwnerReportSyncWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly IOptions<OwnerSyncSettings> _settings;
    private readonly ILogger<OwnerReportSyncWorker> _logger;

    private bool _reportedOffline;

    public OwnerReportSyncWorker(
        IServiceScopeFactory scopes,
        IOptions<OwnerSyncSettings> settings,
        ILogger<OwnerReportSyncWorker> logger)
    {
        _scopes = scopes;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Value.Enabled)
        {
            _logger.LogInformation("The owner report sync is switched off in configuration.");
            return;
        }

        var interval = TimeSpan.FromSeconds(Math.Clamp(_settings.Value.PollSeconds, 5, 86_400));

        // A short pause first, so startup and seeding are finished before the first upload.
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            await PushOnceAsync(stoppingToken);
            await Task.Delay(interval, stoppingToken);
        }
    }

    private async Task PushOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopes.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();

            var result = await sender.SendAsync(new ShareFinancialReportCommand(null), cancellationToken);

            if (result.IsSuccess)
            {
                if (_reportedOffline)
                {
                    _logger.LogInformation("The owner's copy is online again.");
                    _reportedOffline = false;
                }

                return;
            }

            // No line, or the service is not reachable: wait for the next attempt instead of failing.
            if (!_reportedOffline)
            {
                _logger.LogWarning("The owner's copy could not be sent now. Will retry on the next round.");
                _reportedOffline = true;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "The owner report sync failed this round; it will try again.");
        }
    }
}
