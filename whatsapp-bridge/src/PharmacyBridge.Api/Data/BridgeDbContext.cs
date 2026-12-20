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

    public DbSet<ReportSnapshot> ReportSnapshots => Set<ReportSnapshot>();

    public DbSet<OwnerAccount> OwnerAccounts => Set<OwnerAccount>();

    public DbSet<OwnerSession> OwnerSessions => Set<OwnerSession>();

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

        var snapshot = modelBuilder.Entity<ReportSnapshot>();

        snapshot.Property(x => x.BranchName).HasMaxLength(200);
        snapshot.Property(x => x.PayloadJson).IsRequired();
        snapshot.HasIndex(x => x.PublicId).IsUnique();
        snapshot.HasIndex(x => x.GeneratedAtUtc);

        var owner = modelBuilder.Entity<OwnerAccount>();

        owner.Property(x => x.UserName).IsRequired().HasMaxLength(80);
        owner.Property(x => x.PasswordHash).IsRequired().HasMaxLength(400);
        owner.HasIndex(x => x.UserName).IsUnique();

        var session = modelBuilder.Entity<OwnerSession>();

        session.Property(x => x.TokenHash).IsRequired().HasMaxLength(80);
        session.HasIndex(x => x.TokenHash).IsUnique();
    }
}
