using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class AuditRepository : IAuditRepository
{
    private readonly PharmacyDbContext _db;

    public AuditRepository(PharmacyDbContext db) => _db = db;

    public async Task<PagedResult<AuditListRow>> SearchAsync(
        DateTime? from,
        DateTime? to,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.AuditEntries.AsNoTracking();

        if (from is { } start)
        {
            query = query.Where(entry => entry.OccurredAt >= start);
        }

        if (to is { } end)
        {
            query = query.Where(entry => entry.OccurredAt < end);
        }

        if (search is { Length: > 0 })
        {
            query = query.Where(entry =>
                entry.UserName.Contains(search) ||
                entry.Action.Contains(search) ||
                entry.Summary.Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(entry => entry.OccurredAt)
            .ThenByDescending(entry => entry.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(entry => new AuditListRow(
                entry.Id,
                entry.OccurredAt,
                entry.UserId,
                entry.UserName,
                entry.Action,
                entry.EntityType,
                entry.EntityId,
                entry.Summary))
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditListRow>(items, page, pageSize, total);
    }

    public void Add(AuditEntry entry) => _db.AuditEntries.Add(entry);
}
