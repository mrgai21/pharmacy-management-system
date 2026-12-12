using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.ReferenceData;

public sealed record GetItemReferenceDataQuery : IQuery<ItemReferenceDataDto>;

/// <summary>
/// Every list the item and stock screens need to build their dropdowns, with the Arabic label
/// for each value so the frontend does not keep its own copy of the team's enum lists.
/// </summary>
public sealed record ItemReferenceDataDto(
    IReadOnlyList<EnumOption> Categories,
    IReadOnlyList<EnumOption> SubCategories,
    IReadOnlyList<EnumOption> Units,
    IReadOnlyList<EnumOption> UsageMethods,
    IReadOnlyList<EnumOption> Origins,
    IReadOnlyList<EnumOption> Roles,
    IReadOnlyList<EnumOption> PaymentTypes,
    IReadOnlyList<EnumOption> PurchaseInvoiceStatuses,
    IReadOnlyList<EnumOption> SalesInvoiceStatuses,
    IReadOnlyList<EnumOption> DoseUnits,
    IReadOnlyList<EnumOption> ChronicConditions,
    IReadOnlyList<EnumOption> CashDrawerTransactionTypes);
