using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>
/// The patient account ledger: what was charged to the account, what was paid against it, and the
/// balance the counter shows (FR-CUS-01, FR-CUS-02).
/// </summary>
public interface ICustomerCreditRepository
{
    Task<decimal> GetBalanceAsync(int customerId, CancellationToken cancellationToken);

    /// <summary>The balance as it stood before a moment, so a statement can start from it.</summary>
    Task<decimal> GetBalanceBeforeAsync(int customerId, DateTime before, CancellationToken cancellationToken);

    /// <summary>The lines of a statement: <paramref name="from"/> is included and <paramref name="to"/> is
    /// not, so the caller passes the midnight after the last day it wants.</summary>
    Task<IReadOnlyList<CustomerCreditEntry>> GetEntriesAsync(
        int customerId,
        DateTime? from,
        DateTime? toExclusive,
        CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<int, decimal>> GetBalancesAsync(
        IReadOnlyList<int> customerIds,
        CancellationToken cancellationToken);

    /// <summary>Next free receipt number, following the RCP-20261212-0001 pattern.</summary>
    Task<string> NextReceiptNumberAsync(DateTime date, CancellationToken cancellationToken);

    /// <summary>Every patient who owes something, largest debt first.</summary>
    Task<IReadOnlyList<CustomerDebtRow>> GetDebtsAsync(CancellationToken cancellationToken);

    void Add(CustomerCreditEntry entry);
}
