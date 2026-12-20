using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Reports.Commands.SetOwnerAccount;

public sealed class SetOwnerAccountCommandHandler
    : ICommandHandler<SetOwnerAccountCommand, OwnerAccountDto>
{
    private readonly IFinancialReportSharer _sharer;

    public SetOwnerAccountCommandHandler(IFinancialReportSharer sharer) => _sharer = sharer;

    public async Task<Result<OwnerAccountDto>> HandleAsync(
        SetOwnerAccountCommand command,
        CancellationToken cancellationToken)
    {
        var errors = OwnerAccountPolicy.Validate(command.UserName, command.Password);

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var result = await _sharer.SetOwnerAccountAsync(
            command.UserName!.Trim(),
            command.Password!,
            cancellationToken);

        return result.Saved
            ? new OwnerAccountDto(true, result.Message)
            : Error.Validation("bridge", result.Message ?? "تعذر إنشاء حساب صاحب الصيدلية على الخدمة الأونلاين.");
    }
}
