using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Audit.Queries.GetAuditEntries;

/// <summary>The activity log between two dates, newest first.</summary>
public sealed record GetAuditEntriesQuery(DateTime? From, DateTime? To, string? Search, int Page, int PageSize)
    : IQuery<PagedResult<AuditEntryDto>>;
