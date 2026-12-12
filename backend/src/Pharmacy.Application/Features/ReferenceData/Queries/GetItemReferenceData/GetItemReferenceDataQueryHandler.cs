using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.ReferenceData.Queries.GetItemReferenceData;

public sealed class GetItemReferenceDataQueryHandler
    : IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto>
{
    private readonly IReferenceDataRepository _referenceData;

    public GetItemReferenceDataQueryHandler(IReferenceDataRepository referenceData) => _referenceData = referenceData;

    public async Task<Result<ItemReferenceDataDto>> HandleAsync(
        GetItemReferenceDataQuery query,
        CancellationToken cancellationToken)
    {
        var dto = new ItemReferenceDataDto(
            ItemCategoryExtensions.Options(),
            ItemSubCategoryExtensions.Options(),
            ItemUnitExtensions.Options(),
            UsageMethodExtensions.Options(),
            ItemOriginExtensions.Options(),
            UserRoleExtensions.Options(),
            PaymentTypeExtensions.Options(),
            PurchaseInvoiceStatusExtensions.Options(),
            SalesInvoiceStatusExtensions.Options(),
            DoseUnitExtensions.Options(),
            ChronicDiseaseExtensions.Options(),
            CashDrawerTransactionTypeExtensions.Options(),
            await _referenceData.GetBranchesAsync(cancellationToken));

        return dto;
    }
}
