using CRNProductManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CRNProductManagementAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("Product");
            e.HasKey(p => p.Id);
            e.Property(p => p.ProductName).IsRequired().HasMaxLength(255);
            e.Property(p => p.CreatedBy).IsRequired().HasMaxLength(100);
            e.Property(p => p.CreatedOn).HasColumnType("datetime");
            e.Property(p => p.ModifiedBy).HasMaxLength(100);
            e.Property(p => p.ModifiedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<Item>(e =>
        {
            e.ToTable("Item");
            e.HasKey(i => i.Id);
            e.HasOne(i => i.Product)
             .WithMany(p => p.Items)
             .HasForeignKey(i => i.ProductId);
        });
    }
}