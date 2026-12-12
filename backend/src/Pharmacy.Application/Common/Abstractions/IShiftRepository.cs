using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>What a shift's sales and drawer movements add up to.</summary>
public sealed record ShiftTotals(
    int SalesCount,
    decimal SalesTotal,
    decimal CashSales,
    decimal NonCashSales,
    decimal DrawerNet);

/// <summary>Persistence for register shifts and their cash drawer movements.</summary>
public interface IShiftRepository
{
    Task<Shift?> GetOpenShiftForUserAsync(int userId, CancellationToken cancellationToken);

    Task<Shift?> GetByIdAsync(int shiftId, CancellationToken cancellationToken);

    Task<ShiftTotals> GetTotalsAsync(int shiftId, CancellationToken cancellationToken);

    void Add(Shift shift);

    void AddCashDrawerTransaction(CashDrawerTransaction transaction);
}
