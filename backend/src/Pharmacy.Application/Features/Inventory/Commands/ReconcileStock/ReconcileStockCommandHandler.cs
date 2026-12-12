using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Inventory.Commands.ReconcileStock;

public sealed class ReconcileStockCommandHandler(
    IInventoryStockRepository stock, IUserRepository users, ICurrentUser currentUser,
    IDateTimeProvider clock, IUnitOfWork unitOfWork) : ICommandHandler<ReconcileStockCommand, StockAdjustmentDto>
{
    public async Task<Result<StockAdjustmentDto>> HandleAsync(ReconcileStockCommand command, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId || await users.FindByIdAsync(userId, cancellationToken) is not { IsActive: true } user)
            return Error.Unauthorized("حساب الموظف غير متاح.");

        if (command.ExpectedQuantity is not { } expected || !StockCountPolicy.IsValidCount(expected))
            return Error.Validation("expectedQuantity", "الكمية المسجلة غير صالحة. حدّث بيانات الدفعة.");
        if (command.CountedQuantity is not { } counted || !StockCountPolicy.IsValidCount(counted))
            return Error.Validation("countedQuantity", "أدخل كمية غير سالبة، بثلاث منازل عشرية على الأكثر.");
        var reason = command.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 300)
            return Error.Validation("reason", "أدخل سبب التسوية (300 حرف على الأكثر).");

        var batch = await stock.GetForAdjustmentAsync(command.StockId, cancellationToken);
        if (batch is null)
            return Error.NotFound("دفعة المخزون غير موجودة.");
        if (batch.Quantity != expected)
            return Error.Conflict("تغيّرت الكمية منذ فتح التسوية. حدّث المخزون وراجع العد قبل الحفظ.");
        if (expected == counted)
            return Error.Validation("countedQuantity", "لا يوجد فرق بين الكمية المعدودة والكمية المسجلة.");

        var entry = new StockAdjustment
        {
            StockId = batch.Id, User = user, UserId = userId, RecordedAt = clock.UtcNow,
            PreviousQuantity = batch.Quantity, CountedQuantity = counted, Reason = reason
        };
        batch.Quantity = counted;
        stock.AddAdjustment(entry);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entry.ToDto();
    }
}
