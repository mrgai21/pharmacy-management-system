using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShiftReceivers;

/// <summary>The active staff a drawer can be handed to.</summary>
public sealed record GetShiftReceiversQuery : IQuery<IReadOnlyList<ShiftReceiverDto>>;
