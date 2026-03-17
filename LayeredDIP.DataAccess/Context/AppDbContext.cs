using LayeredDIP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LayeredDIP.DataAccess.Context;

// EF Core DbContext — pure DataAccess concern
// Business layer never sees this class
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.Category).IsRequired().HasMaxLength(100);
            e.Property(p => p.IsActive).HasDefaultValue(true);
        });
    }
}
