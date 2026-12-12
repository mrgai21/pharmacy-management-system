using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Purchases.Commands.CreatePurchase;

/// <summary>
/// Records a supplier invoice and puts its lines into stock. Each line becomes one batch, so the
/// expiry date the receiver typed is the one first-expiry-first-out will use.
/// </summary>
public sealed record CreatePurchaseCommand(
    int SupplierId,
    int BranchId,
    string? SupplierInvoiceNo,
    DateTime? InvoiceDate,
    string? Notes,
    decimal Discount,
    decimal Expenses,
    decimal Tax,
    bool SaveAsDraft,
    IReadOnlyList<PurchaseLineInput> Lines) : ICommand<PurchaseDto>;
