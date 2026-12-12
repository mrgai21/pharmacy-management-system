using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly PharmacyDbContext _db;

    public CustomerRepository(PharmacyDbContext db) => _db = db;

    public async Task<PagedResult<Customer>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.Customers
            .AsNoTracking()
            .Include(customer => customer.Conditions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(customer =>
                customer.FullName.Contains(term) ||
                customer.Code.Contains(term) ||
                (customer.Phone != null && customer.Phone.Contains(term)));
        }

        var total = await query.CountAsync(cancellationToken);

        var customers = await query
            .OrderBy(customer => customer.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Customer>(customers, page, pageSize, total);
    }

    public async Task<string> NextCodeAsync(CancellationToken cancellationToken)
    {
        const string prefix = "CUS-";

        var last = await _db.Customers
            .Where(customer => customer.Code.StartsWith(prefix))
            .OrderByDescending(customer => customer.Code)
            .Select(customer => customer.Code)
            .FirstOrDefaultAsync(cancellationToken);

        var next = 1;

        if (last is not null && int.TryParse(last.AsSpan(prefix.Length), out var parsed))
        {
            next = parsed + 1;
        }

        return $"{prefix}{next:D4}";
    }

    public void Add(Customer customer) => _db.Customers.Add(customer);

    public Task<Customer?> GetWithConditionsAsync(int id, CancellationToken cancellationToken) =>
        _db.Customers
            .Include(customer => customer.Conditions)
            .FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);
}
