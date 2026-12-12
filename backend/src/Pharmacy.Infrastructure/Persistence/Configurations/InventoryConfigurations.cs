using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
    {
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
        builder.HasIndex(x => x.InvoiceDate);

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.PurchaseInvoices)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.PurchaseInvoices)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany(x => x.PurchaseInvoices)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PurchaseInvoiceItemConfiguration : IEntityTypeConfiguration<PurchaseInvoiceItem>
{
    public void Configure(EntityTypeBuilder<PurchaseInvoiceItem> builder)
    {
        builder.Property(x => x.UnitUsed).HasConversion<string>().HasMaxLength(40);

        builder.HasOne(x => x.PurchaseInvoice)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.PurchaseInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.PurchaseItems)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class InventoryStockConfiguration : IEntityTypeConfiguration<InventoryStock>
{
    public void Configure(EntityTypeBuilder<InventoryStock> builder)
    {
        builder.Property(x => x.Quantity).IsConcurrencyToken();
        builder.HasIndex(x => new { x.ItemId, x.BranchId, x.ExpDate });
        builder.HasIndex(x => x.ExpDate);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.Stocks)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany(x => x.Stocks)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PurchaseInvoiceItem)
            .WithMany(x => x.Stocks)
            .HasForeignKey(x => x.PurchaseInvoiceItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.GeneralReturnItem)
            .WithOne(x => x.Stock)
            .HasForeignKey<InventoryStock>(x => x.GeneralReturnItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SalesInvoiceConfiguration : IEntityTypeConfiguration<SalesInvoice>
{
    public void Configure(EntityTypeBuilder<SalesInvoice> builder)
    {
        builder.Property(x => x.InvoiceNo).IsRequired();
        builder.Property(x => x.PaymentType).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);

        builder.HasIndex(x => x.InvoiceNo).IsUnique();
        builder.HasIndex(x => x.InvoiceDate);

        // The sales screen filters by branch and date, the shift report reads by shift, and the
        // customer history reads by customer. These three cover those paths.
        builder.HasIndex(x => new { x.BranchId, x.InvoiceDate });
        builder.HasIndex(x => x.ShiftId);
        builder.HasIndex(x => x.CustomerId);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Shift)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Branch)
            .WithMany(x => x.SalesInvoices)
            .HasForeignKey(x => x.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<SalesInvoiceItem>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
    {
        builder.Property(x => x.SelectedUnit).HasConversion<string>().HasMaxLength(40);

        // A prescription may be used on one sale line only.
        builder.HasIndex(x => x.PrescriptionId).IsUnique().HasFilter("[PrescriptionId] IS NOT NULL");

        builder.HasOne(x => x.Prescription)
            .WithOne(x => x.SalesInvoiceItem)
            .HasForeignKey<SalesInvoiceItem>(x => x.PrescriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SalesInvoice)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.SalesItems)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SalesInvoiceItemStockConfiguration : IEntityTypeConfiguration<SalesInvoiceItemStock>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceItemStock> builder)
    {
        builder.HasKey(x => new { x.SalesInvoiceItemId, x.InventoryStockId });

        builder.HasOne(x => x.SalesInvoiceItem)
            .WithMany(x => x.StockAllocations)
            .HasForeignKey(x => x.SalesInvoiceItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.InventoryStock)
            .WithMany(x => x.SalesAllocations)
            .HasForeignKey(x => x.InventoryStockId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class StockAdjustmentConfiguration : IEntityTypeConfiguration<StockAdjustment>
{
    public void Configure(EntityTypeBuilder<StockAdjustment> builder)
    {
        builder.HasIndex(x => new { x.StockId, x.RecordedAt });
        builder.HasOne(x => x.Stock).WithMany().HasForeignKey(x => x.StockId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
