using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Models;

namespace Odelagi.Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Stamp> Stamps { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Define simple indexes and uniqueness
        modelBuilder.Entity<User>()
            .HasIndex(u => u.PhoneNumber)
            .IsUnique();
            
        modelBuilder.Entity<Tenant>()
            .HasIndex(t => t.SubdomainPrefix)
            .IsUnique();
            
        modelBuilder.Entity<Branch>()
            .HasIndex(b => b.QrCodeKey)
            .IsUnique();
    }
}
