using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class SalesRepository : ISalesRepository
{
    private const string InvoicePrefix = "INV-";

    private readonly PharmacyDbContext _db;

    public SalesRepository(PharmacyDbContext db) => _db = db;

    public async Task<string> NextInvoiceNumberAsync(DateTime date, CancellationToken cancellationToken)
    {
        var prefix = $"{InvoicePrefix}{date:yyyyMMdd}-";

        var lastNumber = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceNo.StartsWith(prefix))
            .OrderByDescending(invoice => invoice.InvoiceNo)
            .Select(invoice => invoice.InvoiceNo)
            .FirstOrDefaultAsync(cancellationToken);

        var next = 1;

        if (lastNumber is not null && int.TryParse(lastNumber.AsSpan(prefix.Length), out var parsed))
        {
            next = parsed + 1;
        }

        return $"{prefix}{next:D4}";
    }

    public Task<SalesInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.SalesInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Customer)
            .Include(invoice => invoice.User)
                .ThenInclude(user => user!.Employee)
            .Include(invoice => invoice.Branch)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.Item)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.Prescription)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.StockAllocations)
                    .ThenInclude(allocation => allocation.InventoryStock)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.SalesReturnItems)
            .FirstOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);

    public async Task<PagedResult<SalesListRow>> SearchAsync(
        SalesSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = BuildFilteredQuery(criteria.From, criteria.To, criteria.PaymentType, criteria.Search);

        var total = await query.CountAsync(cancellationToken);

        // Projection only: the customer name, the cashier name and the line count come from the
        // query itself, so the invoice is never materialised with its lines.
        var rows = await query
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .ThenByDescending(invoice => invoice.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Select(invoice => new SalesListRow(
                invoice.Id,
                invoice.InvoiceNo,
                invoice.InvoiceDate,
                invoice.Customer != null ? invoice.Customer.FullName : null,
                invoice.User!.Employee != null ? invoice.User.Employee.FullName : invoice.User.UserName,
                invoice.PaymentType,
                invoice.TotalAmount,
                invoice.Discount,
                invoice.Items.Count,
                invoice.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<SalesListRow>(rows, criteria.Page, criteria.PageSize, total);
    }

    public async Task<SalesSummaryTotals> GetSummaryAsync(
        DateTime? from,
        DateTime? to,
        PaymentType? paymentType,
        string? search,
        CancellationToken cancellationToken)
    {
        // One round trip: count and sum together instead of two queries.
        var row = await BuildFilteredQuery(from, to, paymentType, search)
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Count = group.Count(),
                Total = group.Sum(invoice => invoice.TotalAmount)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? new SalesSummaryTotals(0, 0m) : new SalesSummaryTotals(row.Count, row.Total);
    }

    public Task<bool> IsPrescriptionUsedAsync(int prescriptionId, CancellationToken cancellationToken) =>
        _db.SalesInvoiceItems.AnyAsync(item => item.PrescriptionId == prescriptionId, cancellationToken);

    public void Add(SalesInvoice invoice) => _db.SalesInvoices.Add(invoice);

    private IQueryable<SalesInvoice> BuildFilteredQuery(
        DateTime? from,
        DateTime? to,
        PaymentType? paymentType,
        string? search)
    {
        var query = _db.SalesInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Customer)
            .Include(invoice => invoice.User)
                .ThenInclude(user => user!.Employee)
            .AsQueryable();

        if (from is { } fromDate)
        {
            var start = fromDate.Date;
            query = query.Where(invoice => invoice.InvoiceDate >= start);
        }

        if (to is { } toDate)
        {
            var end = toDate.Date.AddDays(1);
            query = query.Where(invoice => invoice.InvoiceDate < end);
        }

        if (paymentType is { } type)
        {
            query = query.Where(invoice => invoice.PaymentType == type);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(invoice =>
                invoice.InvoiceNo.Contains(term) ||
                (invoice.Customer != null && invoice.Customer.FullName.Contains(term)));
        }

        return query;
    }
}
