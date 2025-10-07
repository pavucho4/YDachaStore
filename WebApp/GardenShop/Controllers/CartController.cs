using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using GardenShop.Services;
using GardenShop.ViewModels;
using System.Security.Claims;
using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using WebApp.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GardenShop.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CartController> _logger;
    private readonly IEmailService _emailService;

    public CartController(ApplicationDbContext context, ILogger<CartController> logger, IEmailService emailService)
    {
        _context = context;
        _logger = logger;
        _emailService = emailService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var product = await _context.Products.FindAsync(productId);

        if (product == null)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = false, message = "Товар не найден" });
            }
            return NotFound();
        }

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem == null)
        {
            cartItem = new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            };
            _context.CartItems.Add(cartItem);
        }
        else
        {
            cartItem.Quantity += quantity;
        }

        await _context.SaveChangesAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return Json(new { success = true, message = "Товар добавлен в корзину" });
        }
        
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem != null)
        {
            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Checkout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            TempData["ErrorMessage"] = "Ваша корзина пуста";
            return RedirectToAction("Index");
        }

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(OrderViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
        {
            return RedirectToAction("Index");
        }

        // Создаем новый заказ
        var order = new Order
        {
            UserId = userId,
            CustomerName = model.Name,
            CustomerPhone = model.Phone,
            CustomerEmail = model.Email,
            Street = model.Street,
            City = model.City,
            Region = model.Region,
            PostalCode = model.PostalCode,
            Notes = model.Notes,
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

        // Добавляем заказ в базу данных
        _context.Orders.Add(order);

        // Сохраняем заказ
        await _context.SaveChangesAsync();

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

        TempData["SuccessMessage"] = "Заказ успешно оформлен!";
        return RedirectToAction("Details", "Orders", new { id = order.Id });
    }
} 