namespace Pharmacy.Application.DTOs.Shifts;

/// <summary>The closing report of the shift that ended and the shift that started in its place.</summary>
public sealed record ShiftHandoverDto(ShiftSummaryDto Closed, ShiftDto Opened);

/// <summary>A row of the shift history.</summary>
public sealed record ShiftListItemDto(
    int Id,
    string OpenedByName,
    DateTime OpenedAt,
    DateTime? ClosedAt,
    decimal OpeningCash,
    decimal? ExpectedCash,
    decimal? CountedCash,
    decimal? Difference,
    string? HandedOverToName,
    int SalesCount,
    decimal SalesTotal,
    bool IsOpen);

/// <summary>Someone the drawer can be handed to.</summary>
public sealed record ShiftReceiverDto(int Id, string DisplayName, string RoleLabel);

/// <summary>The handover form's body.</summary>
public sealed record HandoverShiftRequest(decimal CountedCash, int ToUserId);
