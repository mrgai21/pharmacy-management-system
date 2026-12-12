using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class CustomerCreditEntryConfiguration : IEntityTypeConfiguration<CustomerCreditEntry>
{
    public void Configure(EntityTypeBuilder<CustomerCreditEntry> builder)
    {
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(40);

        // Every statement read is "this patient, in this period".
        builder.HasIndex(x => new { x.CustomerId, x.EntryDate });

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.CreditEntries)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Shift)
            .WithMany()
            .HasForeignKey(x => x.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        // The account line points at the invoice or the return that caused it; neither may be deleted
        // from under it.
        builder.HasOne(x => x.SalesInvoice)
            .WithMany()
            .HasForeignKey(x => x.SalesInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SalesReturn)
            .WithMany()
            .HasForeignKey(x => x.SalesReturnId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
