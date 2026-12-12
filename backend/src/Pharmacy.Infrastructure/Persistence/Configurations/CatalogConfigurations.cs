using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.Property(x => x.Name).IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();
    }
}

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.Property(x => x.NameAr).IsRequired();
        builder.Property(x => x.Code).IsRequired();

        builder.Property(x => x.Category).HasConversion<string>().HasMaxLength(60);
        builder.Property(x => x.SubCategory).HasConversion<string>().HasMaxLength(60);
        builder.Property(x => x.UsageMethod).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.Origin).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.MaxUnit).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.MidUnit).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.MinUnit).HasConversion<string>().HasMaxLength(40);

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
        builder.HasIndex(x => x.NameAr);
        builder.HasIndex(x => x.Category);

        builder.HasOne(x => x.Company)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ActiveIngredientConfiguration : IEntityTypeConfiguration<ActiveIngredient>
{
    public void Configure(EntityTypeBuilder<ActiveIngredient> builder)
    {
        builder.Property(x => x.Name).IsRequired();
        builder.HasIndex(x => x.Name).IsUnique();
    }
}

public sealed class ItemActiveIngredientConfiguration : IEntityTypeConfiguration<ItemActiveIngredient>
{
    public void Configure(EntityTypeBuilder<ItemActiveIngredient> builder)
    {
        builder.HasKey(x => new { x.ItemId, x.ActiveIngredientId });

        builder.HasOne(x => x.Item)
            .WithMany(x => x.ActiveIngredients)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ActiveIngredient)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.ActiveIngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.Property(x => x.IsActive).HasDefaultValue(true).HasSentinel(true);
        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.Code).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
{
    public void Configure(EntityTypeBuilder<SupplierPayment> builder)
    {
        builder.Property(x => x.Method).HasConversion<string>().HasMaxLength(30);

        // A supplier's statement is read as "this supplier, in this period".
        builder.HasIndex(x => new { x.SupplierId, x.PaymentDate });

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.Property(x => x.Key).IsRequired();
    }
}
