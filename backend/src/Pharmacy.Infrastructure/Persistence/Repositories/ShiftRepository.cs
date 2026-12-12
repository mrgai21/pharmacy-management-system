using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class ShiftRepository : IShiftRepository
{
    private readonly PharmacyDbContext _db;

    public ShiftRepository(PharmacyDbContext db) => _db = db;

    public Task<Shift?> GetOpenShiftForUserAsync(int userId, CancellationToken cancellationToken) =>
        _db.Shifts.FirstOrDefaultAsync(s => s.OpenedBy == userId && s.ClosedAt == null, cancellationToken);

    public Task<Shift?> GetByIdAsync(int shiftId, CancellationToken cancellationToken) =>
        _db.Shifts.FirstOrDefaultAsync(s => s.Id == shiftId, cancellationToken);

    public async Task<ShiftTotals> GetTotalsAsync(int shiftId, CancellationToken cancellationToken)
    {
        var invoices = await _db.SalesInvoices
            .Where(invoice => invoice.ShiftId == shiftId && invoice.Status != SalesInvoiceStatus.Cancelled)
            .Select(invoice => new { invoice.TotalAmount, invoice.PaymentType })
            .ToListAsync(cancellationToken);

        var movements = await _db.CashDrawerTransactions
            .Where(transaction => transaction.ShiftId == shiftId)
            .Select(transaction => new { transaction.Type, transaction.Amount })
            .ToListAsync(cancellationToken);

        var salesTotal = invoices.Sum(invoice => invoice.TotalAmount);
        var cashSales = invoices
            .Where(invoice => invoice.PaymentType == PaymentType.Cash)
            .Sum(invoice => invoice.TotalAmount);

        var drawerNet = movements.Sum(movement => movement.Type switch
        {
            CashDrawerTransactionType.Sale or CashDrawerTransactionType.Deposit => movement.Amount,
            CashDrawerTransactionType.Refund
                or CashDrawerTransactionType.Expense
                or CashDrawerTransactionType.Withdrawal => -movement.Amount,
            _ => 0m
        });

        return new ShiftTotals(invoices.Count, salesTotal, cashSales, salesTotal - cashSales, drawerNet);
    }

    public void Add(Shift shift) => _db.Shifts.Add(shift);

    public void AddCashDrawerTransaction(CashDrawerTransaction transaction) =>
        _db.CashDrawerTransactions.Add(transaction);
}
