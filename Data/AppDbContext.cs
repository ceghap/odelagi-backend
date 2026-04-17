using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Models;
using Odelagi.Backend.Services;

namespace Odelagi.Backend.Data;

public class AppDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    // EF Core Design Time Tools (like migrations) don't always pass the ITenantProvider correctly without explicit wiring,
    // but the ASP.NET Core DI handles it. We use a base constructor here for safety.
    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider = null!) : base(options) 
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantSetting> TenantSettings { get; set; }
    public DbSet<TenantUser> TenantUsers { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Stamp> Stamps { get; set; }
    public DbSet<MarketingLog> MarketingLogs { get; set; }
    public DbSet<Plan> Plans { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        var tenantId = _tenantProvider?.TenantId;

        // Composite Key for TenantUser
        modelBuilder.Entity<TenantUser>()
            .HasKey(tu => new { tu.TenantId, tu.UserId });
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.PhoneNumber)
            .IsUnique();
            
        modelBuilder.Entity<Tenant>()
            .HasIndex(t => t.SubdomainPrefix)
            .IsUnique();
            
        modelBuilder.Entity<Branch>()
            .HasIndex(b => b.QrCodeKey)
            .IsUnique();

        // 🛡️ Global Query Filters to isolate Tenant data inherently
        modelBuilder.Entity<Branch>().HasQueryFilter(b => tenantId == null || b.TenantId == tenantId);
        modelBuilder.Entity<TenantSetting>().HasQueryFilter(ts => tenantId == null || ts.TenantId == tenantId);
        modelBuilder.Entity<TenantUser>().HasQueryFilter(tu => tenantId == null || tu.TenantId == tenantId);
        modelBuilder.Entity<MarketingLog>().HasQueryFilter(ml => tenantId == null || ml.TenantId == tenantId);
        
        // Stamp doesn't have TenantId directly on it. We filter based on Branch.
        modelBuilder.Entity<Stamp>().HasQueryFilter(s => tenantId == null || s.Branch!.TenantId == tenantId);

        // Seed 2 Default Platform Plans
        modelBuilder.Entity<Plan>().HasData(
            new Plan { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Free Plan", MaxUsers = 100 },
            new Plan { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Pro Plan", MaxUsers = 9999999 }
        );
    }
}
