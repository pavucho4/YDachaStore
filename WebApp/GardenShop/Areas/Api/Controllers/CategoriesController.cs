using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace GardenShop.Areas.Api.Controllers;

public class CategoriesController : BaseApiController
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetCategories()
    {
        var categories = await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();

        var result = categories.Select(c => new
        {
            id = c.Id,
            name = c.Name,
            description = c.Description,
            imageUrl = c.ImageUrl,
            createdAt = c.CreatedAt,
            updatedAt = c.UpdatedAt,
            products = (c.Products == null ? new List<object>() : c.Products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                description = p.Description,
                price = p.Price,
                imageUrl = p.ImageUrl,
                isAvailable = p.IsAvailable,
                stockQuantity = p.StockQuantity,
                createdAt = p.CreatedAt
            }).Cast<object>().ToList())
        }).ToList();

        return result;
    }

    // GET: api/Categories/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetCategory(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return new
        {
            id = category.Id,
            name = category.Name,
            description = category.Description,
            imageUrl = category.ImageUrl,
            createdAt = category.CreatedAt,
            updatedAt = category.UpdatedAt,
            products = (category.Products == null ? new List<object>() : category.Products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                description = p.Description,
                price = p.Price,
                imageUrl = p.ImageUrl,
                isAvailable = p.IsAvailable,
                stockQuantity = p.StockQuantity,
                createdAt = p.CreatedAt
            }).Cast<object>().ToList())
        };
    }

    // POST: api/Categories
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Category>> CreateCategory(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    // PUT: api/Categories/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(int id, Category category)
    {
        if (id != category.Id)
        {
            return BadRequest();
        }

        _context.Entry(category).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CategoryExists(id))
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

    // DELETE: api/Categories/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CategoryExists(int id)
    {
        return _context.Categories.Any(e => e.Id == id);
    }
} 