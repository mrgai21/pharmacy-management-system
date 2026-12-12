namespace Pharmacy.Application.DTOs.Shifts;

/// <summary>What a shift's drawer holds right now, before it is counted.</summary>
public sealed record ShiftTotalsDto(
    int ShiftId,
    decimal OpeningCash,
    int SalesCount,
    decimal SalesTotal,
    decimal CashSales,
    decimal NonCashSales,
    decimal DrawerNet,
    decimal ExpectedCash);
