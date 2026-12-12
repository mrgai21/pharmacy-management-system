using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Customers;

public sealed record ChronicDiseaseItemDto(
    ChronicDisease Disease,
    string Label,
    DateTime? DiagnosedDate,
    string? Notes);

public sealed record CustomerSummaryDto(
    int Id,
    string Code,
    string FullName,
    string? Phone,
    int ChronicDiseaseCount,
    IReadOnlyList<string> ChronicDiseaseLabels,
    decimal Balance,
    decimal CreditLimit);

public sealed record CustomerDto(
    int Id,
    string Code,
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    bool IsActive,
    decimal CreditLimit,
    decimal Balance,
    IReadOnlyList<ChronicDiseaseItemDto> ChronicDiseases);

/// <summary>The edit form's body: the patient's details and the diseases ticked for them.</summary>
public sealed record UpdateCustomerRequest(
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    bool IsActive,
    IReadOnlyList<ChronicDisease> ChronicDiseases,
    decimal CreditLimit);
