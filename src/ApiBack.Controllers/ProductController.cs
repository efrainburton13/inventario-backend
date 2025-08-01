using ApiBack.Domain.Entities;
using ApiBack.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiBack.Controllers.ProductController
{
  [Authorize]
  [ApiController]
  [Route("api/[controller]")]
  public class ProductController : ControllerBase
  {
    private readonly ApiDbContext _context;

    public ProductController(ApiDbContext context)
    {
      _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetProductDto>>> GetProducts()
    {
      var products = await _context.Products
        .Include(p => p.ProductStocks)
        .ToListAsync();

      var result = products.Select(p => new GetProductDto
      {
        ProductId = p.ProductId,
        Name = p.Name,
        Description = p.Description,

        ProductStocks = p.ProductStocks.Select(ps => new ProductStockDto
        {
          Stock = ps.Stock,
          SupplierName = ps.SupplierName,
          SupplierId = ps.SupplierId,
          Price = ps.Price
        }).ToList()
      });

      return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Products>> CreateProduct([FromBody] CreateProductDto request)
    {
      var existingSupplier = await _context.Suppliers
          .FirstOrDefaultAsync(s => s.Name == request.SupplierName);

      if (existingSupplier == null)
      {
        existingSupplier = new Supplier
        {
          Name = request.SupplierName
        };
        _context.Suppliers.Add(existingSupplier);
        await _context.SaveChangesAsync();
      }

      var existingProduct = await _context.Products
          .Include(p => p.ProductStocks)
          .FirstOrDefaultAsync(p => p.Name == request.Name);

      if (existingProduct == null)
      {
        var newProduct = new Products
        {
          Name = request.Name,
          Description = request.Description,
          ProductStocks = new List<ProductStock>
            {
                new ProductStock
                {
                    SupplierId = existingSupplier.SupplierId,
                    SupplierName = existingSupplier.Name,
                    Stock = request.Stock,
                    Price = request.Price
                }
            }
        };

        _context.Products.Add(newProduct);
      }
      else
      {
        var existingStock = existingProduct.ProductStocks
            .FirstOrDefault(ps => ps.SupplierId == existingSupplier.SupplierId);

        if (existingStock == null)
        {
          var productStock = new ProductStock
          {
            ProductId = existingProduct.ProductId,
            SupplierId = existingSupplier.SupplierId,
            SupplierName = existingSupplier.Name,
            Stock = request.Stock,
            Price = request.Price
          };

          _context.ProductStocks.Add(productStock);
        }
        else
        {
          existingStock.Stock = request.Stock;
          existingStock.Price = request.Price;
        }
      }

      await _context.SaveChangesAsync();

      return Ok(new { message = "Producto procesado correctamente." });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Products>> GetProductById(int id)
    {
      var product = await _context.Products.FindAsync(id);

      if (product == null) return NotFound();

      return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Products>> UpdateProduct(int productId, CreateProductDto updatedProduct)
    {
      /*       if (productId != updatedProduct.productId)
              return BadRequest(); */

      var existingProduct = await _context.Products.FindAsync(productId);
      if (existingProduct == null)
        return NotFound();

      existingProduct.Name = updatedProduct.Name;
      existingProduct.Description = updatedProduct.Description;

      _context.Entry(existingProduct).State = EntityState.Modified;

      try
      {
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!_context.Products.Any(e => e.ProductId == productId))
          return NotFound();
        else
          throw;
      }

      return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Products>> DeleteProduct(int id)
    {
      var product = await _context.Products.FindAsync(id);
      if (product == null)
        return NotFound();

      _context.Products.Remove(product);
      await _context.SaveChangesAsync();

      return NoContent();
    }
  }
}