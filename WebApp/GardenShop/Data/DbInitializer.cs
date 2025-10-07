using GardenShop.Models;
using Microsoft.AspNetCore.Identity;

namespace GardenShop.Data;

public static class DbInitializer
{
    public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if we already have data
        if (context.Categories.Any())
        {
            return;
        }

        // Create categories
        var categories = new Category[]
        {
            new Category { Name = "Семена овощей", Description = "Широкий выбор семян овощных культур" },
            new Category { Name = "Семена цветов", Description = "Семена для создания красивого цветника" },
            new Category { Name = "Саженцы", Description = "Саженцы плодовых деревьев и кустарников" },
            new Category { Name = "Инвентарь", Description = "Садовый инвентарь и инструменты" },
            new Category { Name = "Удобрения", Description = "Органические и минеральные удобрения" }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Create products
        var products = new Product[]
        {
            new Product
            {
                Name = "Томат 'Бычье сердце'",
                Description = "Крупноплодный сорт томатов с мясистыми плодами",
                Price = 89.90M,
                CategoryId = categories[0].Id,
                ImageUrl = "/images/products/tomato.jpg",
                IsAvailable = true,
                StockQuantity = 100,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Огурец 'Конкурент'",
                Description = "Скороспелый сорт огурцов для открытого грунта",
                Price = 69.90M,
                CategoryId = categories[0].Id,
                ImageUrl = "/images/products/cucumber.jpg",
                IsAvailable = true,
                StockQuantity = 150,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Астра 'Королевская смесь'",
                Description = "Смесь крупноцветковых астр различных оттенков",
                Price = 129.90M,
                CategoryId = categories[1].Id,
                ImageUrl = "/images/products/aster.jpg",
                IsAvailable = true,
                StockQuantity = 80,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Яблоня 'Антоновка'",
                Description = "Зимний сорт яблони с крупными плодами",
                Price = 1299.90M,
                CategoryId = categories[2].Id,
                ImageUrl = "/images/products/apple-tree.jpg",
                IsAvailable = true,
                StockQuantity = 30,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Лопата штыковая",
                Description = "Прочная штыковая лопата с деревянным черенком",
                Price = 899.90M,
                CategoryId = categories[3].Id,
                ImageUrl = "/images/products/shovel.jpg",
                IsAvailable = true,
                StockQuantity = 50,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Name = "Компост органический",
                Description = "Натуральное органическое удобрение",
                Price = 399.90M,
                CategoryId = categories[4].Id,
                ImageUrl = "/images/products/compost.jpg",
                IsAvailable = true,
                StockQuantity = 200,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // Create roles
        var roles = new[] { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create admin user
        var adminEmail = "admin@gardenshop.ru";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
} 