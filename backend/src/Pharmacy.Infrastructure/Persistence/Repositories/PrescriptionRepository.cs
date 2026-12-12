using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class PrescriptionRepository : IPrescriptionRepository
{
    private readonly PharmacyDbContext _db;

    public PrescriptionRepository(PharmacyDbContext db) => _db = db;

    public Task<Prescription?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Prescriptions
            .Include(p => p.Item)
            .Include(p => p.Customer)
            .Include(p => p.DispensedByUser)
                .ThenInclude(u => u.Employee)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public void Add(Prescription prescription) => _db.Prescriptions.Add(prescription);
}
