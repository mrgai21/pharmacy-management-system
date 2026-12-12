using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

public sealed record SalesSearchCriteria(
    DateTime? From,
    DateTime? To,
    PaymentType? PaymentType,
    string? Search,
    int Page,
    int PageSize);

/// <summary>Totals for the sales screen's summary cards.</summary>
public sealed record SalesSummaryTotals(int SalesCount, decimal TotalAmount)
{
    public decimal AverageSale => SalesCount == 0 ? 0m : Math.Round(TotalAmount / SalesCount, 2);
}

/// <summary>
/// A row of the sales history table. Read straight from a projection, so listing sales never loads
/// the invoice with all of its lines.
/// </summary>
public sealed record SalesListRow(
    int Id,
    string InvoiceNo,
    DateTime InvoiceDate,
    string? CustomerName,
    string CashierName,
    PaymentType PaymentType,
    decimal TotalAmount,
    decimal Discount,
    int ItemCount,
    SalesInvoiceStatus? Status);

/// <summary>Persistence for sales invoices.</summary>
public interface ISalesRepository
{
    /// <summary>Next invoice number for the given day, in the INV-yyyyMMdd-NNNN pattern.</summary>
    Task<string> NextInvoiceNumberAsync(DateTime date, CancellationToken cancellationToken);

    Task<SalesInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<SalesListRow>> SearchAsync(SalesSearchCriteria criteria, CancellationToken cancellationToken);

    /// <summary>Count and total for the same filters as <see cref="SearchAsync"/>, across all pages.</summary>
    Task<SalesSummaryTotals> GetSummaryAsync(
        DateTime? from,
        DateTime? to,
        PaymentType? paymentType,
        string? search,
        CancellationToken cancellationToken);

    /// <summary>True when a prescription is already attached to a sale line.</summary>
    Task<bool> IsPrescriptionUsedAsync(int prescriptionId, CancellationToken cancellationToken);

    void Add(SalesInvoice invoice);
}
