using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class TradeInConfiguration : IEntityTypeConfiguration<TradeIn>
{
    public void Configure(EntityTypeBuilder<TradeIn> builder)
    {
        builder.HasIndex(x => x.Date);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany()
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Shift)
            .WithMany()
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        // The invoice belongs to the exchange, but deleting one must not silently delete the other.
        builder.HasOne(x => x.SalesInvoice)
            .WithMany()
            .HasForeignKey(x => x.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TradeInItemConfiguration : IEntityTypeConfiguration<TradeInItem>
{
    public void Configure(EntityTypeBuilder<TradeInItem> builder)
    {
        builder.Property(x => x.Unit).HasConversion<string>().HasMaxLength(40);

        builder.HasOne(x => x.TradeIn)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.TradeInId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Item)
            .WithMany()
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InventoryStock)
            .WithMany()
            .HasForeignKey(x => x.InventoryStockId)
            .OnDelete(DeleteBehavior.Restrict);

        // The same medicine may come in twice on one exchange (two boxes, two expiries).
        builder.HasIndex(x => new { x.TradeInId, x.ItemId });
    }
}
