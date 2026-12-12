using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class ReturnRepository : IReturnRepository
{
    private readonly PharmacyDbContext _db;

    public ReturnRepository(PharmacyDbContext db) => _db = db;

    public Task<SalesInvoice?> GetInvoiceForReturnAsync(int invoiceId, CancellationToken cancellationToken) =>
        _db.SalesInvoices
            .Include(invoice => invoice.Customer)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.Item)
            .Include(invoice => invoice.Items)
                .ThenInclude(item => item.StockAllocations)
                    .ThenInclude(allocation => allocation.InventoryStock)
            .FirstOrDefaultAsync(invoice => invoice.Id == invoiceId, cancellationToken);

    public async Task<IReadOnlyDictionary<int, decimal>> GetReturnedQuantitiesAsync(
        int invoiceId,
        CancellationToken cancellationToken)
    {
        var rows = await _db.SalesReturnItems
            .Where(item => item.SalesReturn.OriginalInvoiceId == invoiceId)
            .GroupBy(item => item.SalesInvoiceItemId)
            .Select(group => new { LineId = group.Key, Quantity = group.Sum(item => item.Quantity) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(row => row.LineId, row => row.Quantity);
    }

    public async Task<PagedResult<SalesReturnListRow>> SearchSalesReturnsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.SalesReturns.AsNoTracking();

        if (search is { Length: > 0 })
        {
            query = query.Where(salesReturn =>
                salesReturn.OriginalInvoice.InvoiceNo.Contains(search) ||
                (salesReturn.OriginalInvoice.Customer != null &&
                 salesReturn.OriginalInvoice.Customer.FullName.Contains(search)));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(salesReturn => salesReturn.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(salesReturn => new SalesReturnListRow(
                salesReturn.Id,
                salesReturn.OriginalInvoice.InvoiceNo,
                salesReturn.Date,
                salesReturn.OriginalInvoice.Customer != null ? salesReturn.OriginalInvoice.Customer.FullName : null,
                salesReturn.User.Employee != null ? salesReturn.User.Employee.FullName : salesReturn.User.UserName,
                salesReturn.RefundAmount,
                salesReturn.Items.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<SalesReturnListRow>(items, page, pageSize, total);
    }

    public Task<SalesReturn?> GetSalesReturnAsync(int id, CancellationToken cancellationToken) =>
        _db.SalesReturns
            .AsNoTracking()
            .Include(salesReturn => salesReturn.OriginalInvoice)
                .ThenInclude(invoice => invoice.Customer)
            .Include(salesReturn => salesReturn.User)
                .ThenInclude(user => user.Employee)
            .Include(salesReturn => salesReturn.Items)
                .ThenInclude(item => item.SalesInvoiceItem)
                    .ThenInclude(line => line.Item)
            .Include(salesReturn => salesReturn.Items)
                .ThenInclude(item => item.Stock)
            .FirstOrDefaultAsync(salesReturn => salesReturn.Id == id, cancellationToken);

    public async Task<PagedResult<GeneralReturnListRow>> SearchGeneralReturnsAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.GeneralReturns.AsNoTracking();

        if (search is { Length: > 0 })
        {
            query = query.Where(generalReturn =>
                generalReturn.Items.Any(item => item.Item.NameAr.Contains(search)));
        }

        var total = await query.CountAsync(cancellationToken);

        var rows = await query
            .OrderByDescending(generalReturn => generalReturn.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(generalReturn => new
            {
                generalReturn.Id,
                generalReturn.Date,
                UserName = generalReturn.User.Employee != null
                    ? generalReturn.User.Employee.FullName
                    : generalReturn.User.UserName,
                generalReturn.NetBalance,
                generalReturn.Settled,
                LineCount = generalReturn.Items.Count,
                TotalValue = generalReturn.Items.Sum(item => item.Quantity * item.CostPerUnit)
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(row => new GeneralReturnListRow(
                row.Id,
                row.Date,
                row.UserName,
                row.NetBalance,
                row.Settled,
                row.LineCount,
                Math.Round(row.TotalValue, 2)))
            .ToList();

        return new PagedResult<GeneralReturnListRow>(items, page, pageSize, total);
    }

    public Task<GeneralReturn?> GetGeneralReturnAsync(int id, CancellationToken cancellationToken) =>
        _db.GeneralReturns
            .AsNoTracking()
            .Include(generalReturn => generalReturn.User)
                .ThenInclude(user => user.Employee)
            .Include(generalReturn => generalReturn.ExchangeInvoice)
            .Include(generalReturn => generalReturn.Items)
                .ThenInclude(item => item.Item)
            .Include(generalReturn => generalReturn.Items)
                .ThenInclude(item => item.Stock)
            .FirstOrDefaultAsync(generalReturn => generalReturn.Id == id, cancellationToken);

    public void Add(SalesReturn salesReturn) => _db.SalesReturns.Add(salesReturn);

    public void Add(GeneralReturn generalReturn) => _db.GeneralReturns.Add(generalReturn);
}
