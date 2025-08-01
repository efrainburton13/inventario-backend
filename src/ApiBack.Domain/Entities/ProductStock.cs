using ApiBack.Domain.Entities;

public class ProductStock
{
  public int ProductStockId { get; set; }
  public int ProductId { get; set; }
  public Products Product { get; set; } = null!;
  public int SupplierId { get; set; }
  public string SupplierName { get; set; } = null!;
  public Supplier Supplier { get; set; } = null!;
  public int Stock { get; set; }
  public decimal Price { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

