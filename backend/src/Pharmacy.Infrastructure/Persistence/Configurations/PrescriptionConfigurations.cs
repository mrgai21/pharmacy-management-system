using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.Property(x => x.PrescriptionImagePath).IsRequired();

        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.ItemId);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.Prescriptions)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Prescriptions)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.DispensedByUser)
            .WithMany(x => x.DispensedPrescriptions)
            .HasForeignKey(x => x.DispensedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
