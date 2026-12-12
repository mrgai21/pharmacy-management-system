using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Prescriptions;

namespace Pharmacy.Application.Features.Prescriptions.Queries.GetPrescription;

public sealed record GetPrescriptionQuery(int Id) : IQuery<PrescriptionDto>;

public sealed record GetPrescriptionImageQuery(int Id, PrescriptionImageKind Kind)
    : IQuery<StoredFileContent>;
