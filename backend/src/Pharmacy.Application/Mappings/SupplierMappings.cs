using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Mappings;

public static class SupplierMappings
{
    public static SupplierDto ToDto(this Supplier row) =>
        new(row.Id, row.Code, row.Name, row.Phone1, row.Address, row.Phone2, row.BranchCode, row.IsActive);
}
