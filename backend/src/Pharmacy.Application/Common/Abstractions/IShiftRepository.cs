using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>What a shift's sales and drawer movements add up to.</summary>
public sealed record ShiftTotals(
    int SalesCount,
    decimal SalesTotal,
    decimal CashSales,
    decimal NonCashSales,
    decimal DrawerNet);

/// <summary>A row of the shift history: who held the drawer, what it should have held, and to whom it went.</summary>
public sealed record ShiftListRow(
    int Id,
    int OpenedBy,
    string OpenedByName,
    DateTime OpenedAt,
    DateTime? ClosedAt,
    decimal OpeningCash,
    decimal? ExpectedCash,
    decimal? CountedCash,
    decimal? Difference,
    string? HandedOverToName,
    int SalesCount,
    decimal SalesTotal);

/// <summary>Persistence for register shifts and their cash drawer movements.</summary>
public interface IShiftRepository
{
    Task<Shift?> GetOpenShiftForUserAsync(int userId, CancellationToken cancellationToken);

    Task<Shift?> GetByIdAsync(int shiftId, CancellationToken cancellationToken);

    Task<ShiftTotals> GetTotalsAsync(int shiftId, CancellationToken cancellationToken);

    /// <summary>Shifts that were closed between two moments, for the drawer figures in a report.</summary>
    Task<IReadOnlyList<Shift>> GetClosedAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<PagedResult<ShiftListRow>> SearchAsync(int page, int pageSize, CancellationToken cancellationToken);

    void Add(Shift shift);

    void AddCashDrawerTransaction(CashDrawerTransaction transaction);
}
