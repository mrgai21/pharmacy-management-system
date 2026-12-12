using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Prescriptions;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Prescriptions.Queries.GetPrescription;

public sealed class GetPrescriptionQueryHandler : IQueryHandler<GetPrescriptionQuery, PrescriptionDto>
{
    private readonly IPrescriptionRepository _prescriptions;

    public GetPrescriptionQueryHandler(IPrescriptionRepository prescriptions) => _prescriptions = prescriptions;

    public async Task<Result<PrescriptionDto>> HandleAsync(
        GetPrescriptionQuery query,
        CancellationToken cancellationToken)
    {
        var prescription = await _prescriptions.GetByIdAsync(query.Id, cancellationToken);

        return prescription is null
            ? Error.NotFound($"لا توجد روشتة بالرقم {query.Id}.")
            : prescription.ToDto();
    }
}

public sealed class GetPrescriptionImageQueryHandler
    : IQueryHandler<GetPrescriptionImageQuery, StoredFileContent>
{
    private readonly IPrescriptionRepository _prescriptions;
    private readonly IFileStorage _files;

    public GetPrescriptionImageQueryHandler(IPrescriptionRepository prescriptions, IFileStorage files)
    {
        _prescriptions = prescriptions;
        _files = files;
    }

    public async Task<Result<StoredFileContent>> HandleAsync(
        GetPrescriptionImageQuery query,
        CancellationToken cancellationToken)
    {
        var prescription = await _prescriptions.GetByIdAsync(query.Id, cancellationToken);

        if (prescription is null)
        {
            return Error.NotFound($"لا توجد روشتة بالرقم {query.Id}.");
        }

        var path = query.Kind == PrescriptionImageKind.PatientIdCard
            ? prescription.PatientIdCardImagePath
            : prescription.PrescriptionImagePath;

        if (string.IsNullOrWhiteSpace(path))
        {
            return Error.NotFound("لا توجد صورة محفوظة لهذا العنصر.");
        }

        var content = await _files.OpenReadAsync(path, cancellationToken);

        return content is null
            ? Error.NotFound("الملف غير موجود في التخزين.")
            : content;
    }
}
