using ElectroScanAI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Electroscann_ai.Data;

public class ElectroscannDbContext : DbContext
{
    public ElectroscannDbContext(DbContextOptions<ElectroscannDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Electrician> Electricians => Set<Electrician>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<AIScan> AIScans => Set<AIScan>();
    public DbSet<ScanResult> ScanResults => Set<ScanResult>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WireCalculation> WireCalculations => Set<WireCalculation>();
    public DbSet<MarketRate> MarketRates => Set<MarketRate>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SQLite cannot aggregate decimals natively. Store them as doubles so
        // Sum/GroupBy projections work reliably on every provider.
        if (Database.IsSqlite())
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(decimal))
                    {
                        property.SetValueConverter(
                            new ValueConverter<decimal, double>(value => (double)value, value => (decimal)value));
                    }
                    else if (property.ClrType == typeof(decimal?))
                    {
                        property.SetValueConverter(
                            new ValueConverter<decimal?, double?>(
                                value => value.HasValue ? (double)value.Value : null,
                                value => value.HasValue ? (decimal)value.Value : null));
                    }
                }
            }
        }

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Role);
        });

        modelBuilder.Entity<Electrician>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithOne(u => u.ElectricianProfile)
                .HasForeignKey<Electrician>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.UserId).IsUnique();
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasOne(c => c.User)
                .WithOne(u => u.CompanyProfile)
                .HasForeignKey<Company>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => c.UserId).IsUnique();
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasOne(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(j => j.Status);
        });

        // Avoid multiple cascade paths: User -> Company -> Job -> Application
        // and User -> Electrician -> Application.
        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasOne(a => a.Job)
                .WithMany(j => j.JobApplications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Electrician)
                .WithMany(e => e.JobApplications)
                .HasForeignKey(a => a.ElectricianId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new { a.JobId, a.ElectricianId }).IsUnique();
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasOne(r => r.Reviewer)
                .WithMany()
                .HasForeignKey(r => r.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Electrician)
                .WithMany(e => e.Reviews)
                .HasForeignKey(r => r.ElectricianId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AIScan>(entity =>
        {
            entity.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(s => s.Results)
                .WithOne(r => r.AIScan)
                .HasForeignKey(r => r.AIScanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Subscription)
                .WithMany()
                .HasForeignKey(p => p.SubscriptionId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WireCalculation>(entity =>
        {
            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
