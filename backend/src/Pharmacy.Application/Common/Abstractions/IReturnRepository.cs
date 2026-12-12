using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A row of the sales-returns table.</summary>
public sealed record SalesReturnListRow(
    int Id,
    string InvoiceNo,
    DateTime Date,
    string? CustomerName,
    string UserName,
    decimal RefundAmount,
    int LineCount);

/// <summary>A row of the general-returns table.</summary>
public sealed record GeneralReturnListRow(
    int Id,
    DateTime Date,
    string UserName,
    decimal NetBalance,
    bool Settled,
    int LineCount,
    decimal TotalValue);

/// <summary>Persistence for the two kinds of return.</summary>
public interface IReturnRepository
{
    /// <summary>
    /// The invoice a return is being taken against, tracked with its lines, the batches each line took
    /// from, and those batches themselves: the return puts quantity back into them.
    /// </summary>
    Task<SalesInvoice?> GetInvoiceForReturnAsync(int invoiceId, CancellationToken cancellationToken);

    /// <summary>Base units already returned for each sale line of one invoice, keyed by line id.</summary>
    Task<IReadOnlyDictionary<int, decimal>> GetReturnedQuantitiesAsync(
        int invoiceId,
        CancellationToken cancellationToken);

    Task<PagedResult<SalesReturnListRow>> SearchSalesReturnsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<SalesReturn?> GetSalesReturnAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<GeneralReturnListRow>> SearchGeneralReturnsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<GeneralReturn?> GetGeneralReturnAsync(int id, CancellationToken cancellationToken);

    void Add(SalesReturn salesReturn);

    void Add(GeneralReturn generalReturn);
}
