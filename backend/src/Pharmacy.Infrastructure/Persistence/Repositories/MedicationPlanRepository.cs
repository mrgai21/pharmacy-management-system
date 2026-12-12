using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class MedicationPlanRepository : IMedicationPlanRepository
{
    private readonly PharmacyDbContext _db;

    public MedicationPlanRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<MedicationPlan>> ListAsync(
        int? customerId,
        CancellationToken cancellationToken) =>
        await _db.MedicationPlans
            .AsNoTracking()
            .Include(plan => plan.Customer)
            .Include(plan => plan.Item)
            .Where(plan => customerId == null || plan.CustomerId == customerId)
            .OrderByDescending(plan => plan.Id)
            .Take(200)
            .ToListAsync(cancellationToken);

    public Task<MedicationPlan?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.MedicationPlans
            .Include(plan => plan.Customer)
            .Include(plan => plan.Item)
            .FirstOrDefaultAsync(plan => plan.Id == id, cancellationToken);

    public Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken) =>
        _db.Customers.FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);

    public Task<Item?> GetItemAsync(int id, CancellationToken cancellationToken) =>
        _db.Items.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public void Add(MedicationPlan plan) => _db.MedicationPlans.Add(plan);
}
