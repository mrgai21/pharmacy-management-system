namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Commits the changes a handler made through the repositories.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
