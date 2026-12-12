namespace Pharmacy.Application.DTOs.Prescriptions;

public sealed record PrescriptionListItemDto(
    int Id,
    string ItemNameAr,
    string CustomerName,
    string CustomerPhone,
    DateTime DispensedAt,
    string DispensedByName,
    string? Notes,
    bool IsAttachedToSale);
