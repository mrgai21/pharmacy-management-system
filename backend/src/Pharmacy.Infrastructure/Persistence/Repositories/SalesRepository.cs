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
            .FirstOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);

    public async Task<PagedResult<SalesInvoice>> SearchAsync(
        SalesSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = _db.SalesInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Customer)
            .Include(invoice => invoice.User)
                .ThenInclude(user => user!.Employee)
            .Include(invoice => invoice.Items)
            .AsQueryable();

        if (criteria.From is { } from)
        {
            var start = from.Date;
            query = query.Where(invoice => invoice.InvoiceDate >= start);
        }

        if (criteria.To is { } to)
        {
            var end = to.Date.AddDays(1);
            query = query.Where(invoice => invoice.InvoiceDate < end);
        }

        if (criteria.PaymentType is { } paymentType)
        {
            query = query.Where(invoice => invoice.PaymentType == paymentType);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var term = criteria.Search.Trim();
            query = query.Where(invoice =>
                invoice.InvoiceNo.Contains(term) ||
                (invoice.Customer != null && invoice.Customer.FullName.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);

        var invoices = await query
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .ThenByDescending(invoice => invoice.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<SalesInvoice>(invoices, criteria.Page, criteria.PageSize, total);
    }

    public async Task<SalesSummaryTotals> GetSummaryAsync(
        DateTime? from,
        DateTime? to,
        PaymentType? paymentType,
        string? search,
        CancellationToken cancellationToken)
    {
        var query = BuildFilteredQuery(from, to, paymentType, search);

        var count = await query.CountAsync(cancellationToken);
        var total = await query.SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;

        return new SalesSummaryTotals(count, total);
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
        var query = _db.SalesInvoices.AsNoTracking().AsQueryable();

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
