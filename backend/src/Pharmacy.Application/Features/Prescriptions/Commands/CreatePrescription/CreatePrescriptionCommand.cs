using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Prescriptions.Commands.CreatePrescription;

/// <summary>
/// Files a prescription for a scheduled medicine. The images are saved through the file storage and
/// only their paths are recorded.
/// </summary>
public sealed record CreatePrescriptionCommand(
    int ItemId,
    int CustomerId,
    string? PatientIdCardNumber,
    string? Notes,
    UploadedFile PrescriptionImage,
    UploadedFile? PatientIdCardImage) : ICommand<PrescriptionDto>;
