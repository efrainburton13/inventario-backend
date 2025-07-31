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
  }
}