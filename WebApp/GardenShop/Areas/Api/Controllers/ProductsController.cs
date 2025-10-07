using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;

using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace GardenShop.Areas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : BaseApiController
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetProducts([FromQuery] int? categoryId = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var products = await query.ToListAsync();

        var result = products.Select(p => new
        {
            id = p.Id,
            name = p.Name,
            description = p.Description,
            price = p.Price,
            categoryId = p.CategoryId,
            category = p.Category == null ? null : new
            {
                id = p.Category.Id,
                name = p.Category.Name,
                description = p.Category.Description,
                createdAt = p.Category.CreatedAt
            },
            imageUrl = p.ImageUrl,
            isAvailable = p.IsAvailable,
            stockQuantity = p.StockQuantity,
            createdAt = p.CreatedAt
        }).ToList();

        return result;
    }

    // GET: api/Products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return new
        {
            id = product.Id,
            name = product.Name,
            description = product.Description,
            price = product.Price,
            categoryId = product.CategoryId,
            category = product.Category == null ? null : new
            {
                id = product.Category.Id,
                name = product.Category.Name,
                description = product.Category.Description,
                createdAt = product.Category.CreatedAt
            },
            imageUrl = product.ImageUrl,
            isAvailable = product.IsAvailable,
            stockQuantity = product.StockQuantity,
            createdAt = product.CreatedAt
        };
    }

    // POST: api/Products
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/Products/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        _context.Entry(product).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Products/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
} 