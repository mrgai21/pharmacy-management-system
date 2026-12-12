using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Models;

namespace PharmacyBridge.Data;

/// <summary>Storage for the reminders the bridge has accepted. A local SQLite file by default.</summary>
public class BridgeDbContext : DbContext
{
    public BridgeDbContext(DbContextOptions<BridgeDbContext> options) : base(options)
    {
    }

    public DbSet<PatientReminder> Reminders => Set<PatientReminder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var reminder = modelBuilder.Entity<PatientReminder>();

        reminder.Property(x => x.PatientName).IsRequired().HasMaxLength(200);
        reminder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(30);
        reminder.Property(x => x.MedicineName).IsRequired().HasMaxLength(250);
        reminder.Property(x => x.Dose).IsRequired().HasMaxLength(120);
        reminder.Property(x => x.SourceScheduleId).HasMaxLength(80);

        reminder.HasIndex(x => new { x.Status, x.NextReminderTime });
        reminder.HasIndex(x => new { x.SourceScheduleId, x.NextReminderTime }).IsUnique();
    }
}
