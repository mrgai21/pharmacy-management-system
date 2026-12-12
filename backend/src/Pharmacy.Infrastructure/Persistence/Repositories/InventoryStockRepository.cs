using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class InventoryStockRepository : IInventoryStockRepository
{
    private readonly PharmacyDbContext _db;

    public InventoryStockRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<InventoryStock>> GetBatchesAsync(
        StockQuery query,
        CancellationToken cancellationToken) =>
        await BuildQuery(query)
            .OrderBy(s => s.ExpDate)
            .ThenBy(s => s.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(StockQuery query, CancellationToken cancellationToken) =>
        BuildQuery(query).CountAsync(cancellationToken);

    public Task<InventoryStock?> FindBatchAsync(
        int itemId,
        int branchId,
        string? batch,
        DateTime expDate,
        CancellationToken cancellationToken) =>
        _db.InventoryStocks
            .Include(s => s.Item)
            .Include(s => s.Branch)
            .FirstOrDefaultAsync(
                s => s.ItemId == itemId &&
                     s.BranchId == branchId &&
                     s.Batch == batch &&
                     s.ExpDate == expDate,
                cancellationToken);

    public async Task<IReadOnlyList<InventoryStock>> GetSellableBatchesAsync(
        int itemId,
        int branchId,
        DateTime asOf,
        CancellationToken cancellationToken)
    {
        var today = asOf.Date;

        return await _db.InventoryStocks
            .Where(stock =>
                stock.ItemId == itemId &&
                stock.BranchId == branchId &&
                stock.Quantity > 0 &&
                stock.ExpDate >= today)
            .OrderBy(stock => stock.ExpDate)
            .ThenBy(stock => stock.Id)
            .ToListAsync(cancellationToken);
    }

    public void Add(InventoryStock stock) => _db.InventoryStocks.Add(stock);

    private IQueryable<InventoryStock> BuildQuery(StockQuery query)
    {
        var stocks = _db.InventoryStocks
            .AsNoTracking()
            .Include(s => s.Item)
            .Include(s => s.Branch)
            .AsQueryable();

        if (query.ItemId is { } itemId)
        {
            stocks = stocks.Where(s => s.ItemId == itemId);
        }

        if (query.BranchId is { } branchId)
        {
            stocks = stocks.Where(s => s.BranchId == branchId);
        }

        if (!query.IncludeExpired)
        {
            var today = DateTime.UtcNow.Date;
            stocks = stocks.Where(s => s.ExpDate >= today);
        }

        return stocks;
    }
}
