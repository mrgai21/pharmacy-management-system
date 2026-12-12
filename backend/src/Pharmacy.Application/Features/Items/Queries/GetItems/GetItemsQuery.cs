using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Items.Queries.GetItems;

/// <summary>Paged, searchable item list. Search matches code, barcode, Arabic name and English name.</summary>
public sealed record GetItemsQuery(
    string? Search,
    ItemCategory? Category,
    ItemSubCategory? SubCategory,
    bool IncludeSuspended,
    int Page,
    int PageSize) : IQuery<PagedResult<ItemSummaryDto>>;
