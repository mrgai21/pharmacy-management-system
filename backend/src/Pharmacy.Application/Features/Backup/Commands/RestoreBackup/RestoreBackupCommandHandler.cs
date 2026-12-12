using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Backup.Commands.RestoreBackup;

public sealed class RestoreBackupCommandHandler : ICommandHandler<RestoreBackupCommand, RestoreSummaryDto>
{
    /// <summary>The schema version this build writes and can read.</summary>
    private const int SupportedSchemaVersion = 1;

    private readonly IBackupRepository _backup;
    private readonly IUnitOfWork _unitOfWork;

    public RestoreBackupCommandHandler(IBackupRepository backup, IUnitOfWork unitOfWork)
    {
        _backup = backup;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RestoreSummaryDto>> HandleAsync(
        RestoreBackupCommand command,
        CancellationToken cancellationToken)
    {
        var backup = command.Backup;

        if (backup.Data is null)
        {
            return Error.Validation("backup", "الملف لا يحتوي على بيانات.");
        }

        if (backup.SchemaVersion != SupportedSchemaVersion)
        {
            return Error.Validation(
                "backup",
                $"إصدار النسخة الاحتياطية {backup.SchemaVersion} غير مدعوم؛ هذا الإصدار يقرأ الإصدار {SupportedSchemaVersion}.");
        }

        if (await _backup.HasDataAsync(cancellationToken))
        {
            return Error.Conflict("قاعدة البيانات تحتوي على بيانات بالفعل. الاستعادة تعمل على قاعدة بيانات فارغة فقط.");
        }

        var summary = await _backup.RestoreAsync(backup, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return summary;
    }
}
