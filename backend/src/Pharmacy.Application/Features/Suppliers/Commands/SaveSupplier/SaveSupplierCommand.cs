using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Suppliers.Commands.SaveSupplier;

public sealed record SaveSupplierCommand(int? Id, SaveSupplierRequest Details) : ICommand<SupplierDto>;

public sealed class SaveSupplierCommandHandler(ISupplierRepository suppliers, IUnitOfWork work)
    : ICommandHandler<SaveSupplierCommand, SupplierDto>
{
    public async Task<Result<SupplierDto>> HandleAsync(SaveSupplierCommand command, CancellationToken ct)
    {
        var details = command.Details;
        var errors = SupplierDetailsPolicy.Validate(details);
        if (errors.Count > 0) return Error.Validation(errors);

        var row = command.Id is { } id ? await suppliers.GetByIdAsync(id, ct) : new Supplier();
        if (row is null) return Error.NotFound("المورد غير موجود.");
        var code = details.Code!.Trim().ToUpperInvariant();
        if (await suppliers.CodeExistsAsync(code, command.Id, ct))
            return Error.Validation("code", "كود المورد مستخدم بالفعل.");
        row.Code = code;
        row.Name = details.Name!.Trim();
        row.BranchCode = Clean(details.BranchCode);
        row.Phone1 = Clean(details.Phone);
        row.Phone2 = Clean(details.Phone2);
        row.Address = Clean(details.Address);
        row.IsActive = details.IsActive;
        if (command.Id is null) suppliers.Add(row);
        await work.SaveChangesAsync(ct);
        return row.ToDto();
    }

    private static string? Clean(string? input) => string.IsNullOrWhiteSpace(input) ? null : input.Trim();
}

public static class SupplierDetailsPolicy
{
    public static Dictionary<string, string[]> Validate(SaveSupplierRequest details)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(details.Code) || details.Code.Trim().ToUpperInvariant().Length > 40)
            errors["code"] = ["أدخل كود المورد (40 حرفاً على الأكثر)."];
        if (string.IsNullOrWhiteSpace(details.Name) || details.Name.Trim().Length > 250)
            errors["name"] = ["أدخل اسم المورد (250 حرفاً على الأكثر)."];
        if (details.BranchCode?.Trim().Length > 40) errors["branchCode"] = ["كود الفرع أطول من 40 حرفاً."];
        if (details.Phone?.Trim().Length > 30) errors["phone"] = ["رقم الهاتف الأول أطول من 30 حرفاً."];
        if (details.Phone2?.Trim().Length > 30) errors["phone2"] = ["رقم الهاتف الثاني أطول من 30 حرفاً."];
        if (details.Address?.Trim().Length > 300) errors["address"] = ["العنوان أطول من 300 حرف."];
        return errors;
    }
}
