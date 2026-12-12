using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.Commands.CloseShift;

/// <summary>
/// Closes a shift with the cash actually counted in the drawer. The expected figure is computed from
/// the opening float plus the drawer's cash movements, and the difference is recorded.
/// </summary>
public sealed record CloseShiftCommand(int ShiftId, decimal CountedCash) : ICommand<ShiftSummaryDto>;
