using Microsoft.EntityFrameworkCore;
using ApiBack.Domain.Entities;

namespace ApiBack.Infrastructure.Data
{

  public class ApiDbContext : DbContext
  {
    public ApiDbContext(DbContextOptions<ApiDbContext> options)
        : base(options)
    {
    }

    public DbSet<Products> Products { get; set; }
    public DbSet<Users> Users { get; set; }
    public DbSet<ProductStock> ProductStocks { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Products>(entity =>
      {
        entity.HasKey(p => p.ProductId);
      });


      modelBuilder.Entity<Users>(entity =>
      {
        entity.HasKey(u => u.UserId);
      });

      modelBuilder.Entity<Supplier>(entity =>
      {
        entity.HasKey(s => s.SupplierId);
      });

    }
  }
}