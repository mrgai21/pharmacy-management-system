using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.DTOs.Inventory;
using Pharmacy.Application.Features.Inventory.Alerts;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class InventoryAlertRepository(PharmacyDbContext db) : IInventoryAlertRepository
{
    public async Task RefreshAsync(DateTime now, int expiryDays, CancellationToken ct)
    {
        var today = now.Date;
        var live = new List<InventoryAlert>();
        foreach (var row in await GetShortagesAsync(today, ct))
        {
            live.Add(new InventoryAlert { ConditionKey = $"low:{row.BranchId}:{row.ItemId}", Kind = InventoryAlertKind.LowStock,
                ItemId = row.ItemId, BranchId = row.BranchId, MinimumQuantity = row.Minimum, Quantity = row.Quantity });
        }

        var by = today.AddDays(expiryDays + 1);
        var batches = await db.InventoryStocks.AsNoTracking().Where(b => b.Quantity > 0 && b.ExpDate < by && b.Branch.IsActive)
            .Select(b => new { b.Id, b.ItemId, b.BranchId, b.Batch, b.ExpDate, b.Quantity }).ToListAsync(ct);
        foreach (var batch in batches)
        {
            if (InventoryAlertPolicy.ClassifyExpiry(batch.Quantity, batch.ExpDate, today, expiryDays) is not { } kind) continue;
            live.Add(new InventoryAlert { ConditionKey = $"batch:{batch.Id}:{kind}", Kind = kind, ItemId = batch.ItemId,
                BranchId = batch.BranchId, StockId = batch.Id, Quantity = batch.Quantity, Batch = batch.Batch, Expiry = batch.ExpDate });
        }

        var active = await db.InventoryAlerts.Where(alert => alert.ResolvedAt == null).ToDictionaryAsync(alert => alert.ConditionKey, ct);
        foreach (var candidate in live)
        {
            if (active.Remove(candidate.ConditionKey, out var existing))
            {
                existing.Quantity = candidate.Quantity;
                existing.MinimumQuantity = candidate.MinimumQuantity;
                continue;
            }
            candidate.RaisedAt = now;
            db.InventoryAlerts.Add(candidate);
        }
        foreach (var resolved in active.Values) resolved.ResolvedAt = now;
        await db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<InventoryAlertDto>> ListAsync(int userId, bool unreadOnly, int page, int pageSize, CancellationToken ct)
    {
        var query = db.InventoryAlerts.AsNoTracking();
        if (unreadOnly) query = query.Where(alert => !alert.Reads.Any(read => read.UserId == userId));
        var total = await query.CountAsync(ct);
        if (total == 0) return PagedResult<InventoryAlertDto>.Empty(page, pageSize);
        var rows = await query.OrderByDescending(alert => alert.RaisedAt).ThenByDescending(alert => alert.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(alert => new { alert.Id, alert.Kind, alert.ItemId, alert.Item.NameAr, Branch = alert.Branch.Name,
                alert.Quantity, alert.Item.MinUnit, alert.MinimumQuantity, alert.Batch, alert.Expiry,
                alert.RaisedAt, alert.ResolvedAt, Read = alert.Reads.Any(read => read.UserId == userId) }).ToListAsync(ct);
        return new PagedResult<InventoryAlertDto>(rows.Select(r => new InventoryAlertDto(r.Id, r.Kind, r.ItemId, r.NameAr,
            r.Branch, r.Quantity, r.MinUnit.ToArabic(), r.MinimumQuantity, r.Batch, r.Expiry, r.RaisedAt, r.ResolvedAt, r.Read)).ToList(),
            page, pageSize, total);
    }

    public async Task<bool> MarkReadAsync(int alertId, int userId, DateTime now, CancellationToken ct)
    {
        if (!await db.InventoryAlerts.AnyAsync(a => a.Id == alertId, ct)) return false;
        if (await db.InventoryAlertReads.AnyAsync(r => r.AlertId == alertId && r.UserId == userId, ct)) return true;
        var entry = new InventoryAlertRead { AlertId = alertId, UserId = userId, ReadAt = now };
        db.InventoryAlertReads.Add(entry);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException)
        {
            db.Entry(entry).State = EntityState.Detached;
            if (!await db.InventoryAlertReads.AnyAsync(r => r.AlertId == alertId && r.UserId == userId, ct)) throw;
        }
        return true;
    }

    public async Task<IReadOnlyList<ReorderSuggestionDto>> GetReorderSuggestionsAsync(DateTime today, CancellationToken ct) =>
        (await GetShortagesAsync(today, ct)).Where(r => !r.PurchasingSuspended)
            .Select(r => new ReorderSuggestionDto(r.ItemId, r.Name, r.Code, r.BranchId, r.Branch, r.Quantity,
                r.Minimum, InventoryAlertPolicy.ReorderToMinimum(r.Quantity, r.Minimum), r.Unit.ToArabic()))
            .OrderByDescending(r => r.SuggestedQuantity).ThenBy(r => r.ItemName).ThenBy(r => r.BranchId).ToList();

    private Task<List<Shortage>> GetShortagesAsync(DateTime today, CancellationToken ct)
    {
        // A branch carries an item once it has a batch on record, even if every batch is now empty.
        // Do not suggest ordering items a branch has never carried.
        return db.InventoryStocks.AsNoTracking()
            .Where(batch => batch.Branch.IsActive && batch.Item.MinStockLevel > 0 && !batch.Item.IsSellingSuspended)
            .GroupBy(batch => new { batch.ItemId, batch.Item.NameAr, batch.Item.Code, batch.Item.MinUnit,
                batch.BranchId, BranchName = batch.Branch.Name, batch.Item.MinStockLevel, batch.Item.IsPurchasingSuspended })
            .Select(group => new { group.Key, Available = group.Sum(batch => batch.ExpDate >= today && batch.Quantity > 0 ? batch.Quantity : 0m) })
            .Where(row => row.Available < row.Key.MinStockLevel)
            .Select(row => new Shortage(row.Key.ItemId, row.Key.NameAr, row.Key.Code, row.Key.MinUnit,
                row.Key.BranchId, row.Key.BranchName, row.Key.MinStockLevel, row.Available,
                row.Key.IsPurchasingSuspended)).ToListAsync(ct);
    }

    private sealed record Shortage(int ItemId, string Name, string Code, ItemUnit Unit, int BranchId, string Branch,
        int Minimum, decimal Quantity, bool PurchasingSuspended);
}
