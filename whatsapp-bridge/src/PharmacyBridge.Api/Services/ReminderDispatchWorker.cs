using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PharmacyBridge.Data;
using PharmacyBridge.Models;

namespace PharmacyBridge.Services;

public sealed class ReminderWorkerSettings
{
    public const string SectionName = "ReminderWorker";

    public bool Enabled { get; set; } = true;

    /// <summary>How often the worker looks for due reminders.</summary>
    public int PollIntervalSeconds { get; set; } = 30;

    public int BatchSize { get; set; } = 20;

    /// <summary>How many times one reminder may be attempted before it is abandoned.</summary>
    public int MaxAttempts { get; set; } = 3;

    /// <summary>Minutes to wait after a failed attempt before trying again.</summary>
    public int RetryDelayMinutes { get; set; } = 5;
}

/// <summary>
/// Sends every reminder whose time has come. Runs in the background so the API stays responsive,
/// and keeps going after a provider error: a failure is recorded and retried a few times rather
/// than lost.
/// </summary>
public sealed class ReminderDispatchWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IWhatsAppSender _sender;
    private readonly ReminderWorkerSettings _settings;
    private readonly ILogger<ReminderDispatchWorker> _logger;

    public ReminderDispatchWorker(
        IServiceScopeFactory scopeFactory,
        IWhatsAppSender sender,
        IOptions<ReminderWorkerSettings> settings,
        ILogger<ReminderDispatchWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _sender = sender;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation("Reminder worker is disabled by configuration.");
            return;
        }

        _logger.LogInformation(
            "Reminder worker started with the {Sender} sender; checking every {Interval} seconds.",
            _sender.Name,
            _settings.PollIntervalSeconds);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(Math.Max(5, _settings.PollIntervalSeconds)));

        do
        {
            try
            {
                await DispatchDueRemindersAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Reminder dispatch cycle failed.");
            }
        }
        while (await SafeWaitAsync(timer, stoppingToken));
    }

    private async Task DispatchDueRemindersAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BridgeDbContext>();

        var now = DateTime.UtcNow;

        var due = await db.Reminders
            .Where(r => r.Status == ReminderStatus.Pending &&
                        r.NextReminderTime <= now &&
                        (r.NextAttemptAfterUtc == null || r.NextAttemptAfterUtc <= now))
            .OrderBy(r => r.NextReminderTime)
            .Take(_settings.BatchSize)
            .ToListAsync(cancellationToken);

        if (due.Count == 0)
        {
            return;
        }

        foreach (var reminder in due)
        {
            var result = await _sender.SendReminderAsync(reminder, cancellationToken);

            reminder.AttemptCount++;
            reminder.LastAttemptAtUtc = now;

            if (result.Success)
            {
                reminder.Status = ReminderStatus.Sent;
                reminder.SentAtUtc = now;
                reminder.ProviderMessageId = result.ProviderMessageId;
                reminder.LastError = null;
            }
            else
            {
                reminder.LastError = result.Error;
                reminder.Status = reminder.AttemptCount >= _settings.MaxAttempts
                    ? ReminderStatus.Abandoned
                    : ReminderStatus.Pending;
                reminder.NextAttemptAfterUtc = now.AddMinutes(_settings.RetryDelayMinutes);

                _logger.LogWarning(
                    "Reminder {Id} failed (attempt {Attempt}/{Max}): {Error}",
                    reminder.Id,
                    reminder.AttemptCount,
                    _settings.MaxAttempts,
                    result.Error);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task<bool> SafeWaitAsync(PeriodicTimer timer, CancellationToken cancellationToken)
    {
        try
        {
            return await timer.WaitForNextTickAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}
