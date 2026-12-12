using Pharmacy.Application.DTOs.Shifts;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Mappings;

public static class ShiftMappings
{
    public static ShiftDto ToDto(this Shift shift, string openedByName) => new(
        shift.Id,
        shift.OpenedBy,
        openedByName,
        shift.OpenedAt,
        shift.OpeningCash,
        shift.ClosedAt,
        shift.ExpectedCash,
        shift.CountedCash,
        shift.Difference,
        shift.ClosedAt is null);
}
