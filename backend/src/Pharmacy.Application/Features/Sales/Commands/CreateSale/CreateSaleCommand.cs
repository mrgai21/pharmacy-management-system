using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.Commands.CreateSale;

/// <summary>One line the till sends: an item, the unit it is sold in, the quantity and the price.</summary>
public sealed record SaleLineInput(
    int ItemId,
    ItemUnit Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Discount,
    int? PrescriptionId);

/// <summary>
/// Records a sale against the cashier's open shift. Stock is taken first-expiry-first-out and the
/// invoice is refused as a whole if any line cannot be covered, needs a prescription it does not
/// have, or gives more discount than the cashier may give.
/// </summary>
public sealed record CreateSaleCommand(
    int? CustomerId,
    PaymentType PaymentType,
    decimal InvoiceDiscount,
    decimal? PaidAmount,
    IReadOnlyList<SaleLineInput> Lines) : ICommand<SaleDto>;
