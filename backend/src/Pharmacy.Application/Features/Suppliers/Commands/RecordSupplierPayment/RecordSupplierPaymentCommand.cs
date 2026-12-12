using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Suppliers.Commands.RecordSupplierPayment;

/// <summary>Money paid to a supplier, against the balance its invoices left.</summary>
public sealed record RecordSupplierPaymentCommand(
    int SupplierId,
    decimal Amount,
    DateTime? Date,
    string? Method,
    string? Reference,
    string? Notes) : ICommand<SupplierBalanceDto>;
