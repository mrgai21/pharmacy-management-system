using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Shifts.Queries.GetCurrentShift;

public sealed class GetCurrentShiftQueryHandler : IQueryHandler<GetCurrentShiftQuery, ShiftDto?>
{
    private readonly IShiftRepository _shifts;
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;

    public GetCurrentShiftQueryHandler(
        IShiftRepository shifts,
        IUserRepository users,
        ICurrentUser currentUser)
    {
        _shifts = shifts;
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<Result<ShiftDto?>> HandleAsync(
        GetCurrentShiftQuery query,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Result<ShiftDto?>.Success(null);
        }

        var shift = await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken);

        if (shift is null)
        {
            return Result<ShiftDto?>.Success(null);
        }

        var user = await _users.FindByIdAsync(shift.OpenedBy, cancellationToken);

        return Result<ShiftDto?>.Success(new ShiftDto(
            shift.Id,
            shift.OpenedBy,
            user?.Employee?.FullName ?? user?.UserName ?? string.Empty,
            shift.OpenedAt,
            shift.OpeningCash,
            shift.ClosedAt,
            shift.ExpectedCash,
            shift.CountedCash,
            shift.Difference,
            shift.ClosedAt is null));
    }
}
