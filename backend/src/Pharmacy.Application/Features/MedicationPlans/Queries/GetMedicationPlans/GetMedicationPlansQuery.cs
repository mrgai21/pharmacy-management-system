using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.MedicationPlans;

namespace Pharmacy.Application.Features.MedicationPlans.Queries.GetMedicationPlans;

/// <summary>The medication plans, optionally only one patient's.</summary>
public sealed record GetMedicationPlansQuery(int? CustomerId) : IQuery<IReadOnlyList<MedicationPlanDto>>;
