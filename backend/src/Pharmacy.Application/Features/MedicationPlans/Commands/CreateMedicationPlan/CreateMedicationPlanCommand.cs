using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.MedicationPlans;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.MedicationPlans.Commands.CreateMedicationPlan;

/// <summary>
/// A patient's medication schedule: which medicine, how much per dose, how often, and for how long.
/// The times themselves are computed from these fields, not stored one by one.
/// </summary>
public sealed record CreateMedicationPlanCommand(
    int CustomerId,
    int ItemId,
    DateTime StartDate,
    DateTime EndDate,
    TimeSpan FirstDoseTime,
    int DosesPerDay,
    decimal? IntervalHours,
    decimal DoseAmount,
    DoseUnit DoseUnit,
    string? Notes) : ICommand<MedicationPlanDto>;
