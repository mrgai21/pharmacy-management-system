using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.MedicationPlans.Commands.CreateMedicationPlan;

public sealed class CreateMedicationPlanCommandHandler
    : ICommandHandler<CreateMedicationPlanCommand, MedicationPlanDto>
{
    private readonly IMedicationPlanRepository _plans;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreateMedicationPlanCommandHandler(
        IMedicationPlanRepository plans,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _plans = plans;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<MedicationPlanDto>> HandleAsync(
        CreateMedicationPlanCommand command,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        var customer = await _plans.GetCustomerAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            errors["customerId"] = ["المريض غير موجود."];
        }
        else if (string.IsNullOrWhiteSpace(customer.Phone))
        {
            errors["customerId"] = ["لا يوجد رقم هاتف للمريض، ولا يمكن إرسال تذكير بدونه."];
        }

        if (await _plans.GetItemAsync(command.ItemId, cancellationToken) is null)
        {
            errors["itemId"] = ["الصنف غير موجود."];
        }

        if (command.EndDate.Date < command.StartDate.Date)
        {
            errors["endDate"] = ["تاريخ النهاية قبل تاريخ البداية."];
        }

        if (command.DosesPerDay <= 0 && command.IntervalHours is not > 0)
        {
            errors["dosesPerDay"] = ["حدد عدد الجرعات في اليوم أو عدد الساعات بينها."];
        }

        if (command.DoseAmount <= 0)
        {
            errors["doseAmount"] = ["كمية الجرعة يجب أن تكون أكبر من صفر."];
        }

        if (MedicationSchedule.DoseTimes(
                command.StartDate,
                command.EndDate,
                command.FirstDoseTime,
                command.DosesPerDay,
                command.IntervalHours).Count == 0)
        {
            errors["firstDoseTime"] = ["هذه الخطة لا تنتج أي جرعة. راجع المواعيد."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var now = _clock.UtcNow;

        var plan = new MedicationPlan
        {
            CustomerId = command.CustomerId,
            ItemId = command.ItemId,
            UserId = _currentUser.UserId ?? 0,
            Date = now,
            StartDate = command.StartDate.Date,
            EndDate = command.EndDate.Date,
            FirstDoseTime = command.FirstDoseTime,
            DosesPerDay = command.DosesPerDay,
            IntervalHours = command.IntervalHours,
            DoseAmount = command.DoseAmount,
            DoseUnit = command.DoseUnit,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim(),
            IsActive = true
        };

        _plans.Add(plan);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _plans.GetByIdAsync(plan.Id, cancellationToken);

        return (saved ?? plan).ToDto();
    }
}
