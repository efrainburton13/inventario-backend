using Microsoft.EntityFrameworkCore;

namespace ApiBack.Domain.Entities
{
  public class Products
  {
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required decimal Price { get; set; }
    public ICollection<Users> FavoritedProducts { get; set; } = new List<Users>();
  }

}