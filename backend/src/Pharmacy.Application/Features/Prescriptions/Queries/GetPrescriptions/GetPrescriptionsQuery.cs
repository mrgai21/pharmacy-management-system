using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Prescriptions.Queries.GetPrescriptions;

/// <summary>Paged prescription list. Search matches the patient name, phone or the item name.</summary>
public sealed record GetPrescriptionsQuery(string? Search, int Page, int PageSize)
    : IQuery<PagedResult<PrescriptionListItemDto>>;
