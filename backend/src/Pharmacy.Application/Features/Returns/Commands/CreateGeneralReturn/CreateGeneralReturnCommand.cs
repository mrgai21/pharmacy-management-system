using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Returns.Commands.CreateGeneralReturn;

/// <summary>
/// Items taken back without an invoice (FR-8). The receiver reads the retail price and the expiry off
/// the box, the pharmacy's discount on that price gives the cost, and the difference between what is
/// returned and what the customer takes instead is the net balance settled at the till.
/// </summary>
public sealed record CreateGeneralReturnCommand(
    IReadOnlyList<GeneralReturnLineInput> Lines,
    int? ExchangeInvoiceId,
    bool Settled) : ICommand<GeneralReturnDto>;
