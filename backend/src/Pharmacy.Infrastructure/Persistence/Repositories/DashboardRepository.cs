using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

/// <summary>
/// The dashboard's figures. Every read is a projection: counts, sums and grouped rows only, so the
/// home screen never loads invoices with their lines.
/// </summary>
public sealed class DashboardRepository : IDashboardRepository
{
    private readonly PharmacyDbContext _db;

    public DashboardRepository(PharmacyDbContext db) => _db = db;

    public async Task<DashboardCounters> GetCountersAsync(
        DateTime today,
        DateTime monthStart,
        DateTime expiringBy,
        CancellationToken cancellationToken)
    {
        var tomorrow = today.AddDays(1);

        var todayInvoices = _db.SalesInvoices.Where(invoice => invoice.InvoiceDate >= today && invoice.InvoiceDate < tomorrow);
        var monthInvoices = _db.SalesInvoices.Where(invoice => invoice.InvoiceDate >= monthStart && invoice.InvoiceDate < tomorrow);

        var todayCount = await todayInvoices.CountAsync(cancellationToken);
        var todayTotal = await todayInvoices.SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;
        var monthCount = await monthInvoices.CountAsync(cancellationToken);
        var monthTotal = await monthInvoices.SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;

        var itemsCount = await _db.Items.CountAsync(cancellationToken);
        var customersCount = await _db.Customers.CountAsync(cancellationToken);

        var onHand = _db.InventoryStocks.Where(stock => stock.Quantity > 0);

        var stockValue = await onHand.SumAsync(
            stock => (decimal?)(stock.Quantity * stock.CostPerBaseUnit),
            cancellationToken) ?? 0m;

        var expiringSoon = await onHand.CountAsync(
            stock => stock.ExpDate > today && stock.ExpDate <= expiringBy,
            cancellationToken);

        var expired = await onHand.CountAsync(stock => stock.ExpDate <= today, cancellationToken);

        var quantities = await onHand
            .GroupBy(stock => stock.ItemId)
            .Select(group => new { ItemId = group.Key, Quantity = group.Sum(stock => stock.Quantity) })
            .ToListAsync(cancellationToken);

        var levels = await _db.Items
            .Select(item => new { item.Id, item.MinStockLevel })
            .ToListAsync(cancellationToken);

        var byItem = quantities.ToDictionary(row => row.ItemId, row => row.Quantity);
        var lowStock = levels.Count(item => byItem.GetValueOrDefault(item.Id) <= item.MinStockLevel);

        return new DashboardCounters(
            todayCount,
            todayTotal,
            monthCount,
            monthTotal,
            itemsCount,
            customersCount,
            lowStock,
            expiringSoon,
            expired,
            stockValue);
    }

    public async Task<DashboardOpenShift?> GetOpenShiftAsync(DateTime today, CancellationToken cancellationToken)
    {
        var shift = await _db.Shifts
            .Where(candidate => candidate.ClosedAt == null)
            .OrderByDescending(candidate => candidate.OpenedAt)
            .Select(candidate => new
            {
                candidate.Id,
                candidate.OpenedAt,
                candidate.OpeningCash,
                OpenedByName = candidate.OpenedByUser.Employee != null
                    ? candidate.OpenedByUser.Employee.FullName
                    : candidate.OpenedByUser.UserName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (shift is null)
        {
            return null;
        }

        var cashSales = await _db.SalesInvoices
            .Where(invoice => invoice.ShiftId == shift.Id && invoice.PaymentType == PaymentType.Cash)
            .SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;

        return new DashboardOpenShift(shift.Id, shift.OpenedByName, shift.OpenedAt, shift.OpeningCash, cashSales);
    }

    public async Task<IReadOnlyList<ItemSaleLine>> GetItemSaleLinesAsync(
        DateTime from,
        CancellationToken cancellationToken)
    {
        // Item revenue has to carry each invoice's own discount, so the invoice discount travels with
        // every line instead of being dropped by a plain sum over the line amounts.
        var invoices = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from)
            .Select(invoice => new
            {
                invoice.Id,
                InvoiceLevelDiscount = invoice.Discount - invoice.Items.Sum(line => line.Discount)
            })
            .ToListAsync(cancellationToken);

        var lines = await _db.SalesInvoiceItems
            .Where(line => line.SalesInvoice.InvoiceDate >= from)
            .Select(line => new
            {
                InvoiceId = line.SalesInvoiceId,
                LineId = line.Id,
                Name = line.Item.NameAr,
                line.Quantity,
                line.Subtotal
            })
            .ToListAsync(cancellationToken);

        var discounts = invoices.ToDictionary(row => row.Id, row => row.InvoiceLevelDiscount);

        return lines
            .Select(line => new ItemSaleLine(
                line.InvoiceId,
                line.LineId,
                line.Name,
                line.Quantity,
                line.Subtotal,
                discounts.GetValueOrDefault(line.InvoiceId)))
            .ToList();
    }

    public async Task<IReadOnlyList<DashboardDay>> GetDailyTotalsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .GroupBy(invoice => invoice.InvoiceDate.Date)
            .Select(group => new
            {
                Date = group.Key,
                Count = group.Count(),
                Total = group.Sum(invoice => invoice.TotalAmount)
            })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new DashboardDay(row.Date, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<DashboardRecentSale>> GetRecentSalesAsync(
        int take,
        CancellationToken cancellationToken) =>
        await _db.SalesInvoices
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .Take(take)
            .Select(invoice => new DashboardRecentSale(
                invoice.Id,
                invoice.InvoiceNo,
                invoice.InvoiceDate,
                invoice.Customer != null ? invoice.Customer.FullName : null,
                invoice.TotalAmount,
                invoice.PaymentType))
            .ToListAsync(cancellationToken);
}
