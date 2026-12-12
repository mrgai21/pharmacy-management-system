using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class ItemRepository : IItemRepository
{
    private const string CodePrefix = "ITM-";

    private readonly PharmacyDbContext _db;

    public ItemRepository(PharmacyDbContext db) => _db = db;

    public async Task<PagedResult<Item>> SearchAsync(ItemSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var query = _db.Items
            .AsNoTracking()
            .Include(i => i.Company)
            .AsQueryable();

        if (!criteria.IncludeSuspended)
        {
            query = query.Where(i => !i.IsSellingSuspended);
        }

        if (criteria.Category is { } category)
        {
            query = query.Where(i => i.Category == category);
        }

        if (criteria.SubCategory is { } subCategory)
        {
            query = query.Where(i => i.SubCategory == subCategory);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var term = criteria.Search.Trim();
            query = query.Where(i =>
                i.NameAr.Contains(term) ||
                (i.NameEn != null && i.NameEn.Contains(term)) ||
                i.Code.Contains(term) ||
                (i.Barcode != null && i.Barcode.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(i => i.NameAr)
            .ThenBy(i => i.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Item>(items, criteria.Page, criteria.PageSize, total);
    }

    public Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Items
            .Include(i => i.Company)
            .Include(i => i.ActiveIngredients)
                .ThenInclude(x => x.ActiveIngredient)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, int? excludeItemId, CancellationToken cancellationToken) =>
        _db.Items.AnyAsync(
            i => i.Code == code && (excludeItemId == null || i.Id != excludeItemId),
            cancellationToken);

    public Task<Item?> GetByBarcodeAsync(string barcode, CancellationToken cancellationToken) =>
        _db.Items.AsNoTracking().FirstOrDefaultAsync(item => item.Barcode == barcode, cancellationToken);

    public Task<bool> BarcodeExistsAsync(string barcode, int? excludeItemId, CancellationToken cancellationToken) =>
        _db.Items.AnyAsync(
            i => i.Barcode == barcode && (excludeItemId == null || i.Id != excludeItemId),
            cancellationToken);

    public async Task<string> GenerateNextCodeAsync(CancellationToken cancellationToken)
    {
        var lastCode = await _db.Items
            .Where(i => i.Code.StartsWith(CodePrefix))
            .OrderByDescending(i => i.Code)
            .Select(i => i.Code)
            .FirstOrDefaultAsync(cancellationToken);

        var next = 1;

        if (lastCode is not null &&
            int.TryParse(lastCode.AsSpan(CodePrefix.Length), out var lastNumber))
        {
            next = lastNumber + 1;
        }

        return $"{CodePrefix}{next:D6}";
    }

    public async Task<decimal> GetTotalQuantityAsync(int itemId, CancellationToken cancellationToken) =>
        await _db.InventoryStocks
            .Where(s => s.ItemId == itemId)
            .SumAsync(s => (decimal?)s.Quantity, cancellationToken) ?? 0m;

    public async Task<IReadOnlyDictionary<int, decimal>> GetTotalQuantitiesAsync(
        IReadOnlyCollection<int> itemIds,
        CancellationToken cancellationToken)
    {
        if (itemIds.Count == 0)
        {
            return new Dictionary<int, decimal>();
        }

        var rows = await _db.InventoryStocks
            .Where(s => itemIds.Contains(s.ItemId))
            .GroupBy(s => s.ItemId)
            .Select(g => new { ItemId = g.Key, Quantity = g.Sum(s => s.Quantity) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.ItemId, r => r.Quantity);
    }

    public async Task<(decimal SellPrice, Domain.Enums.ItemUnit UnitUsed)?> GetLatestPurchasePriceAsync(
        int itemId,
        CancellationToken cancellationToken)
    {
        var latest = await _db.PurchaseInvoiceItems
            .Where(line => line.ItemId == itemId)
            .OrderByDescending(line => line.PurchaseInvoice.InvoiceDate)
            .ThenByDescending(line => line.Id)
            .Select(line => new { line.SellPrice, line.UnitUsed })
            .FirstOrDefaultAsync(cancellationToken);

        return latest is null ? null : (latest.SellPrice, latest.UnitUsed);
    }

    public void Add(Item item) => _db.Items.Add(item);
}
