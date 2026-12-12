namespace Pharmacy.Application.DTOs.Prescriptions;

public sealed record PrescriptionDto(
    int Id,
    int ItemId,
    string ItemNameAr,
    int CustomerId,
    string CustomerName,
    string? PatientIdCardNumber,
    string PrescriptionImagePath,
    string? PatientIdCardImagePath,
    int DispensedByUserId,
    string DispensedByUserName,
    DateTime DispensedAt,
    string? Notes);
