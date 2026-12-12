using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Shifts.Commands.CloseShift;

public sealed class CloseShiftCommandHandler : ICommandHandler<CloseShiftCommand, ShiftSummaryDto>
{
    private readonly IShiftRepository _shifts;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public CloseShiftCommandHandler(
        IShiftRepository shifts,
        IUserRepository users,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock)
    {
        _shifts = shifts;
        _users = users;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Result<ShiftSummaryDto>> HandleAsync(
        CloseShiftCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لإغلاق وردية.");
        }

        var shift = await _shifts.GetByIdAsync(command.ShiftId, cancellationToken);

        if (shift is null)
        {
            return Error.NotFound($"لا توجد وردية بالرقم {command.ShiftId}.");
        }

        if (shift.ClosedAt is not null)
        {
            return Error.Conflict("هذه الوردية مغلقة بالفعل.");
        }

        var canClose = shift.OpenedBy == userId ||
                       _currentUser.Role is UserRole.Administrator or UserRole.Supervisor;

        if (!canClose)
        {
            return Error.Forbidden("لا يمكنك إغلاق وردية فتحها مستخدم آخر.");
        }

        if (command.CountedCash < 0)
        {
            return Error.Validation("countedCash", "النقدية المعدودة لا يمكن أن تكون سالبة.");
        }

        var totals = await _shifts.GetTotalsAsync(shift.Id, cancellationToken);
        var expected = shift.OpeningCash + totals.DrawerNet;

        shift.ClosedAt = _clock.UtcNow;
        shift.ExpectedCash = expected;
        shift.CountedCash = command.CountedCash;
        shift.Difference = command.CountedCash - expected;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _users.FindByIdAsync(shift.OpenedBy, cancellationToken);

        var dto = new ShiftDto(
            shift.Id,
            shift.OpenedBy,
            user?.Employee?.FullName ?? user?.UserName ?? string.Empty,
            shift.OpenedAt,
            shift.OpeningCash,
            shift.ClosedAt,
            shift.ExpectedCash,
            shift.CountedCash,
            shift.Difference,
            false);

        return new ShiftSummaryDto(
            dto,
            totals.SalesCount,
            totals.SalesTotal,
            totals.CashSales,
            totals.NonCashSales,
            expected,
            command.CountedCash,
            command.CountedCash - expected);
    }
}
