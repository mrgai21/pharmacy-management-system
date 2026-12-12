using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using PharmacyBridge.Models;

namespace PharmacyBridge.Services;

/// <summary>
/// The real WhatsApp Business Cloud API sender. It is wired in only when
/// WhatsApp:Provider is "CloudApi", and it refuses to start without a phone number id and an access
/// token. No credentials are committed: supply them through user-secrets or environment variables.
///
/// The message uses an approved template (default "medication_reminder") with three body
/// parameters: patient name, medicine and dose. A template is required because the pharmacy is
/// starting the conversation, and WhatsApp only allows free-form text inside a 24-hour customer
/// service window.
/// </summary>
public sealed class WhatsAppCloudApiSender : IWhatsAppSender
{
    private readonly HttpClient _httpClient;
    private readonly WhatsAppSettings _settings;
    private readonly ILogger<WhatsAppCloudApiSender> _logger;

    public WhatsAppCloudApiSender(
        HttpClient httpClient,
        IOptions<WhatsAppSettings> settings,
        ILogger<WhatsAppCloudApiSender> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;

        if (string.IsNullOrWhiteSpace(_settings.PhoneNumberId) || string.IsNullOrWhiteSpace(_settings.AccessToken))
        {
            throw new InvalidOperationException(
                "WhatsApp:Provider is CloudApi but WhatsApp:PhoneNumberId or WhatsApp:AccessToken is missing. " +
                "Set them with user-secrets (WhatsApp:AccessToken) or environment variables (WhatsApp__AccessToken).");
        }

        _httpClient.BaseAddress ??= new Uri("https://graph.facebook.com/");
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.RequestTimeoutSeconds);
    }

    public string Name => "CloudApi";

    public async Task<WhatsAppSendResult> SendReminderAsync(
        PatientReminder reminder,
        CancellationToken cancellationToken)
    {
        var url = $"{_settings.ApiVersion}/{_settings.PhoneNumberId}/messages";

        var payload = new
        {
            messaging_product = "whatsapp",
            to = NormalisePhone(reminder.PhoneNumber),
            type = "template",
            template = new
            {
                name = _settings.TemplateName,
                language = new { code = _settings.TemplateLanguage },
                components = new[]
                {
                    new
                    {
                        type = "body",
                        parameters = new[]
                        {
                            new { type = "text", text = reminder.PatientName },
                            new { type = "text", text = reminder.MedicineName },
                            new { type = "text", text = reminder.Dose }
                        }
                    }
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(payload)
        };

        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _settings.AccessToken);

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("WhatsApp Cloud API rejected a reminder: {Status} {Body}", (int)response.StatusCode, body);
                return new WhatsAppSendResult(false, null, $"HTTP {(int)response.StatusCode}: {body}");
            }

            var messageId = ReadFirstMessageId(body);

            return new WhatsAppSendResult(true, messageId, null);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(exception, "WhatsApp Cloud API call failed.");
            return new WhatsAppSendResult(false, null, exception.Message);
        }
    }

    /// <summary>WhatsApp expects digits only, with the country code and no plus sign.</summary>
    private static string NormalisePhone(string phoneNumber) =>
        new(phoneNumber.Where(char.IsDigit).ToArray());

    private static string? ReadFirstMessageId(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);

            if (document.RootElement.TryGetProperty("messages", out var messages) &&
                messages.ValueKind == JsonValueKind.Array &&
                messages.GetArrayLength() > 0)
            {
                return messages[0].TryGetProperty("id", out var id) ? id.GetString() : null;
            }
        }
        catch (JsonException)
        {
            // A success response we cannot parse is still a success; the id is only for tracing.
        }

        return null;
    }
}
