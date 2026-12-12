namespace PharmacyBridge.Models;

/// <summary>Where a reminder is in its life.</summary>
public enum ReminderStatus
{
    Pending = 0,
    Sent = 1,
    Failed = 2,
    Abandoned = 3
}

/// <summary>
/// The only patient data this service ever receives: a name, a phone number, a medicine, a dose and
/// the time the next reminder is due. Nothing else from the pharmacy system is copied here.
/// </summary>
public class PatientReminder
{
    public int Id { get; set; }

    /// <summary>
    /// Identifier of the schedule in the pharmacy system. Used to recognise a reminder that was
    /// already accepted, so a repeated synchronisation does not send the same dose twice.
    /// </summary>
    public string? SourceScheduleId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    /// <summary>Phone number in international format, digits only or with a leading +.</summary>
    public string PhoneNumber { get; set; } = string.Empty;

    public string MedicineName { get; set; } = string.Empty;

    public string Dose { get; set; } = string.Empty;

    public DateTime NextReminderTime { get; set; }

    public ReminderStatus Status { get; set; } = ReminderStatus.Pending;

    public int AttemptCount { get; set; }

    public DateTime? LastAttemptAtUtc { get; set; }

    /// <summary>Do not try again before this time; set after a failed send so retries back off.</summary>
    public DateTime? NextAttemptAfterUtc { get; set; }

    public DateTime? SentAtUtc { get; set; }

    public string? ProviderMessageId { get; set; }

    public string? LastError { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
