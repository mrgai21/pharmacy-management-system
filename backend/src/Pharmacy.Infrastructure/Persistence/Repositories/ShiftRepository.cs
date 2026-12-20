using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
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
            CashDrawerTransactionType.Sale
                or CashDrawerTransactionType.Deposit
                or CashDrawerTransactionType.Receipt => movement.Amount,
            CashDrawerTransactionType.Refund
                or CashDrawerTransactionType.Expense
                or CashDrawerTransactionType.Withdrawal => -movement.Amount,
            _ => 0m
        });

        return new ShiftTotals(invoices.Count, salesTotal, cashSales, salesTotal - cashSales, drawerNet);
    }

    public async Task<PagedResult<ShiftListRow>> SearchAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var total = await _db.Shifts.CountAsync(cancellationToken);

        var rows = await _db.Shifts
            .AsNoTracking()
            .OrderByDescending(shift => shift.OpenedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(shift => new
            {
                shift.Id,
                shift.OpenedBy,
                OpenedByName = shift.OpenedByUser.Employee != null
                    ? shift.OpenedByUser.Employee.FullName
                    : shift.OpenedByUser.UserName,
                shift.OpenedAt,
                shift.ClosedAt,
                shift.OpeningCash,
                shift.ExpectedCash,
                shift.CountedCash,
                shift.Difference,
                HandedOverToName = shift.HandedOverToUser != null
                    ? (shift.HandedOverToUser.Employee != null
                        ? shift.HandedOverToUser.Employee.FullName
                        : shift.HandedOverToUser.UserName)
                    : null,
                SalesCount = shift.SalesInvoices.Count,
                SalesTotal = shift.SalesInvoices.Sum(invoice => invoice.TotalAmount)
            })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(row => new ShiftListRow(
                row.Id,
                row.OpenedBy,
                row.OpenedByName,
                row.OpenedAt,
                row.ClosedAt,
                row.OpeningCash,
                row.ExpectedCash,
                row.CountedCash,
                row.Difference,
                row.HandedOverToName,
                row.SalesCount,
                row.SalesTotal))
            .ToList();

        return new PagedResult<ShiftListRow>(items, page, pageSize, total);
    }

    public void Add(Shift shift) => _db.Shifts.Add(shift);

    public void AddCashDrawerTransaction(CashDrawerTransaction transaction) =>
        _db.CashDrawerTransactions.Add(transaction);

    public async Task<IReadOnlyList<Shift>> GetClosedAsync(DateTime from, DateTime to, CancellationToken cancellationToken) =>
        await _db.Shifts
            .AsNoTracking()
            .Where(shift => shift.ClosedAt != null && shift.ClosedAt >= from && shift.ClosedAt < to)
            .ToListAsync(cancellationToken);
}
