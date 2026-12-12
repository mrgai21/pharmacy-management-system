using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.MedicationPlans.Queries.GetMedicationPlans;

public sealed class GetMedicationPlansQueryHandler
    : IQueryHandler<GetMedicationPlansQuery, IReadOnlyList<MedicationPlanDto>>
{
    private readonly IMedicationPlanRepository _plans;

    public GetMedicationPlansQueryHandler(IMedicationPlanRepository plans) => _plans = plans;

    public async Task<Result<IReadOnlyList<MedicationPlanDto>>> HandleAsync(
        GetMedicationPlansQuery query,
        CancellationToken cancellationToken) =>
        (await _plans.ListAsync(query.CustomerId, cancellationToken)).Select(plan => plan.ToDto()).ToList();
}
