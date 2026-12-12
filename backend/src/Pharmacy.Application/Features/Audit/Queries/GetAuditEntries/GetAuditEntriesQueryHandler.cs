using Pharmacy.Application.Auditing;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Audit.Queries.GetAuditEntries;

public sealed class GetAuditEntriesQueryHandler
    : IQueryHandler<GetAuditEntriesQuery, PagedResult<AuditEntryDto>>
{
    private readonly IAuditRepository _audit;
    private readonly IDateTimeProvider _clock;

    public GetAuditEntriesQueryHandler(IAuditRepository audit, IDateTimeProvider clock)
    {
        _audit = audit;
        _clock = clock;
    }

    public async Task<Result<PagedResult<AuditEntryDto>>> HandleAsync(
        GetAuditEntriesQuery query,
        CancellationToken cancellationToken)
    {
        var today = _clock.UtcNow.Date;
        var from = (query.From ?? today.AddDays(-6)).Date;
        var to = (query.To ?? today).Date;

        if (to < from)
        {
            return Error.Validation("to", "تاريخ النهاية قبل تاريخ البداية.");
        }

        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _audit.SearchAsync(
            from,
            to.AddDays(1),
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<AuditEntryDto>(
            page.Items.Select(row =>
            {
                AuditLabels.TryGet(row.Action, out var label, out _);
                return new AuditEntryDto(
                    row.Id,
                    row.OccurredAt,
                    row.UserId,
                    row.UserName,
                    row.Action,
                    label,
                    row.EntityType,
                    row.EntityId,
                    row.Summary);
            }).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
