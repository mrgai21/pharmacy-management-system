using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.MedicationPlans;

/// <summary>A patient's medication plan as the list shows it.</summary>
public sealed record MedicationPlanDto(
    int Id,
    int CustomerId,
    string CustomerName,
    string? CustomerPhone,
    int ItemId,
    string ItemName,
    DateTime StartDate,
    DateTime EndDate,
    TimeSpan FirstDoseTime,
    int DosesPerDay,
    decimal? IntervalHours,
    decimal DoseAmount,
    DoseUnit DoseUnit,
    string DoseUnitLabel,
    string? Notes,
    bool IsActive,
    int ReminderCount,
    string DoseLabel);

/// <summary>What happened when a plan's reminders were handed to the bridge.</summary>
public sealed record ReminderDispatchDto(
    int PlanId,
    int Planned,
    int Sent,
    int Failed,
    IReadOnlyList<string> Failures);
