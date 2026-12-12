using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Shifts.Commands.OpenShift;

public sealed class OpenShiftCommandHandler : ICommandHandler<OpenShiftCommand, ShiftDto>
{
    private readonly IShiftRepository _shifts;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public OpenShiftCommandHandler(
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

    public async Task<Result<ShiftDto>> HandleAsync(OpenShiftCommand command, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لفتح وردية.");
        }

        if (command.OpeningCash < 0)
        {
            return Error.Validation("openingCash", "النقدية الافتتاحية لا يمكن أن تكون سالبة.");
        }

        if (await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken) is { } openShift)
        {
            return Error.Conflict($"لديك وردية مفتوحة بالفعل (رقم {openShift.Id}). أغلقها قبل فتح وردية جديدة.");
        }

        var user = await _users.FindByIdAsync(userId, cancellationToken);

        var shift = new Shift
        {
            OpenedBy = userId,
            OpenedAt = _clock.UtcNow,
            OpeningCash = command.OpeningCash
        };

        _shifts.Add(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ShiftDto(
            shift.Id,
            shift.OpenedBy,
            user?.Employee?.FullName ?? user?.UserName ?? string.Empty,
            shift.OpenedAt,
            shift.OpeningCash,
            null,
            null,
            null,
            null,
            true);
    }
}
