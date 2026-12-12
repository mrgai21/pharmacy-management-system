using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class CustomerMappings
{
    public static CustomerDto ToDto(this Customer customer, decimal balance = 0m) => new(
        customer.Id,
        customer.Code,
        customer.FullName,
        customer.Phone,
        customer.Phone2,
        customer.Address,
        customer.IsActive,
        customer.CreditLimit,
        balance,
        customer.Conditions
            .Where(condition => condition.IsActive)
            .OrderBy(condition => condition.ChronicDisease)
            .Select(condition => new ChronicDiseaseItemDto(
                condition.ChronicDisease,
                condition.ChronicDisease.ToArabic(),
                condition.DiagnosedDate,
                condition.Notes))
            .ToList());

    public static CustomerSummaryDto ToSummary(this Customer customer, decimal balance = 0m) => new(
        customer.Id,
        customer.Code,
        customer.FullName,
        customer.Phone,
        customer.Conditions.Count(condition => condition.IsActive),
        customer.Conditions
            .Where(condition => condition.IsActive)
            .OrderBy(condition => condition.ChronicDisease)
            .Select(condition => condition.ChronicDisease.ToArabic())
            .ToList(),
        balance,
        customer.CreditLimit);
}
