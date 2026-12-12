using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A row of the purchases table, projected straight from the invoice.</summary>
public sealed record PurchaseListRow(
    int Id,
    string? SupplierInvoiceNo,
    string SupplierName,
    DateTime InvoiceDate,
    string BranchName,
    string UserName,
    PurchaseInvoiceStatus Status,
    decimal TotalCost,
    int LineCount);

public sealed record PurchaseSearchCriteria(string? Search, int Page, int PageSize, int? SupplierId = null);

/// <summary>Persistence for purchase invoices and their stock batches.</summary>
public interface IPurchaseRepository
{
    Task<PagedResult<PurchaseListRow>> SearchAsync(
        PurchaseSearchCriteria criteria,
        CancellationToken cancellationToken);

    Task<PurchaseInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>The invoice with its lines, tracked, for a handler that is about to change it.</summary>
    Task<PurchaseInvoice?> GetForUpdateAsync(int id, CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(int branchId, CancellationToken cancellationToken);

    /// <summary>Next supplier-facing number when the user leaves it blank, in the PO-yyyyMMdd-NNNN pattern.</summary>
    Task<string> NextInvoiceNumberAsync(DateTime date, CancellationToken cancellationToken);

    void Add(PurchaseInvoice invoice);

    void Remove(PurchaseInvoice invoice);
}
