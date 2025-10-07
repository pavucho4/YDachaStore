using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;

namespace GardenShop.Areas.Api.Controllers;

[Area("Api")]
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public WishlistController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Wishlist/items
    [HttpGet("items")]
    public async Task<ActionResult<IEnumerable<object>>> GetWishlistItems()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlistItems = await _context.WishlistItems
            .Include(w => w.Product)
            .Where(w => w.UserId == userId)
            .ToListAsync();

        var result = wishlistItems.Select(item => new
        {
            id = item.Id,
            productId = item.ProductId,
            addedAt = item.AddedAt,
            product = item.Product == null ? null : new
            {
                id = item.Product.Id,
                name = item.Product.Name,
                description = item.Product.Description,
                price = decimal.Round(item.Product.Price, 2),
                imageUrl = item.Product.ImageUrl,
                isAvailable = item.Product.IsAvailable,
                stockQuantity = item.Product.StockQuantity
            }
        }).ToList();

        return result;
    }

    // GET: api/Wishlist (оставляем для обратной совместимости)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetWishlist()
    {
        return await GetWishlistItems();
    }

    // POST: api/Wishlist/items
    [HttpPost("items")]
    public async Task<ActionResult<object>> AddToWishlistItems([FromBody] AddToWishlistModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Проверяем существование пользователя
        var user = await _context.Users
            .Include(u => u.WishlistItems)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return BadRequest(new { message = "Пользователь не найден" });
        }

        var product = await _context.Products.FindAsync(model.ProductId);
        if (product == null)
        {
            return NotFound(new { message = "Товар не найден" });
        }

        var existingItem = await _context.WishlistItems
            .Include(w => w.Product)
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == model.ProductId);

        if (existingItem != null)
        {
            return Ok(new
            {
                id = existingItem.Id,
                productId = existingItem.ProductId,
                addedAt = existingItem.AddedAt,
                product = existingItem.Product == null ? null : new
                {
                    id = existingItem.Product.Id,
                    name = existingItem.Product.Name,
                    description = existingItem.Product.Description,
                    price = decimal.Round(existingItem.Product.Price, 2),
                    imageUrl = existingItem.Product.ImageUrl,
                    isAvailable = existingItem.Product.IsAvailable,
                    stockQuantity = existingItem.Product.StockQuantity
                }
            });
        }

        var wishlistItem = new WishlistItem
        {
            UserId = userId,
            ProductId = model.ProductId,
            AddedAt = DateTime.UtcNow
        };

        _context.WishlistItems.Add(wishlistItem);

        try
        {
            await _context.SaveChangesAsync();
            await _context.Entry(wishlistItem)
                .Reference(w => w.Product)
                .LoadAsync();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Ошибка при сохранении данных", details = ex.Message });
        }

        return CreatedAtAction(nameof(GetWishlistItems), new { id = wishlistItem.Id }, new
        {
            id = wishlistItem.Id,
            productId = wishlistItem.ProductId,
            addedAt = wishlistItem.AddedAt,
            product = new
            {
                id = product.Id,
                name = product.Name,
                description = product.Description,
                price = decimal.Round(product.Price, 2),
                imageUrl = product.ImageUrl,
                isAvailable = product.IsAvailable,
                stockQuantity = product.StockQuantity
            }
        });
    }

    // POST: api/Wishlist (оставляем для обратной совместимости)
    [HttpPost]
    public async Task<ActionResult<object>> AddToWishlist([FromBody] AddToWishlistModel model)
    {
        return await AddToWishlistItems(model);
    }

    // DELETE: api/Wishlist/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromWishlist(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlistItem = await _context.WishlistItems
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (wishlistItem == null)
        {
            return NotFound(new { message = "Товар не найден в избранном" });
        }

        _context.WishlistItems.Remove(wishlistItem);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Товар удален из избранного" });
    }

    // DELETE: api/Wishlist
    [HttpDelete]
    public async Task<IActionResult> ClearWishlist()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var wishlistItems = await _context.WishlistItems
            .Where(w => w.UserId == userId)
            .ToListAsync();

        _context.WishlistItems.RemoveRange(wishlistItems);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Список избранного очищен" });
    }
} 