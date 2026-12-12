using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class SalesReturnConfiguration : IEntityTypeConfiguration<SalesReturn>
{
    public void Configure(EntityTypeBuilder<SalesReturn> builder)
    {
        builder.HasOne(x => x.OriginalInvoice)
            .WithMany(x => x.SalesReturns)
            .HasForeignKey(x => x.OriginalInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.SalesReturns)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Shift)
            .WithMany(x => x.SalesReturns)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SalesReturnItemConfiguration : IEntityTypeConfiguration<SalesReturnItem>
{
    public void Configure(EntityTypeBuilder<SalesReturnItem> builder)
    {
        builder.HasOne(x => x.SalesReturn)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SalesReturnId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SalesInvoiceItem)
            .WithMany(x => x.SalesReturnItems)
            .HasForeignKey(x => x.SalesInvoiceItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Stock)
            .WithMany(x => x.SalesReturnItems)
            .HasForeignKey(x => x.StockId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class GeneralReturnConfiguration : IEntityTypeConfiguration<GeneralReturn>
{
    public void Configure(EntityTypeBuilder<GeneralReturn> builder)
    {
        builder.HasOne(x => x.User)
            .WithMany(x => x.GeneralReturns)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Shift)
            .WithMany(x => x.GeneralReturns)
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ExchangeInvoice)
            .WithMany(x => x.GeneralReturns)
            .HasForeignKey(x => x.ExchangeInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class GeneralReturnItemConfiguration : IEntityTypeConfiguration<GeneralReturnItem>
{
    public void Configure(EntityTypeBuilder<GeneralReturnItem> builder)
    {
        builder.Property(x => x.Unit).HasConversion<string>().HasMaxLength(40);

        builder.HasOne(x => x.GeneralReturn)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.GeneralReturnId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.GeneralReturnItems)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ShortageItemConfiguration : IEntityTypeConfiguration<ShortageItem>
{
    public void Configure(EntityTypeBuilder<ShortageItem> builder)
    {
        builder.HasOne(x => x.Item)
            .WithMany(x => x.ShortageItems)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.ShortageItems)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
