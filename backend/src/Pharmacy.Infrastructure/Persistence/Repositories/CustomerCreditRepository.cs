using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

/// <summary>The patient account ledger, read straight from the entries so the balance always matches the statement.</summary>
public sealed class CustomerCreditRepository : ICustomerCreditRepository
{
    private const string ReceiptPrefix = "RCP-";

    private readonly PharmacyDbContext _db;

    public CustomerCreditRepository(PharmacyDbContext db) => _db = db;

    public async Task<decimal> GetBalanceAsync(int customerId, CancellationToken cancellationToken) =>
        await _db.CustomerCreditEntries
            .Where(entry => entry.CustomerId == customerId)
            .SumAsync(entry => (decimal?)entry.Amount, cancellationToken) ?? 0m;

    public async Task<decimal> GetBalanceBeforeAsync(int customerId, DateTime before, CancellationToken cancellationToken) =>
        await _db.CustomerCreditEntries
            .Where(entry => entry.CustomerId == customerId && entry.EntryDate < before)
            .SumAsync(entry => (decimal?)entry.Amount, cancellationToken) ?? 0m;

    public async Task<IReadOnlyList<CustomerCreditEntry>> GetEntriesAsync(
        int customerId,
        DateTime? from,
        DateTime? toExclusive,
        CancellationToken cancellationToken)
    {
        var query = _db.CustomerCreditEntries
            .AsNoTracking()
            .Include(entry => entry.User)
            .ThenInclude(user => user.Employee)
            .Where(entry => entry.CustomerId == customerId);

        if (from is { } start)
        {
            query = query.Where(entry => entry.EntryDate >= start);
        }

        if (toExclusive is { } end)
        {
            query = query.Where(entry => entry.EntryDate < end);
        }

        return await query
            .OrderBy(entry => entry.EntryDate)
            .ThenBy(entry => entry.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> GetBalancesAsync(
        IReadOnlyList<int> customerIds,
        CancellationToken cancellationToken)
    {
        if (customerIds.Count == 0)
        {
            return new Dictionary<int, decimal>();
        }

        var rows = await _db.CustomerCreditEntries
            .Where(entry => customerIds.Contains(entry.CustomerId))
            .GroupBy(entry => entry.CustomerId)
            .Select(group => new { CustomerId = group.Key, Balance = group.Sum(entry => entry.Amount) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(row => row.CustomerId, row => row.Balance);
    }

    public async Task<string> NextReceiptNumberAsync(DateTime date, CancellationToken cancellationToken)
    {
        var prefix = $"{ReceiptPrefix}{date:yyyyMMdd}-";

        var last = await _db.CustomerCreditEntries
            .Where(entry => entry.Reference != null && entry.Reference.StartsWith(prefix))
            .OrderByDescending(entry => entry.Reference)
            .Select(entry => entry.Reference!)
            .FirstOrDefaultAsync(cancellationToken);

        var next = 1;

        if (last is not null && int.TryParse(last.AsSpan(prefix.Length), out var parsed))
        {
            next = parsed + 1;
        }

        return $"{prefix}{next:D4}";
    }

    public async Task<IReadOnlyList<CustomerDebtRow>> GetDebtsAsync(CancellationToken cancellationToken)
    {
        var totals = await _db.CustomerCreditEntries
            .GroupBy(entry => entry.CustomerId)
            .Select(group => new
            {
                CustomerId = group.Key,
                Balance = group.Sum(entry => entry.Amount),
                LastEntryDate = group.Max(entry => (DateTime?)entry.EntryDate)
            })
            .Where(row => row.Balance > 0)
            .ToListAsync(cancellationToken);

        if (totals.Count == 0)
        {
            return [];
        }

        var ids = totals.Select(row => row.CustomerId).ToList();

        var customers = await _db.Customers
            .AsNoTracking()
            .Where(customer => ids.Contains(customer.Id))
            .Select(customer => new { customer.Id, customer.Code, customer.FullName, customer.Phone, customer.CreditLimit })
            .ToListAsync(cancellationToken);

        return totals
            .Join(
                customers,
                total => total.CustomerId,
                customer => customer.Id,
                (total, customer) => new CustomerDebtRow(
                    customer.Id,
                    customer.Code,
                    customer.FullName,
                    customer.Phone,
                    customer.CreditLimit,
                    total.Balance,
                    total.LastEntryDate))
            .OrderByDescending(row => row.Balance)
            .ToList();
    }

    public void Add(CustomerCreditEntry entry) => _db.CustomerCreditEntries.Add(entry);
}
