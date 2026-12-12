using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Shifts.Commands.HandoverShift;

public sealed class HandoverShiftCommandHandler : ICommandHandler<HandoverShiftCommand, ShiftHandoverDto>
{
    private readonly IShiftRepository _shifts;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public HandoverShiftCommandHandler(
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

    public async Task<Result<ShiftHandoverDto>> HandleAsync(
        HandoverShiftCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لتسليم الدرج.");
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

        var canHandOver = shift.OpenedBy == userId ||
                          _currentUser.Role is UserRole.Administrator or UserRole.Supervisor;

        if (!canHandOver)
        {
            return Error.Forbidden("لا يمكنك تسليم وردية فتحها مستخدم آخر.");
        }

        if (ShiftHandoverPolicy.ValidateCountedCash(command.CountedCash) is { } cashError)
        {
            return cashError;
        }

        if (ShiftHandoverPolicy.ValidateReceiver(command.ToUserId, shift.OpenedBy) is { } receiverError)
        {
            return receiverError;
        }

        var receiver = await _users.FindByIdAsync(command.ToUserId, cancellationToken);

        if (receiver is null)
        {
            return Error.Validation("toUserId", "المستخدم المستلم غير موجود.");
        }

        if (!receiver.IsActive)
        {
            return Error.Validation("toUserId", "حساب المستخدم المستلم موقوف.");
        }

        var receiverShift = await _shifts.GetOpenShiftForUserAsync(receiver.Id, cancellationToken);

        if (ShiftHandoverPolicy.ValidateReceiverIsFree(receiverShift is not null) is { } busyError)
        {
            return busyError;
        }

        var now = _clock.UtcNow;
        var totals = await _shifts.GetTotalsAsync(shift.Id, cancellationToken);
        var expected = shift.OpeningCash + totals.DrawerNet;

        shift.ClosedAt = now;
        shift.ExpectedCash = expected;
        shift.CountedCash = command.CountedCash;
        shift.Difference = command.CountedCash - expected;
        shift.HandedOverTo = receiver.Id;

        // The counted drawer is what the next employee starts with, so the float is continuous and the
        // difference stays on the shift that produced it.
        var next = new Shift
        {
            OpenedBy = receiver.Id,
            OpenedAt = now,
            OpeningCash = command.CountedCash
        };

        _shifts.Add(next);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var opener = await _users.FindByIdAsync(shift.OpenedBy, cancellationToken);

        var closed = new ShiftSummaryDto(
            new ShiftDto(
                shift.Id,
                shift.OpenedBy,
                opener?.Employee?.FullName ?? opener?.UserName ?? string.Empty,
                shift.OpenedAt,
                shift.OpeningCash,
                shift.ClosedAt,
                shift.ExpectedCash,
                shift.CountedCash,
                shift.Difference,
                false),
            totals.SalesCount,
            totals.SalesTotal,
            totals.CashSales,
            totals.NonCashSales,
            expected,
            command.CountedCash,
            shift.Difference ?? 0m);

        var opened = new ShiftDto(
            next.Id,
            next.OpenedBy,
            receiver.Employee?.FullName ?? receiver.UserName,
            next.OpenedAt,
            next.OpeningCash,
            null,
            null,
            null,
            null,
            true);

        return new ShiftHandoverDto(closed, opened);
    }
}
