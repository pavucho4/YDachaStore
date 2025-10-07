using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using GardenShop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GardenShop.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private const string AdminPassword = "2365";
    private const string AdminSessionKey = "_IsAdmin";

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        if (HttpContext.Session.GetString(AdminSessionKey) == "true")
        {
            return RedirectToAction(nameof(Dashboard));
        }
        return View();
    }

    [HttpPost]
    public IActionResult Login(string password)
    {
        if (password == AdminPassword)
        {
            HttpContext.Session.SetString(AdminSessionKey, "true");
            return RedirectToAction(nameof(Dashboard));
        }
        
        ModelState.AddModelError("", "Неверный пароль");
        return View();
    }

    private bool IsAdmin()
    {
        return HttpContext.Session.GetString(AdminSessionKey) == "true";
    }

    public IActionResult Dashboard()
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        return View();
    }

    public async Task<IActionResult> Products()
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var products = await _context.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = categories;

        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> EditProduct(Product product)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        if (ModelState.IsValid)
        {
            _context.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = categories;
        return View(product);
    }

    public async Task<IActionResult> Categories()
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var categories = await _context.Categories.ToListAsync();
        return View(categories);
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost]
    public async Task<IActionResult> EditCategory(Category category)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        if (ModelState.IsValid)
        {
            _context.Update(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        return View(category);
    }

    public async Task<IActionResult> Users()
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var users = await _context.Users.ToListAsync();
        return View(users);
    }

    public async Task<IActionResult> Orders()
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.Status != "Cart")
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        if (!IsAdmin())
        {
            return RedirectToAction(nameof(Login));
        }

        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        order.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(OrderDetails), new { id = order.Id });
    }
} 