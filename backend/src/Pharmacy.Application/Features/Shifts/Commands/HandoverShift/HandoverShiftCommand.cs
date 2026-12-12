using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.Commands.HandoverShift;

/// <summary>
/// Closes the current employee's shift with a counted drawer and opens the next employee's shift with
/// that same count as its opening float, in one step (FR-6).
/// </summary>
public sealed record HandoverShiftCommand(
    int ShiftId,
    decimal CountedCash,
    int ToUserId) : ICommand<ShiftHandoverDto>;
