using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Prescriptions;

public sealed record GetPrescriptionQuery(int Id) : IQuery<PrescriptionDto>;

public sealed record GetPrescriptionImageQuery(int Id, PrescriptionImageKind Kind)
    : IQuery<StoredFileContent>;
