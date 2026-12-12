using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Configurations;

public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.Property(x => x.OccurredAt).IsRequired();
        builder.Property(x => x.UserName).IsRequired();
        builder.Property(x => x.Action).IsRequired();
        builder.Property(x => x.Summary).IsRequired();

        // The screen reads newest first and filters by date.
        builder.HasIndex(x => x.OccurredAt);
        builder.HasIndex(x => new { x.UserId, x.OccurredAt });
    }
}
