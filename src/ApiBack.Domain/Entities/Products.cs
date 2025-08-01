namespace ApiBack.Domain.Entities
{
  public class Products
  {
    public int ProductId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
    public ICollection<Users> FavoritedProducts { get; set; } = new List<Users>();
  }

}