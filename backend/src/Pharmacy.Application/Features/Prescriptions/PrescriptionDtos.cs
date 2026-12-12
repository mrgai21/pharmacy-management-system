using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Prescriptions;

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

internal static class PrescriptionMappings
{
    public static PrescriptionDto ToDto(this Prescription prescription) => new(
        prescription.Id,
        prescription.ItemId,
        prescription.Item.NameAr,
        prescription.CustomerId,
        prescription.Customer.FullName,
        prescription.PatientIdCardNumber,
        prescription.PrescriptionImagePath,
        prescription.PatientIdCardImagePath,
        prescription.DispensedByUserId,
        prescription.DispensedByUser.Employee?.FullName ?? prescription.DispensedByUser.UserName,
        prescription.DispensedAt,
        prescription.Notes);
}

/// <summary>Which of the two stored images to return.</summary>
public enum PrescriptionImageKind
{
    Prescription = 0,
    PatientIdCard = 1
}
