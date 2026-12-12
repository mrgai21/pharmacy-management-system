using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class PurchaseRepository : IPurchaseRepository
{
    private readonly PharmacyDbContext _db;

    public PurchaseRepository(PharmacyDbContext db) => _db = db;

    public async Task<PagedResult<PurchaseListRow>> SearchAsync(
        PurchaseSearchCriteria criteria,
        CancellationToken cancellationToken)
    {
        var query = _db.PurchaseInvoices.AsNoTracking();

        if (criteria.SupplierId is { } supplierId) query = query.Where(invoice => invoice.SupplierId == supplierId);

        if (criteria.Search is { Length: > 0 } search)
        {
            query = query.Where(invoice =>
                invoice.Supplier.Name.Contains(search) ||
                (invoice.SupplierInvoiceNo != null && invoice.SupplierInvoiceNo.Contains(search)));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .ThenByDescending(invoice => invoice.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Select(invoice => new PurchaseListRow(
                invoice.Id,
                invoice.SupplierInvoiceNo,
                invoice.Supplier.Name,
                invoice.InvoiceDate,
                invoice.Branch.Name,
                invoice.User.Employee != null ? invoice.User.Employee.FullName : invoice.User.UserName,
                invoice.Status,
                invoice.TotalCost,
                invoice.Items.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseListRow>(items, criteria.Page, criteria.PageSize, total);
    }

    public Task<PurchaseInvoice?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.PurchaseInvoices
            .AsNoTracking()
            .Include(invoice => invoice.Supplier)
            .Include(invoice => invoice.Branch)
            .Include(invoice => invoice.User)
                .ThenInclude(user => user.Employee)
            .Include(invoice => invoice.Items)
                .ThenInclude(line => line.Item)
            .FirstOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);

    public Task<PurchaseInvoice?> GetForUpdateAsync(int id, CancellationToken cancellationToken) =>
        _db.PurchaseInvoices
            .Include(invoice => invoice.Supplier)
            .Include(invoice => invoice.Branch)
            .Include(invoice => invoice.User)
                .ThenInclude(user => user.Employee)
            .Include(invoice => invoice.Items)
                .ThenInclude(line => line.Item)
            .FirstOrDefaultAsync(invoice => invoice.Id == id, cancellationToken);

    public Task<bool> BranchExistsAsync(int branchId, CancellationToken cancellationToken) =>
        _db.Branches.AnyAsync(branch => branch.Id == branchId, cancellationToken);

    public async Task<string> NextInvoiceNumberAsync(DateTime date, CancellationToken cancellationToken)
    {
        var prefix = $"PO-{date:yyyyMMdd}-";

        var last = await _db.PurchaseInvoices
            .Where(invoice => invoice.SupplierInvoiceNo != null && invoice.SupplierInvoiceNo.StartsWith(prefix))
            .OrderByDescending(invoice => invoice.SupplierInvoiceNo)
            .Select(invoice => invoice.SupplierInvoiceNo!)
            .FirstOrDefaultAsync(cancellationToken);

        var next = 1;

        if (last is not null && int.TryParse(last.AsSpan(prefix.Length), out var parsed))
        {
            next = parsed + 1;
        }

        return $"{prefix}{next:D4}";
    }

    public void Add(PurchaseInvoice invoice) => _db.PurchaseInvoices.Add(invoice);

    public void Remove(PurchaseInvoice invoice) => _db.PurchaseInvoices.Remove(invoice);
}
