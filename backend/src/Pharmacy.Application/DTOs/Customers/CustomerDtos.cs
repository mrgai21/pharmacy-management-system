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
    IReadOnlyList<string> ChronicDiseaseLabels);

public sealed record CustomerDto(
    int Id,
    string Code,
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    bool IsActive,
    IReadOnlyList<ChronicDiseaseItemDto> ChronicDiseases);
