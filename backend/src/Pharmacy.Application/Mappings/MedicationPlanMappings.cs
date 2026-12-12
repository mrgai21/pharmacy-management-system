using Pharmacy.Application.DTOs.MedicationPlans;
using Pharmacy.Application.Features.MedicationPlans;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class MedicationPlanMappings
{
    public static MedicationPlanDto ToDto(this MedicationPlan plan) => new(
        plan.Id,
        plan.CustomerId,
        plan.Customer?.FullName ?? string.Empty,
        plan.Customer?.Phone,
        plan.ItemId,
        plan.Item?.NameAr ?? string.Empty,
        plan.StartDate,
        plan.EndDate,
        plan.FirstDoseTime,
        plan.DosesPerDay,
        plan.IntervalHours,
        plan.DoseAmount,
        plan.DoseUnit,
        plan.DoseUnit.ToArabic(),
        plan.Notes,
        plan.IsActive,
        MedicationSchedule.DoseTimes(
            plan.StartDate,
            plan.EndDate,
            plan.FirstDoseTime,
            plan.DosesPerDay,
            plan.IntervalHours).Count,
        DoseLabel(plan));

    public static string DoseLabel(MedicationPlan plan)
    {
        var amount = plan.DoseAmount == decimal.Truncate(plan.DoseAmount)
            ? decimal.Truncate(plan.DoseAmount).ToString("0")
            : plan.DoseAmount.ToString("0.##");

        return $"{amount} {plan.DoseUnit.ToArabic()}";
    }
}
