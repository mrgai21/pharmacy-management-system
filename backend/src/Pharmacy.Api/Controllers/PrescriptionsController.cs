using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Prescriptions;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// Prescriptions for scheduled medicines: the record, and the two images it keeps.
/// The images are served from file storage; the database holds only their paths.
/// </summary>
[Route("api/prescriptions")]
public sealed class PrescriptionsController : ApiControllerBase
{
    private const long MaxUploadBytes = 12 * 1024 * 1024;

    private readonly ICommandHandler<CreatePrescriptionCommand, PrescriptionDto> _create;
    private readonly IQueryHandler<GetPrescriptionQuery, PrescriptionDto> _get;
    private readonly IQueryHandler<GetPrescriptionImageQuery, StoredFileContent> _getImage;

    public PrescriptionsController(
        ICommandHandler<CreatePrescriptionCommand, PrescriptionDto> create,
        IQueryHandler<GetPrescriptionQuery, PrescriptionDto> get,
        IQueryHandler<GetPrescriptionImageQuery, StoredFileContent> getImage)
    {
        _create = create;
        _get = get;
        _getImage = getImage;
    }

    /// <summary>
    /// Files a prescription: the item, the patient, the prescription image, and optionally the
    /// patient's identity card image and number.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [RequestSizeLimit(MaxUploadBytes)]
    [ProducesResponseType<PrescriptionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromForm] int itemId,
        [FromForm] int customerId,
        [FromForm] string? patientIdCardNumber,
        [FromForm] string? notes,
        IFormFile prescriptionImage,
        IFormFile? patientIdCardImage,
        CancellationToken cancellationToken)
    {
        if (prescriptionImage is null)
        {
            ModelState.AddModelError(nameof(prescriptionImage), "صورة الروشتة مطلوبة.");
            return ValidationProblem(ModelState);
        }

        await using var prescriptionStream = prescriptionImage.OpenReadStream();

        Stream? idCardStream = null;

        try
        {
            idCardStream = patientIdCardImage?.OpenReadStream();

            var command = new CreatePrescriptionCommand(
                itemId,
                customerId,
                patientIdCardNumber,
                notes,
                new UploadedFile(prescriptionStream, prescriptionImage.FileName, prescriptionImage.ContentType, prescriptionImage.Length),
                patientIdCardImage is null || idCardStream is null
                    ? null
                    : new UploadedFile(idCardStream, patientIdCardImage.FileName, patientIdCardImage.ContentType, patientIdCardImage.Length));

            return FromResult(
                await _create.HandleAsync(command, cancellationToken),
                StatusCodes.Status201Created);
        }
        finally
        {
            if (idCardStream is not null)
            {
                await idCardStream.DisposeAsync();
            }
        }
    }

    /// <summary>The prescription record: item, patient, identity card number, who dispensed it and when.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PrescriptionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await _get.HandleAsync(new GetPrescriptionQuery(id), cancellationToken));

    /// <summary>Returns the stored image: the prescription itself, or the patient's identity card.</summary>
    [HttpGet("{id:int}/images/{kind}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImage(
        int id,
        string kind,
        CancellationToken cancellationToken)
    {
        var imageKind = kind.Equals("id-card", StringComparison.OrdinalIgnoreCase)
            ? PrescriptionImageKind.PatientIdCard
            : PrescriptionImageKind.Prescription;

        var result = await _getImage.HandleAsync(new GetPrescriptionImageQuery(id, imageKind), cancellationToken);

        if (result.IsFailure)
        {
            return ProblemResponse(result.Error!);
        }

        var file = result.Value;

        return File(file.Content, file.ContentType, file.FileName, enableRangeProcessing: true);
    }
}
