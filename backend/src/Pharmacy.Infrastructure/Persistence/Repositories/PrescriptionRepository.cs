using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class PrescriptionRepository : IPrescriptionRepository
{
    private readonly PharmacyDbContext _db;

    public PrescriptionRepository(PharmacyDbContext db) => _db = db;

    public async Task<PagedResult<PrescriptionListRow>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _db.Prescriptions.AsNoTracking();

        if (search is { Length: > 0 })
        {
            query = query.Where(prescription =>
                prescription.Customer.FullName.Contains(search) ||
                (prescription.Customer.Phone != null && prescription.Customer.Phone.Contains(search)) ||
                prescription.Item.NameAr.Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(prescription => prescription.DispensedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(prescription => new PrescriptionListRow(
                prescription.Id,
                prescription.Item.NameAr,
                prescription.Customer.FullName,
                prescription.Customer.Phone ?? string.Empty,
                prescription.DispensedAt,
                prescription.DispensedByUser.Employee != null
                    ? prescription.DispensedByUser.Employee.FullName
                    : prescription.DispensedByUser.UserName,
                prescription.Notes,
                prescription.SalesInvoiceItem != null))
            .ToListAsync(cancellationToken);

        return new PagedResult<PrescriptionListRow>(items, page, pageSize, total);
    }

    public Task<Prescription?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Prescriptions
            .Include(p => p.Item)
            .Include(p => p.Customer)
            .Include(p => p.DispensedByUser)
                .ThenInclude(u => u.Employee)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public void Add(Prescription prescription) => _db.Prescriptions.Add(prescription);
}
