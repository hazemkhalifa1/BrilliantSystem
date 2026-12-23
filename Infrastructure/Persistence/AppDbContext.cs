using BrilliantSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext that extends the Identity database model with our
/// application entities. Keyed on Guid for both users and roles.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<ProductWarehouse> ProductWarehouses => Set<ProductWarehouse>();

    public DbSet<NotificationSubscription> NotificationSubscriptions => Set<NotificationSubscription>();

    public DbSet<UserDeviceToken> UserDeviceTokens => Set<UserDeviceToken>();

    public DbSet<Shift> Shifts => Set<Shift>();

    public DbSet<SalesData> SalesDatas => Set<SalesData>();

    public DbSet<Sequence> Sequences => Set<Sequence>();

    public DbSet<DailyAttendanceLog> DailyAttendanceLogs => Set<DailyAttendanceLog>();

    public DbSet<Bank> Banks => Set<Bank>();

    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Workflow> Workflows => Set<Workflow>();

    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();

    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Applies every IEntityTypeConfiguration<TEntity> in this assembly.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Rename the default Identity tables to cleaner names.
        builder.Entity<ApplicationUser>(e => e.ToTable("Users"));
        builder.Entity<IdentityRole<Guid>>(e => e.ToTable("Roles"));
        builder.Entity<IdentityUserRole<Guid>>(e => e.ToTable("UserRoles"));
        builder.Entity<IdentityUserClaim<Guid>>(e => e.ToTable("UserClaims"));
        builder.Entity<IdentityUserLogin<Guid>>(e => e.ToTable("UserLogins"));
        builder.Entity<IdentityRoleClaim<Guid>>(e => e.ToTable("RoleClaims"));
        builder.Entity<IdentityUserToken<Guid>>(e => e.ToTable("UserTokens"));

        // Add Configurations
        builder.Entity<OrderItem>().Property(e => e.Quantity).HasPrecision(18, 4);
        builder.Entity<ProductWarehouse>().Property(e => e.Stock).HasPrecision(18, 4);
        builder.Entity<Supplier>().Property(e => e.Amount).HasPrecision(18, 4);
        builder.Entity<InventoryTransactions>().Property(e => e.Quantity).HasPrecision(18, 4);
        builder.Entity<MonetaryCategory>().Property(e => e.Category).HasPrecision(18, 4);
        builder.Entity<JournalEntry>()
                    .Property(j => j.EntryNumber)
                    .ValueGeneratedOnAdd();

        builder.Entity<SalesData>()
    .OwnsMany(s => s.ProjectFiles, file =>
    {
        file.ToTable("SalesDataProjectFiles"); // optional if not using JSON/table splitting
        file.WithOwner().HasForeignKey("SalesDataId");
        file.Property(f => f.Id).ValueGeneratedOnAdd();
    });


        builder.Entity<Sequence>(e =>
        {
            e.HasKey(s => s.Key);
            e.Property(s => s.Key).HasMaxLength(64);
            e.Property(s => s.CurrentValue).IsRequired();
        });

    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Central place where the CreatedAt/UpdatedAt audit columns are
    /// populated, so entities never have to do it themselves.
    /// </summary>
    private void ApplyAuditInfo()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = null;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}
