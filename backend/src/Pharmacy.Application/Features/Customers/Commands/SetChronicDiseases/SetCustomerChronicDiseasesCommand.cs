using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Customers.Commands.SetChronicDiseases;

/// <summary>
/// Replaces the set of chronic diseases recorded for a patient. Diseases that stay keep their
/// diagnosis date and notes; diseases that are removed are deleted.
/// </summary>
public sealed record SetCustomerChronicDiseasesCommand(
    int CustomerId,
    IReadOnlyList<ChronicDisease> Diseases) : ICommand<CustomerDto>;
