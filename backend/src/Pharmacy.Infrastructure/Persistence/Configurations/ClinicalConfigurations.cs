using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Services;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint("CK_Customers_PositiveCreditLimit", "[CreditLimit] > 0"));
        builder.Property(x => x.CreditLimit).HasDefaultValue(CustomerCreditPolicy.DefaultCreditLimit);
        builder.Property(x => x.FullName).IsRequired();
        builder.Property(x => x.Code).IsRequired();

        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.Phone);
        builder.HasIndex(x => x.FullName);
    }
}

public sealed class CustomerConditionConfiguration : IEntityTypeConfiguration<CustomerCondition>
{
    public void Configure(EntityTypeBuilder<CustomerCondition> builder)
    {
        builder.Property(x => x.ChronicDisease).HasConversion<string>().HasMaxLength(40);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Conditions)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // A patient has each disease once.
        builder.HasIndex(x => new { x.CustomerId, x.ChronicDisease }).IsUnique();
    }
}

public sealed class MedicationPlanConfiguration : IEntityTypeConfiguration<MedicationPlan>
{
    public void Configure(EntityTypeBuilder<MedicationPlan> builder)
    {
        builder.Property(x => x.DoseUnit).HasConversion<string>().HasMaxLength(40);

        builder.HasIndex(x => new { x.CustomerId, x.IsActive });

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.MedicationPlans)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.MedicationPlans)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.MedicationPlans)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SalesInvoiceItem)
            .WithMany(x => x.MedicationPlans)
            .HasForeignKey(x => x.SalesInvoiceItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class DiseaseConfiguration : IEntityTypeConfiguration<Disease>
{
    public void Configure(EntityTypeBuilder<Disease> builder)
    {
        builder.Property(x => x.NameEn).IsRequired();
        builder.HasIndex(x => x.NameEn).IsUnique();
    }
}

public sealed class MonographConfiguration : IEntityTypeConfiguration<Monograph>
{
    public void Configure(EntityTypeBuilder<Monograph> builder)
    {
        builder.Property(x => x.ScientificName).IsRequired();
        builder.HasIndex(x => x.ScientificName).IsUnique();
    }
}

public sealed class DiseaseMonographConfiguration : IEntityTypeConfiguration<DiseaseMonograph>
{
    public void Configure(EntityTypeBuilder<DiseaseMonograph> builder)
    {
        builder.HasOne(x => x.Disease)
            .WithMany(x => x.Monographs)
            .HasForeignKey(x => x.DiseaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Monograph)
            .WithMany(x => x.Diseases)
            .HasForeignKey(x => x.MonographId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
