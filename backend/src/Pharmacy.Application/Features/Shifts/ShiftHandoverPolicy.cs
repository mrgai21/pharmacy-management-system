using Pharmacy.Application.Common.Errors;

namespace Pharmacy.Application.Features.Shifts;

/// <summary>
/// Handing the drawer to the next employee (FR-6). The counted cash becomes the next shift's float, so
/// the rules that matter are: the count is a real number, the drawer goes to someone else, and that
/// person is not already holding another drawer.
/// </summary>
public static class ShiftHandoverPolicy
{
    public static Error? ValidateCountedCash(decimal countedCash) =>
        countedCash < 0
            ? Error.Validation("countedCash", "النقدية المعدودة لا يمكن أن تكون سالبة.")
            : null;

    public static Error? ValidateReceiver(int receiverId, int currentHolderId) =>
        receiverId == currentHolderId
            ? Error.Validation("toUserId", "لا يمكن تسليم الدرج لنفس الشخص الذي يفتح الوردية.")
            : null;

    public static Error? ValidateReceiverIsFree(bool receiverAlreadyHasOpenShift) =>
        receiverAlreadyHasOpenShift
            ? Error.Conflict("المستخدم المستلم لديه وردية مفتوحة بالفعل. أغلقها قبل التسليم.")
            : null;
}
