using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Prescriptions.Commands.CreatePrescription;

public sealed class CreatePrescriptionCommandHandler
    : ICommandHandler<CreatePrescriptionCommand, PrescriptionDto>
{
    private const long MaxImageBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg", "image/png", "image/webp", "image/heic", "application/pdf"
    ];

    private readonly IPrescriptionRepository _prescriptions;
    private readonly IItemRepository _items;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IFileStorage _files;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public CreatePrescriptionCommandHandler(
        IPrescriptionRepository prescriptions,
        IItemRepository items,
        IReferenceDataRepository referenceData,
        IFileStorage files,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock)
    {
        _prescriptions = prescriptions;
        _items = items;
        _referenceData = referenceData;
        _files = files;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Result<PrescriptionDto>> HandleAsync(
        CreatePrescriptionCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لتسجيل روشتة.");
        }

        var errors = new Dictionary<string, string[]>();

        var item = await _items.GetByIdAsync(command.ItemId, cancellationToken);

        if (item is null)
        {
            errors["itemId"] = ["الصنف غير موجود."];
        }

        if (!await _referenceData.CustomerExistsAsync(command.CustomerId, cancellationToken))
        {
            errors["customerId"] = ["العميل غير موجود."];
        }

        ValidateImage(command.PrescriptionImage, "prescriptionImage", required: true, errors);
        ValidateImage(command.PatientIdCardImage, "patientIdCardImage", required: false, errors);

        if (command.PatientIdCardNumber is { Length: > 60 })
        {
            errors["patientIdCardNumber"] = ["رقم بطاقة الشخصية أطول من 60 حرف."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var folder = $"prescriptions/{_clock.UtcNow:yyyy}/{_clock.UtcNow:MM}";

        var prescriptionImage = await _files.SaveAsync(command.PrescriptionImage, folder, cancellationToken);

        StoredFile? idCardImage = null;

        try
        {
            if (command.PatientIdCardImage is not null)
            {
                idCardImage = await _files.SaveAsync(command.PatientIdCardImage, folder, cancellationToken);
            }
        }
        catch
        {
            // Do not leave the first image behind if the second one cannot be stored.
            await _files.DeleteAsync(prescriptionImage.RelativePath, CancellationToken.None);
            throw;
        }

        var prescription = new Prescription
        {
            ItemId = command.ItemId,
            CustomerId = command.CustomerId,
            PrescriptionImagePath = prescriptionImage.RelativePath,
            PatientIdCardImagePath = idCardImage?.RelativePath,
            PatientIdCardNumber = string.IsNullOrWhiteSpace(command.PatientIdCardNumber)
                ? null
                : command.PatientIdCardNumber.Trim(),
            DispensedByUserId = userId,
            DispensedAt = _clock.UtcNow,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim()
        };

        _prescriptions.Add(prescription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _prescriptions.GetByIdAsync(prescription.Id, cancellationToken);

        return saved!.ToDto();
    }

    private static void ValidateImage(
        Common.Abstractions.UploadedFile? file,
        string field,
        bool required,
        Dictionary<string, string[]> errors)
    {
        if (file is null)
        {
            if (required)
            {
                errors[field] = ["صورة الروشتة مطلوبة."];
            }

            return;
        }

        if (file.Length <= 0)
        {
            errors[field] = ["الملف فارغ."];
            return;
        }

        if (file.Length > MaxImageBytes)
        {
            errors[field] = ["حجم الملف أكبر من 10 ميجابايت."];
            return;
        }

        if (!AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            errors[field] = [$"نوع الملف غير مدعوم ({file.ContentType}). المسموح: JPG, PNG, WEBP, HEIC, PDF."];
        }
    }
}
