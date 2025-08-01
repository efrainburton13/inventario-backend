public class CreateProductDto
{
  public string Name { get; set; } = null!;
  public string? Description { get; set; }

  public string SupplierName { get; set; } = null!;
  public int Stock { get; set; }
  public decimal Price { get; set; }
}

public class GetProductDto
{
  public int ProductId { get; set; }
  public string Name { get; set; } = null!;
  public string? Description { get; set; }

  public List<ProductStockDto> ProductStocks { get; set; } = new();
}

public class ProductStockDto
{
  public int SupplierId { get; set; }
  public string SupplierName { get; set; } = null!;
  public int Stock { get; set; }
  public decimal Price { get; set; }
}