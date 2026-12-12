using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Prescriptions.Queries.GetPrescriptions;
using Pharmacy.Application.Features.Prescriptions;
using Pharmacy.Application.Features.Prescriptions.Commands.CreatePrescription;
using Pharmacy.Application.Features.Prescriptions.Queries.GetPrescription;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// Prescriptions for scheduled medicines: the record, and the two images it keeps.
/// The images are served from file storage; the database holds only their paths.
/// </summary>
[Route("api/prescriptions")]
public sealed class PrescriptionsController : ApiControllerBase
{
    private const long MaxUploadBytes = 12 * 1024 * 1024;

    private readonly ISender _sender;

    public PrescriptionsController(ISender sender) => _sender = sender;

    /// <summary>
    /// Files a prescription: the item, the patient, the prescription image, and optionally the
    /// patient's identity card image and number.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<PrescriptionListItemDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetPrescriptionsQuery(search, page, pageSize), cancellationToken));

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
                await _sender.SendAsync(command, cancellationToken),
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
        FromResult(await _sender.SendAsync(new GetPrescriptionQuery(id), cancellationToken));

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

        var result = await _sender.SendAsync(new GetPrescriptionImageQuery(id, imageKind), cancellationToken);

        if (result.IsFailure)
        {
            return ProblemResponse(result.Error!);
        }

        var file = result.Value;

        return File(file.Content, file.ContentType, file.FileName, enableRangeProcessing: true);
    }
}
