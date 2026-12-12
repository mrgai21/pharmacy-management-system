using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;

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

    public Task<InventoryStock?> GetForAdjustmentAsync(int stockId, CancellationToken cancellationToken) =>
        _db.InventoryStocks.Include(batch => batch.Item).Include(batch => batch.Branch)
            .SingleOrDefaultAsync(batch => batch.Id == stockId, cancellationToken);

    public async Task<PagedResult<StockAdjustment>> GetAdjustmentsAsync(
        int stockId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = _db.StockAdjustments.AsNoTracking().Where(row => row.StockId == stockId);
        var total = await query.CountAsync(cancellationToken);
        var rows = await query.Include(row => row.User).ThenInclude(user => user.Employee)
            .OrderByDescending(row => row.RecordedAt).ThenByDescending(row => row.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<StockAdjustment>(rows, page, pageSize, total);
    }

    public void AddAdjustment(StockAdjustment entry) => _db.StockAdjustments.Add(entry);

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
