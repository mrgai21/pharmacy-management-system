using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class InventoryAlertConfiguration : IEntityTypeConfiguration<InventoryAlert>
{
    public void Configure(EntityTypeBuilder<InventoryAlert> builder)
    {
        builder.Property(a => a.Kind).HasConversion<string>().HasMaxLength(32);
        builder.HasIndex(a => a.ConditionKey).IsUnique().HasFilter("[ResolvedAt] IS NULL");
        builder.HasIndex(a => a.RaisedAt);
        builder.HasOne(a => a.Item).WithMany().HasForeignKey(a => a.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Branch).WithMany().HasForeignKey(a => a.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<InventoryStock>().WithMany().HasForeignKey(a => a.StockId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InventoryAlertReadConfiguration : IEntityTypeConfiguration<InventoryAlertRead>
{
    public void Configure(EntityTypeBuilder<InventoryAlertRead> builder)
    {
        builder.HasKey(a => new { a.AlertId, a.UserId });
        builder.HasOne(a => a.Alert).WithMany(a => a.Reads).HasForeignKey(a => a.AlertId);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
