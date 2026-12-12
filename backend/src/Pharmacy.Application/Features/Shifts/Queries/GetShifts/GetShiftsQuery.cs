using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShifts;

/// <summary>Paged shift history, newest first.</summary>
public sealed record GetShiftsQuery(int Page, int PageSize) : IQuery<PagedResult<ShiftListItemDto>>;
