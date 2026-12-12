using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Reminders;

/// <summary>
/// Posts one reminder to the bridge. A failure is reported back instead of thrown, so one patient's
/// problem does not stop the rest of a plan from being scheduled.
/// </summary>
public sealed class WhatsAppBridgeReminderSender : IMedicationReminderSender
{
    private const string KeyHeader = "X-Api-Key";

    private readonly HttpClient _http;
    private readonly WhatsAppBridgeSettings _settings;
    private readonly ILogger<WhatsAppBridgeReminderSender> _logger;

    public WhatsAppBridgeReminderSender(
        HttpClient http,
        IOptions<WhatsAppBridgeSettings> settings,
        ILogger<WhatsAppBridgeReminderSender> logger)
    {
        _http = http;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<MedicationReminderResult> SendAsync(
        MedicationReminder reminder,
        CancellationToken cancellationToken)
    {
        var body = new
        {
            patientName = reminder.PatientName,
            phoneNumber = reminder.PhoneNumber,
            medicineName = reminder.MedicineName,
            dose = reminder.Dose,
            nextReminderTime = reminder.NextReminderTime,
            sourceScheduleId = reminder.SourceScheduleId
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/reminders")
        {
            Content = JsonContent.Create(body)
        };

        if (!string.IsNullOrWhiteSpace(_settings.ApiKey))
        {
            request.Headers.Add(KeyHeader, _settings.ApiKey);
        }

        try
        {
            using var response = await _http.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return new MedicationReminderResult(true, null);
            }

            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogWarning(
                "The bridge refused a reminder for {Patient}: {Status} {Body}",
                reminder.PatientName,
                (int)response.StatusCode,
                text);

            return new MedicationReminderResult(
                false,
                (int)response.StatusCode == 401
                    ? "مفتاح الربط غير صحيح."
                    : $"الخدمة رفضت التذكير ({(int)response.StatusCode}).");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(exception, "The bridge did not answer for {Patient}.", reminder.PatientName);
            return new MedicationReminderResult(false, "خدمة الواتساب لا تستجيب.");
        }
    }
}
