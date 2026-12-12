using Pharmacy.Application.DTOs.Prescriptions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Mappings;

public static class PrescriptionMappings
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
