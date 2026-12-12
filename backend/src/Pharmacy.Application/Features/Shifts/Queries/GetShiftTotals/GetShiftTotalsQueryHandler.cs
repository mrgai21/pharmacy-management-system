using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShiftTotals;

public sealed class GetShiftTotalsQueryHandler : IQueryHandler<GetShiftTotalsQuery, ShiftTotalsDto>
{
    private readonly IShiftRepository _shifts;

    public GetShiftTotalsQueryHandler(IShiftRepository shifts) => _shifts = shifts;

    public async Task<Result<ShiftTotalsDto>> HandleAsync(
        GetShiftTotalsQuery query,
        CancellationToken cancellationToken)
    {
        var shift = await _shifts.GetByIdAsync(query.ShiftId, cancellationToken);

        if (shift is null)
        {
            return Error.NotFound($"لا توجد وردية بالرقم {query.ShiftId}.");
        }

        var totals = await _shifts.GetTotalsAsync(shift.Id, cancellationToken);

        return new ShiftTotalsDto(
            shift.Id,
            shift.OpeningCash,
            totals.SalesCount,
            totals.SalesTotal,
            totals.CashSales,
            totals.NonCashSales,
            totals.DrawerNet,
            shift.OpeningCash + totals.DrawerNet);
    }
}
