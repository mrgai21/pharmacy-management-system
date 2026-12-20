using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

/// <summary>
/// The reports screen's aggregates. Each one is a single grouped query over a projection, so a report
/// over a month of sales never loads the invoices themselves.
/// </summary>
public sealed class ReportRepository : IReportRepository
{
    private readonly PharmacyDbContext _db;

    public ReportRepository(PharmacyDbContext db) => _db = db;

    public async Task<ReportTotals> GetTotalsAsync(DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var invoices = _db.SalesInvoices.Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to);

        var salesCount = await invoices.CountAsync(cancellationToken);
        var salesTotal = await invoices.SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;
        var discountTotal = await invoices.SumAsync(invoice => (decimal?)invoice.Discount, cancellationToken) ?? 0m;

        var cashTotal = await invoices
            .Where(invoice => invoice.PaymentType == PaymentType.Cash)
            .SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;

        var creditTotal = await invoices
            .Where(invoice => invoice.PaymentType == PaymentType.Credit)
            .SumAsync(invoice => (decimal?)invoice.TotalAmount, cancellationToken) ?? 0m;

        var returns = _db.SalesReturns.Where(salesReturn => salesReturn.Date >= from && salesReturn.Date < to);
        var returnsCount = await returns.CountAsync(cancellationToken);
        var returnsTotal = await returns.SumAsync(salesReturn => (decimal?)salesReturn.RefundAmount, cancellationToken) ?? 0m;

        return new ReportTotals(
            salesCount,
            salesTotal,
            discountTotal,
            returnsCount,
            returnsTotal,
            cashTotal,
            salesTotal - cashTotal - creditTotal,
            creditTotal);
    }

    public async Task<IReadOnlyList<ReportDayRow>> GetDailyAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .GroupBy(invoice => invoice.InvoiceDate.Date)
            .Select(group => new { Date = group.Key, Count = group.Count(), Total = group.Sum(invoice => invoice.TotalAmount) })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ReportDayRow(row.Date, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<ReportCashierRow>> GetByCashierAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .GroupBy(invoice => new
            {
                invoice.UserId,
                Name = invoice.User.Employee != null ? invoice.User.Employee.FullName : invoice.User.UserName
            })
            .Select(group => new
            {
                group.Key.UserId,
                group.Key.Name,
                Count = group.Count(),
                Total = group.Sum(invoice => invoice.TotalAmount)
            })
            .OrderByDescending(row => row.Total)
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ReportCashierRow(row.UserId, row.Name, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<ReportPaymentRow>> GetByPaymentAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .GroupBy(invoice => invoice.PaymentType)
            .Select(group => new { PaymentType = group.Key, Count = group.Count(), Total = group.Sum(invoice => invoice.TotalAmount) })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ReportPaymentRow(row.PaymentType, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<ItemSaleLine>> GetItemSaleLinesAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        // The invoice discount is one number for the whole sale, so it is read per invoice and handed to
        // the caller with each line; the revenue of an item is not the sum of its line nets.
        var invoices = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .Select(invoice => new
            {
                invoice.Id,
                InvoiceLevelDiscount = invoice.Discount - invoice.Items.Sum(line => line.Discount)
            })
            .ToListAsync(cancellationToken);

        var lines = await _db.SalesInvoiceItems
            .Where(line => line.SalesInvoice.InvoiceDate >= from && line.SalesInvoice.InvoiceDate < to)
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

    public async Task<StockReport> GetStockAsync(
        DateTime today,
        DateTime expiringBy,
        CancellationToken cancellationToken)
    {
        var onHand = _db.InventoryStocks.Where(stock => stock.Quantity > 0);

        var itemsCount = await _db.Items.CountAsync(cancellationToken);
        var batchesCount = await onHand.CountAsync(cancellationToken);

        var value = await onHand.SumAsync(
            stock => (decimal?)(stock.Quantity * stock.CostPerBaseUnit),
            cancellationToken) ?? 0m;

        var expiredValue = await onHand
            .Where(stock => stock.ExpDate <= today)
            .SumAsync(stock => (decimal?)(stock.Quantity * stock.CostPerBaseUnit), cancellationToken) ?? 0m;

        var expiringSoon = await onHand.CountAsync(
            stock => stock.ExpDate > today && stock.ExpDate <= expiringBy,
            cancellationToken);

        var expired = await onHand.CountAsync(stock => stock.ExpDate <= today, cancellationToken);

        var quantities = await onHand
            .GroupBy(stock => stock.ItemId)
            .Select(group => new { ItemId = group.Key, Quantity = group.Sum(stock => stock.Quantity) })
            .ToListAsync(cancellationToken);

        var levels = await _db.Items.Select(item => new { item.Id, item.MinStockLevel }).ToListAsync(cancellationToken);
        var byItem = quantities.ToDictionary(row => row.ItemId, row => row.Quantity);
        var lowStock = levels.Count(item => byItem.GetValueOrDefault(item.Id) <= item.MinStockLevel);

        return new StockReport(itemsCount, value, lowStock, expiringSoon, expired, expiredValue, batchesCount);
    }

    public async Task<IReadOnlyList<ReportStockRow>> GetStockByCategoryAsync(CancellationToken cancellationToken)
    {
        var rows = await _db.InventoryStocks
            .Where(stock => stock.Quantity > 0)
            .GroupBy(stock => stock.Item.Category)
            .Select(group => new
            {
                Category = group.Key,
                Quantity = group.Sum(stock => stock.Quantity),
                Value = group.Sum(stock => stock.Quantity * stock.CostPerBaseUnit)
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new ReportStockRow(row.Category.ToString(), row.Quantity, Math.Round(row.Value, 2)))
            .ToList();
    }

    public async Task<PurchaseReportTotals> GetPurchaseTotalsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        // Drafts and cancelled invoices never reached the shelf, so they never count as buying.
        var invoices = _db.PurchaseInvoices.Where(invoice =>
            invoice.Status == PurchaseInvoiceStatus.Completed &&
            invoice.InvoiceDate >= from &&
            invoice.InvoiceDate < to);

        var invoiceCount = await invoices.CountAsync(cancellationToken);
        var subTotal = await invoices.SumAsync(invoice => (decimal?)invoice.SubTotal, cancellationToken) ?? 0m;
        var discount = await invoices.SumAsync(invoice => (decimal?)invoice.Discount, cancellationToken) ?? 0m;
        var expenses = await invoices.SumAsync(invoice => (decimal?)invoice.Expenses, cancellationToken) ?? 0m;
        var tax = await invoices.SumAsync(invoice => (decimal?)invoice.Tax, cancellationToken) ?? 0m;
        var total = await invoices.SumAsync(invoice => (decimal?)invoice.TotalCost, cancellationToken) ?? 0m;

        var lines = _db.PurchaseInvoiceItems.Where(line =>
            line.PurchaseInvoice.Status == PurchaseInvoiceStatus.Completed &&
            line.PurchaseInvoice.InvoiceDate >= from &&
            line.PurchaseInvoice.InvoiceDate < to);

        var bonus = await lines.SumAsync(line => (decimal?)line.BonusQuantity, cancellationToken) ?? 0m;
        var itemsCount = await lines.Select(line => line.ItemId).Distinct().CountAsync(cancellationToken);

        return new PurchaseReportTotals(invoiceCount, subTotal, discount, expenses, tax, total, bonus, itemsCount);
    }

    public async Task<IReadOnlyList<ReportDayRow>> GetPurchaseDailyAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.PurchaseInvoices
            .Where(invoice =>
                invoice.Status == PurchaseInvoiceStatus.Completed &&
                invoice.InvoiceDate >= from &&
                invoice.InvoiceDate < to)
            .GroupBy(invoice => invoice.InvoiceDate.Date)
            .Select(group => new { Date = group.Key, Count = group.Count(), Total = group.Sum(invoice => invoice.TotalCost) })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ReportDayRow(row.Date, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<ReportSupplierRow>> GetPurchasesBySupplierAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.PurchaseInvoices
            .Where(invoice =>
                invoice.Status == PurchaseInvoiceStatus.Completed &&
                invoice.InvoiceDate >= from &&
                invoice.InvoiceDate < to)
            .GroupBy(invoice => invoice.Supplier.Name)
            .Select(group => new { Name = group.Key, Count = group.Count(), Total = group.Sum(invoice => invoice.TotalCost) })
            .OrderByDescending(row => row.Total)
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ReportSupplierRow(row.Name, row.Count, row.Total)).ToList();
    }

    public async Task<IReadOnlyList<ItemPurchaseLine>> GetPurchaseItemLinesAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var rows = await _db.PurchaseInvoiceItems
            .Where(line =>
                line.PurchaseInvoice.Status == PurchaseInvoiceStatus.Completed &&
                line.PurchaseInvoice.InvoiceDate >= from &&
                line.PurchaseInvoice.InvoiceDate < to)
            .Select(line => new
            {
                Name = line.Item.NameAr,
                line.Quantity,
                line.TotalCost
            })
            .ToListAsync(cancellationToken);

        return rows.Select(row => new ItemPurchaseLine(row.Name, row.Quantity, row.TotalCost)).ToList();
    }

    public async Task<IReadOnlyList<ReportOperationRow>> GetOperationsAsync(
        DateTime from,
        DateTime to,
        int take,
        CancellationToken cancellationToken)
    {
        // Each kind of movement is read on its own, then merged into one timeline the owner can read.
        var sales = await _db.SalesInvoices
            .Where(invoice => invoice.InvoiceDate >= from && invoice.InvoiceDate < to)
            .Select(invoice => new
            {
                invoice.Id,
                invoice.InvoiceDate,
                invoice.TotalAmount,
                invoice.PaymentType,
                Customer = invoice.Customer != null ? invoice.Customer.FullName : null
            })
            .ToListAsync(cancellationToken);

        var purchases = await _db.PurchaseInvoices
            .Where(invoice =>
                invoice.Status == PurchaseInvoiceStatus.Completed &&
                invoice.InvoiceDate >= from &&
                invoice.InvoiceDate < to)
            .Select(invoice => new
            {
                invoice.Id,
                invoice.InvoiceDate,
                invoice.TotalCost,
                invoice.SupplierInvoiceNo,
                Supplier = invoice.Supplier.Name
            })
            .ToListAsync(cancellationToken);

        var returns = await _db.SalesReturns
            .Where(salesReturn => salesReturn.Date >= from && salesReturn.Date < to)
            .Select(salesReturn => new { salesReturn.Id, salesReturn.Date, salesReturn.RefundAmount })
            .ToListAsync(cancellationToken);

        var shifts = await _db.Shifts
            .Where(shift => shift.OpenedAt >= from && shift.OpenedAt < to)
            .Select(shift => new
            {
                shift.Id,
                shift.OpenedAt,
                shift.ClosedAt,
                shift.OpeningCash,
                shift.ExpectedCash,
                shift.CountedCash,
                shift.Difference
            })
            .ToListAsync(cancellationToken);

        var operations = new List<ReportOperationRow>(sales.Count + purchases.Count + returns.Count + shifts.Count);

        foreach (var sale in sales)
        {
            var who = string.IsNullOrWhiteSpace(sale.Customer) ? "عميل نقدي" : sale.Customer!;
            operations.Add(new ReportOperationRow(
                "sale",
                "S-" + sale.Id,
                sale.InvoiceDate,
                $"بيع — {who} ({sale.PaymentType.ToArabic()})",
                sale.TotalAmount,
                null));
        }

        foreach (var purchase in purchases)
        {
            operations.Add(new ReportOperationRow(
                "purchase",
                string.IsNullOrWhiteSpace(purchase.SupplierInvoiceNo) ? "P-" + purchase.Id : purchase.SupplierInvoiceNo!,
                purchase.InvoiceDate,
                "شراء — " + purchase.Supplier,
                purchase.TotalCost,
                null));
        }

        foreach (var salesReturn in returns)
        {
            operations.Add(new ReportOperationRow(
                "return",
                "R-" + salesReturn.Id,
                salesReturn.Date,
                "مرتجع بيع",
                salesReturn.RefundAmount,
                null));
        }

        foreach (var shift in shifts)
        {
            var closed = shift.ClosedAt is not null;
            var amount = shift.ExpectedCash ?? shift.OpeningCash;

            operations.Add(new ReportOperationRow(
                "shift",
                "W-" + shift.Id,
                shift.OpenedAt,
                closed
                    ? $"وردية مقفولة — معدود {shift.CountedCash ?? 0m:N2}، فرق {shift.Difference ?? 0m:N2}"
                    : "وردية مفتوحة",
                amount,
                closed ? "closed" : "open"));
        }

        return operations
            .OrderByDescending(operation => operation.At)
            .Take(Math.Clamp(take, 1, 500))
            .ToList();
    }

    public async Task<IReadOnlyList<ReportStockLineRow>> GetStockLinesAsync(int take, CancellationToken cancellationToken)
    {
        var rows = await _db.InventoryStocks
            .Where(stock => stock.Quantity > 0)
            .GroupBy(stock => stock.ItemId)
            .Select(group => new
            {
                ItemId = group.Key,
                Quantity = group.Sum(stock => stock.Quantity),
                NearestExpiry = group.Min(stock => stock.ExpDate)
            })
            .ToListAsync(cancellationToken);

        var items = await _db.Items
            .Select(item => new { item.Id, item.Code, item.NameAr, item.MinStockLevel })
            .ToListAsync(cancellationToken);

        var quantities = rows.ToDictionary(row => row.ItemId, row => row);

        return items
            .Where(item => quantities.ContainsKey(item.Id))
            .Select(item =>
            {
                var stock = quantities[item.Id];

                return new ReportStockLineRow(
                    item.Code,
                    item.NameAr,
                    stock.Quantity,
                    stock.NearestExpiry,
                    item.MinStockLevel);
            })
            .OrderBy(line => line.ItemNameAr)
            .Take(Math.Clamp(take, 1, 500))
            .ToList();
    }
}
