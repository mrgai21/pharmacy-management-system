using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShiftTotals;

/// <summary>The running totals of one shift, so the counter knows what to expect before counting.</summary>
public sealed record GetShiftTotalsQuery(int ShiftId) : IQuery<ShiftTotalsDto>;
