using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A row of the activity log.</summary>
public sealed record AuditListRow(
    int Id,
    DateTime OccurredAt,
    int? UserId,
    string UserName,
    string Action,
    string? EntityType,
    string? EntityId,
    string Summary);

/// <summary>Persistence for the activity log.</summary>
public interface IAuditRepository
{
    Task<PagedResult<AuditListRow>> SearchAsync(
        DateTime? from,
        DateTime? to,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    void Add(AuditEntry entry);
}
