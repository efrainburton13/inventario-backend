public class Supplier
{
  public int SupplierId { get; set; }
  public string Name { get; set; } = null!;
  public ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
}