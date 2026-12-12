using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Returns.Commands.CreateSalesReturn;

/// <summary>
/// Takes items back against an invoice the customer still holds. Quantities are in the unit the line
/// was sold in; the stock goes back to the batch the sale took it from.
/// </summary>
public sealed record CreateSalesReturnCommand(
    int InvoiceId,
    IReadOnlyList<SalesReturnLineInput> Lines) : ICommand<SalesReturnDto>;
