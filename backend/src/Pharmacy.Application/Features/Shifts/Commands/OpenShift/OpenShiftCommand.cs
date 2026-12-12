using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.Commands.OpenShift;

/// <summary>Opens the cashier's shift with the float that is physically in the drawer.</summary>
public sealed record OpenShiftCommand(decimal OpeningCash) : ICommand<ShiftDto>;
