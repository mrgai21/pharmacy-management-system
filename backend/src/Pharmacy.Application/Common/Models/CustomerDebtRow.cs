namespace Pharmacy.Application.Common.Models;

/// <summary>One line of the debt report: what a patient owes, and the limit they were given.</summary>
public sealed record CustomerDebtRow(
    int CustomerId,
    string Code,
    string FullName,
    string? Phone,
    decimal CreditLimit,
    decimal Balance,
    DateTime? LastEntryDate);
