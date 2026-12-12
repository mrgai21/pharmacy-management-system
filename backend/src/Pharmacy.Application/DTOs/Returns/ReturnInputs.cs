using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Returns;

/// <summary>One line the customer is bringing back, against the invoice line it came from.</summary>
public sealed record SalesReturnLineInput(
    int SalesInvoiceItemId,
    decimal Quantity,
    bool Restock);

/// <summary>
/// One item taken back without an invoice: the retail price, the discount the pharmacy gives on it,
/// and the expiry the receiver reads off the box.
/// </summary>
public sealed record GeneralReturnLineInput(
    int ItemId,
    ItemUnit Unit,
    decimal Quantity,
    decimal RetailPrice,
    decimal DiscountPercent,
    DateTime ExpiryDate,
    bool AddToStock,
    string? Batch);
