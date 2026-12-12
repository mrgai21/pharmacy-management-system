namespace Pharmacy.Application.Features.Shifts;

public sealed record ShiftDto(
    int Id,
    int OpenedBy,
    string OpenedByName,
    DateTime OpenedAt,
    decimal OpeningCash,
    DateTime? ClosedAt,
    decimal? ExpectedCash,
    decimal? CountedCash,
    decimal? Difference,
    bool IsOpen);

/// <summary>The closing report: what the drawer should hold, what it held, and the gap.</summary>
public sealed record ShiftSummaryDto(
    ShiftDto Shift,
    int SalesCount,
    decimal SalesTotal,
    decimal CashSales,
    decimal NonCashSales,
    decimal ExpectedCash,
    decimal CountedCash,
    decimal Difference);
