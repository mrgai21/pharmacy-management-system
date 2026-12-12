using PharmacyBridge.Models;

namespace PharmacyBridge.Services;

/// <summary>
/// Default sender while no WhatsApp Business credentials exist. It writes what would be sent and
/// reports success, so the whole pipeline can be run and demonstrated end to end.
/// </summary>
public sealed class MockWhatsAppSender : IWhatsAppSender
{
    private readonly ILogger<MockWhatsAppSender> _logger;

    public MockWhatsAppSender(ILogger<MockWhatsAppSender> logger) => _logger = logger;

    public string Name => "Mock";

    public Task<WhatsAppSendResult> SendReminderAsync(PatientReminder reminder, CancellationToken cancellationToken)
    {
        var messageId = $"mock-{Guid.NewGuid():N}";

        _logger.LogInformation(
            "[MOCK WHATSAPP] to {Phone}: تذكير يا {Patient}، معاد {Medicine} - {Dose} الساعة {Time:HH:mm}. (id {MessageId})",
            reminder.PhoneNumber,
            reminder.PatientName,
            reminder.MedicineName,
            reminder.Dose,
            reminder.NextReminderTime,
            messageId);

        return Task.FromResult(new WhatsAppSendResult(true, messageId, null));
    }
}
