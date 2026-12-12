using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class SupplierRepository : ISupplierRepository
{
    private readonly PharmacyDbContext _db;

    public SupplierRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken) =>
        await _db.Suppliers
            .AsNoTracking()
            .Where(supplier => supplier.IsActive)
            .OrderBy(supplier => supplier.Name)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Supplier>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Suppliers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Name.Contains(search) || s.Code.Contains(search) ||
                (s.Phone1 != null && s.Phone1.Contains(search)) || (s.Phone2 != null && s.Phone2.Contains(search)));
        var count = await query.CountAsync(ct);
        var rows = await query.OrderBy(s => s.Name).ThenBy(s => s.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<Supplier>(rows, page, pageSize, count);
    }

    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        _db.Suppliers.AnyAsync(s => s.Code.ToUpper() == code && s.Id != exceptId, ct);

    public void Add(Supplier supplier) => _db.Suppliers.Add(supplier);

    public Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Suppliers.FirstOrDefaultAsync(supplier => supplier.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SupplierBalanceRow>> GetBalancesAsync(CancellationToken cancellationToken)
    {
        // Drafts and cancelled invoices never became a debt to the supplier.
        var purchases = await _db.PurchaseInvoices
            .Where(invoice => invoice.Status == PurchaseInvoiceStatus.Completed)
            .GroupBy(invoice => invoice.SupplierId)
            .Select(group => new { SupplierId = group.Key, Total = group.Sum(invoice => invoice.TotalCost) })
            .ToListAsync(cancellationToken);

        var payments = await _db.SupplierPayments
            .GroupBy(payment => payment.SupplierId)
            .Select(group => new
            {
                SupplierId = group.Key,
                Total = group.Sum(payment => payment.Amount),
                LastDate = group.Max(payment => payment.PaymentDate)
            })
            .ToListAsync(cancellationToken);

        var suppliers = await _db.Suppliers
            .AsNoTracking()
            .OrderBy(supplier => supplier.Name)
            .ToListAsync(cancellationToken);

        var purchaseTotals = purchases.ToDictionary(row => row.SupplierId, row => row.Total);
        var paymentTotals = payments.ToDictionary(row => row.SupplierId, row => row.Total);
        var lastPayments = payments.ToDictionary(row => row.SupplierId, row => (DateTime?)row.LastDate);

        return suppliers
            .Select(supplier => new SupplierBalanceRow(
                supplier.Id,
                supplier.Code,
                supplier.Name,
                supplier.Phone1,
                supplier.IsActive,
                purchaseTotals.GetValueOrDefault(supplier.Id),
                paymentTotals.GetValueOrDefault(supplier.Id),
                lastPayments.GetValueOrDefault(supplier.Id)))
            .ToList();
    }

    public async Task<IReadOnlyList<SupplierPayment>> ListPaymentsAsync(int supplierId, CancellationToken cancellationToken) =>
        await _db.SupplierPayments
            .AsNoTracking()
            .Where(payment => payment.SupplierId == supplierId)
            .Include(payment => payment.User)
            .ThenInclude(user => user.Employee)
            .OrderByDescending(payment => payment.PaymentDate)
            .ThenByDescending(payment => payment.Id)
            .ToListAsync(cancellationToken);

    public void AddPayment(SupplierPayment payment) => _db.SupplierPayments.Add(payment);
}
