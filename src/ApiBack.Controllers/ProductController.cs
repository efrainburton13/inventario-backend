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
    public async Task<ActionResult<IEnumerable<Products>>> GetProducts()
    {
      var products = await _context.Products.ToListAsync();
      return Ok(products);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Products>> CreateProduct([FromBody] CreateProductDto dto)
    {
      var product = new Products
      {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price
      };

      _context.Products.Add(product);
      await _context.SaveChangesAsync();

      return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Products>> GetProductById(int id)
    {
      var product = await _context.Products.FindAsync(id);

      if (product == null) return NotFound();

      return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Products>> UpdateProduct(int id, CreateProductDto updatedProduct)
    {
      /*       if (id != updatedProduct.Id)
              return BadRequest(); */

      var existingProduct = await _context.Products.FindAsync(id);
      if (existingProduct == null)
        return NotFound();

      existingProduct.Name = updatedProduct.Name;
      existingProduct.Price = updatedProduct.Price;
      existingProduct.Description = updatedProduct.Description;

      _context.Entry(existingProduct).State = EntityState.Modified;

      try
      {
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!_context.Products.Any(e => e.Id == id))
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