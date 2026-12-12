namespace Pharmacy.Application.Common.Abstractions;

/// <summary>
/// One reminder the pharmacy asks the WhatsApp bridge to send. It carries only what the message needs:
/// the patient, the phone, the medicine, the dose and the moment. Everything else stays in the pharmacy.
/// </summary>
public sealed record MedicationReminder(
    string PatientName,
    string PhoneNumber,
    string MedicineName,
    string Dose,
    DateTime NextReminderTime,
    string SourceScheduleId);

public sealed record MedicationReminderResult(bool Accepted, string? Message);

/// <summary>The online intermediary that turns a reminder into a WhatsApp message.</summary>
public interface IMedicationReminderSender
{
    Task<MedicationReminderResult> SendAsync(MedicationReminder reminder, CancellationToken cancellationToken);
}
