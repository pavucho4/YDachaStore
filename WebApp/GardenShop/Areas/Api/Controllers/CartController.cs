using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;
using WebApp.Services;
using Microsoft.Extensions.Logging;
using GardenShop.Areas.Api.Models;

namespace GardenShop.Areas.Api.Controllers;

[Area("Api")]
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<CartController> _logger;

    public CartController(ApplicationDbContext context, IEmailService emailService, ILogger<CartController> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    // GET: api/Cart/items
    [HttpGet("items")]
    public async Task<ActionResult<IEnumerable<object>>> GetCartItems()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var result = cartItems.Select(item => new
        {
            id = item.Id,
            productId = item.ProductId,
            quantity = item.Quantity,
            addedAt = item.AddedAt,
            updatedAt = item.UpdatedAt,
            unitPrice = item.Product != null ? decimal.Round(item.Product.Price, 2) : 0.0M,
            totalPrice = item.Product != null ? decimal.Round(item.Product.Price * item.Quantity, 2) : 0.0M,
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

    // GET: api/Cart (оставляем для обратной совместимости)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetCart()
    {
        return await GetCartItems();
    }

    // POST: api/Cart/items
    [HttpPost("items")]
    public async Task<ActionResult<object>> AddToCartItems([FromBody] AddToCartModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Проверяем существование пользователя
        var user = await _context.Users
            .Include(u => u.CartItems)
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

        var existingItem = await _context.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == model.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += model.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ошибка при обновлении количества", details = ex.Message });
            }
            
            return Ok(new
            {
                id = existingItem.Id,
                productId = existingItem.ProductId,
                quantity = existingItem.Quantity,
                addedAt = existingItem.AddedAt,
                updatedAt = existingItem.UpdatedAt,
                unitPrice = existingItem.Product != null ? decimal.Round(existingItem.Product.Price, 2) : 0.0M,
                totalPrice = existingItem.Product != null ? decimal.Round(existingItem.Product.Price * existingItem.Quantity, 2) : 0.0M,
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

        var cartItem = new CartItem
        {
            UserId = userId,
            ProductId = model.ProductId,
            Quantity = model.Quantity,
            AddedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.CartItems.Add(cartItem);
        
        try
        {
            await _context.SaveChangesAsync();
            await _context.Entry(cartItem)
                .Reference(c => c.Product)
                .LoadAsync();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Ошибка при сохранении данных", details = ex.Message });
        }

        return CreatedAtAction(nameof(GetCartItems), new { id = cartItem.Id }, new
        {
            id = cartItem.Id,
            productId = cartItem.ProductId,
            quantity = cartItem.Quantity,
            addedAt = cartItem.AddedAt,
            updatedAt = cartItem.UpdatedAt,
            unitPrice = decimal.Round(product.Price, 2),
            totalPrice = decimal.Round(product.Price * cartItem.Quantity, 2),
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

    // POST: api/Cart (оставляем для обратной совместимости)
    [HttpPost]
    public async Task<ActionResult<object>> AddToCart([FromBody] AddToCartModel model)
    {
        return await AddToCartItems(model);
    }

    // PUT: api/Cart/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCartItem(int id, CartItem cartItem)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (id != cartItem.Id)
        {
            return BadRequest(new { message = "Неверный ID корзины" });
        }

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (existingItem == null)
        {
            return NotFound(new { message = "Элемент корзины не найден" });
        }

        existingItem.Quantity = cartItem.Quantity;
        existingItem.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CartItemExists(id))
            {
                return NotFound(new { message = "Элемент корзины не найден" });
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Cart/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCartItem(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (cartItem == null)
        {
            return NotFound(new { message = "Элемент корзины не найден" });
        }

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Товар удален из корзины" });
    }

    // DELETE: api/Cart
    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Корзина очищена" });
    }

    // POST: api/Cart/checkout
    [HttpPost("checkout")]
    public async Task<ActionResult<object>> Checkout([FromBody] OrderViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            return BadRequest(new { message = "Корзина пуста" });
        }

        // Создаем новый заказ
        var order = new Order
        {
            UserId = userId,
            CustomerName = model?.Name ?? "Не указано",
            CustomerPhone = model?.Phone ?? "Не указано",
            CustomerEmail = model?.Email ?? "Не указано",
            Street = model?.Street ?? "Не указано",
            City = model?.City ?? "Не указано",
            Region = model?.Region ?? "Не указано",
            PostalCode = model?.PostalCode ?? "Не указано",
            Notes = model?.Notes,
            Status = "Processing",
            CreatedAt = DateTime.UtcNow,
            OrderItems = cartItems.Select(ci => new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                UnitPrice = ci.Product.Price
            }).ToList()
        };

        // Вычисляем общую стоимость заказа
        order.TotalPrice = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);

        _context.Orders.Add(order);

        // Очищаем корзину
        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();

        // Отправляем уведомление на email
        try
        {
            await _emailService.SendOrderConfirmationAsync(order, cartItems);
        }
        catch (Exception ex)
        {
            // Логируем ошибку, но не прерываем процесс оформления заказа
            _logger.LogError(ex, "Failed to send order confirmation email");
        }

        return Ok(new { message = "Заказ успешно оформлен", orderId = order.Id });
    }

    private bool CartItemExists(int id)
    {
        return _context.CartItems.Any(e => e.Id == id);
    }
} 