using Microsoft.EntityFrameworkCore;
using Pos.Web.Data;
using Pos.Web.Features.Authentication.Core;
using Pos.Web.Features.Authentication.Port;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web;

public static class SeedData
{
    public static void Initialize(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        context.Database.EnsureCreated();

        if (context.Users.Any())
            return;

        var adminId = Guid.NewGuid();
        var cashierId = Guid.NewGuid();

        var users = new List<User>
        {
            new User
            {
                Id = adminId,
                Username = "admin",
                PasswordHash = passwordHasher.HashPassword("admin123"),
                FullName = "Administrator",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = cashierId,
                Username = "cashier",
                PasswordHash = passwordHasher.HashPassword("cashier123"),
                FullName = "Cashier User",
                Role = UserRole.Cashier,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);

        var foodCategoryId = Guid.NewGuid();
        var beverageCategoryId = Guid.NewGuid();
        var electronicsCategoryId = Guid.NewGuid();

        var categories = new List<Category>
        {
            new Category { Id = foodCategoryId, Name = "Food", Description = "Food products" },
            new Category { Id = beverageCategoryId, Name = "Beverages", Description = "Beverage products" },
            new Category { Id = electronicsCategoryId, Name = "Electronics", Description = "Electronic products" }
        };

        context.Categories.AddRange(categories);

        var products = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), Name = "Indomie Goreng", Sku = "FOD-001", Description = "Instant noodle goreng", Price = 3500, CategoryId = foodCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Indomie Rebus", Sku = "FOD-002", Description = "Instant noodle rebus", Price = 3500, CategoryId = foodCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Nasi Kucing", Sku = "FOD-003", Description = "Small rice portion with side dishes", Price = 8000, CategoryId = foodCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Roti Tawar", Sku = "FOD-004", Description = "White bread loaf", Price = 15000, CategoryId = foodCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Aqua 600ml", Sku = "BEV-001", Description = "Mineral water 600ml", Price = 4000, CategoryId = beverageCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Es Teh Manis", Sku = "BEV-002", Description = "Sweet iced tea", Price = 5000, CategoryId = beverageCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Kopi Susu", Sku = "BEV-003", Description = "Coffee with milk", Price = 12000, CategoryId = beverageCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Jeruk Segar", Sku = "BEV-004", Description = "Fresh orange juice", Price = 10000, CategoryId = beverageCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Charger Cable USB-C", Sku = "ELC-001", Description = "USB-C charging cable 1m", Price = 35000, CategoryId = electronicsCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = Guid.NewGuid(), Name = "Power Bank 10000mAh", Sku = "ELC-002", Description = "Portable power bank", Price = 125000, CategoryId = electronicsCategoryId, IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        context.Products.AddRange(products);

        var stocks = products.Select(p => new Stock
        {
            Id = Guid.NewGuid(),
            ProductId = p.Id,
            Quantity = 100,
            MinimumQuantity = 10,
            LastUpdated = DateTime.UtcNow
        }).ToList();

        context.Stocks.AddRange(stocks);

        context.SaveChanges();
    }
}
