using PharmacyBridge.Models;

namespace PharmacyBridge.Services;

public sealed record WhatsAppSendResult(bool Success, string? ProviderMessageId, string? Error);

/// <summary>
/// Sends one reminder to one patient. The mock implementation logs it; the Cloud API implementation
/// posts to the WhatsApp Business Graph endpoint. The worker only knows this interface.
/// </summary>
public interface IWhatsAppSender
{
    string Name { get; }

    Task<WhatsAppSendResult> SendReminderAsync(PatientReminder reminder, CancellationToken cancellationToken);
}
