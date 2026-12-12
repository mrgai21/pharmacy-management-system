using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Customers;

/// <summary>One line of a patient's statement, with the balance as it stood after that line.</summary>
public sealed record CustomerCreditEntryDto(
    int Id,
    DateTime Date,
    CustomerCreditEntryType Type,
    string TypeLabel,
    string? Reference,
    decimal Amount,
    decimal Balance,
    string? Note,
    string UserName);

/// <summary>
/// A patient's account as the counter sees it: what they owe now, what the limit leaves them, and the
/// statement for the period asked for. OpeningBalance is the balance before the period started, so the
/// running balance on every line adds up.
/// </summary>
public sealed record CustomerAccountDto(
    int CustomerId,
    string Code,
    string FullName,
    string? Phone,
    bool IsActive,
    decimal CreditLimit,
    decimal? AvailableCredit,
    decimal Balance,
    decimal OpeningBalance,
    decimal TotalCharges,
    decimal TotalPayments,
    DateTime? From,
    DateTime? To,
    IReadOnlyList<CustomerCreditEntryDto> Entries);

/// <summary>A payment taken at the counter against what the patient owes.</summary>
public sealed record RecordPaymentRequest(decimal Amount, PaymentType Method, string? Note);

/// <summary>A correction an administrator makes to an account: positive raises what is owed, negative lowers it.</summary>
public sealed record AdjustAccountRequest(decimal Amount, string Note);
