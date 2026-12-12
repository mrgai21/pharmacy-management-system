using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.TradeIns;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.TradeIns.Commands.CreateTradeIn;

/// <summary>One medicine the patient hands over.</summary>
public sealed record TradeInIncomingInput(
    int ItemId,
    ItemUnit Unit,
    decimal Quantity,
    DateTime ExpDate,
    string? Batch,
    decimal AgreedUnitPrice);

/// <summary>One medicine the patient takes from the shelf.</summary>
public sealed record TradeInOutgoingInput(
    int ItemId,
    ItemUnit Unit,
    decimal Quantity,
    decimal UnitPrice);

/// <summary>
/// An exchange in one step: the incoming medicines go into stock as batches and the outgoing ones leave it
/// through a sales invoice. Both sides are written together, so a failure leaves nothing half-done.
/// </summary>
public sealed record CreateTradeInCommand(
    int? CustomerId,
    string? Notes,
    IReadOnlyList<TradeInIncomingInput> Incoming,
    IReadOnlyList<TradeInOutgoingInput> Outgoing) : ICommand<TradeInDto>;
