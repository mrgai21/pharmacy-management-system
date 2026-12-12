using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.MedicationPlans.Commands.SendMedicationPlanReminders;

public sealed class SendMedicationPlanRemindersCommandHandler
    : ICommandHandler<SendMedicationPlanRemindersCommand, ReminderDispatchDto>
{
    private readonly IMedicationPlanRepository _plans;
    private readonly IMedicationReminderSender _reminders;

    public SendMedicationPlanRemindersCommandHandler(
        IMedicationPlanRepository plans,
        IMedicationReminderSender reminders)
    {
        _plans = plans;
        _reminders = reminders;
    }

    public async Task<Result<ReminderDispatchDto>> HandleAsync(
        SendMedicationPlanRemindersCommand command,
        CancellationToken cancellationToken)
    {
        var plan = await _plans.GetByIdAsync(command.PlanId, cancellationToken);

        if (plan is null)
        {
            return Error.NotFound("لا توجد خطة دواء بهذا الرقم.");
        }

        if (string.IsNullOrWhiteSpace(plan.Customer?.Phone))
        {
            return Error.Validation("customer", "لا يوجد رقم هاتف للمريض، ولا يمكن إرسال تذكير بدونه.");
        }

        var times = MedicationSchedule.DoseTimes(
            plan.StartDate,
            plan.EndDate,
            plan.FirstDoseTime,
            plan.DosesPerDay,
            plan.IntervalHours);

        if (times.Count == 0)
        {
            return Error.Validation("plan", "هذه الخطة لا تنتج أي جرعة.");
        }

        var failures = new List<string>();
        var sent = 0;

        foreach (var time in times)
        {
            var result = await _reminders.SendAsync(
                new MedicationReminder(
                    plan.Customer!.FullName,
                    plan.Customer.Phone!,
                    plan.Item?.NameAr ?? "دواء",
                    MedicationPlanMappings.DoseLabel(plan),
                    time,
                    $"plan-{plan.Id}-{time:yyyyMMdd-HHmm}"),
                cancellationToken);

            if (result.Accepted)
            {
                sent++;
            }
            else
            {
                failures.Add($"{time:yyyy-MM-dd HH:mm}: {result.Message ?? "تعذر الإرسال."}");
            }
        }

        return new ReminderDispatchDto(plan.Id, times.Count, sent, failures.Count, failures);
    }
}
