using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Purchases;

namespace Pharmacy.Application.Features.Purchases.Commands.UpdatePurchasePrices;

/// <summary>One line whose selling price the pharmacist changed on the purchase screen.</summary>
public sealed record UpdatePriceLineInput(int LineId, decimal SellPrice);

/// <summary>
/// Changes the selling price of lines on an invoice the pharmacy already received. The point of sale
/// charges the price on the item's latest purchase line, so editing the newest invoice is what moves the
/// price the counter sees.
/// </summary>
public sealed record UpdatePurchasePricesCommand(
    int InvoiceId,
    IReadOnlyList<UpdatePriceLineInput> Lines) : ICommand<PurchaseDto>;
