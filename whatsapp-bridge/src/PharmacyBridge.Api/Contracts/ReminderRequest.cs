using System.ComponentModel.DataAnnotations;

namespace PharmacyBridge.Contracts;

/// <summary>
/// The body the pharmacy system posts. It carries exactly the five fields the bridge needs;
/// anything else the pharmacy system knows stays there.
/// </summary>
public sealed class ReminderRequest
{
    [Required]
    [MaxLength(200)]
    public string PatientName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Dose { get; set; } = string.Empty;

    [Required]
    public DateTime NextReminderTime { get; set; }

    /// <summary>Optional key of the schedule in the pharmacy system, for de-duplication.</summary>
    [MaxLength(80)]
    public string? SourceScheduleId { get; set; }
}
