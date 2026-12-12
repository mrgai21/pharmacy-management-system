using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.GetCurrentShift;

/// <summary>The caller's open shift, or null when they have none.</summary>
public sealed record GetCurrentShiftQuery : IQuery<ShiftDto?>;
