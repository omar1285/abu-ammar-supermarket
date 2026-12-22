using AbuAmmar.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AbuAmmar.Api.Data;

/// <summary>
/// Deterministic demo catalog seed data (6 flat categories + 20 synthetic demo products).
/// Contains no inventory batches, stock movements, sales, users, or payments.
/// </summary>
public static class CatalogSeedData
{
    private static readonly DateTimeOffset SeedTimestamp =
        new(2026, 12, 20, 0, 0, 0, TimeSpan.Zero);

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "ألبان", IsActive = true },
            new Category { Id = 2, Name = "عصائر ومشروبات", IsActive = true },
            new Category { Id = 3, Name = "منظفات", IsActive = true },
            new Category { Id = 4, Name = "معلبات", IsActive = true },
            new Category { Id = 5, Name = "شيبسي ومقرمشات", IsActive = true },
            new Category { Id = 6, Name = "حلويات", IsActive = true }
        );

        modelBuilder.Entity<Product>().HasData(
            // ألبان (Dairy)
            new Product
            {
                Id = 1, Name = "لبن كامل الدسم 1 لتر", Barcode = "DEMO-0001", CategoryId = 1,
                PurchaseCost = 32.0000m, SellingPrice = 38.00m, LowStockThreshold = 10.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 2, Name = "زبادي طبيعي 105 جم", Barcode = "DEMO-0002", CategoryId = 1,
                PurchaseCost = 6.5000m, SellingPrice = 8.00m, LowStockThreshold = 15.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 3, Name = "جبنة بيضاء 250 جم", Barcode = "DEMO-0003", CategoryId = 1,
                PurchaseCost = 22.0000m, SellingPrice = 27.00m, LowStockThreshold = 8.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 4, Name = "زبدة طبيعي 200 جم", Barcode = "DEMO-0004", CategoryId = 1,
                PurchaseCost = 55.0000m, SellingPrice = 65.00m, LowStockThreshold = 5.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },

            // عصائر ومشروبات (Juices)
            new Product
            {
                Id = 5, Name = "عصير مانجو 1 لتر", Barcode = "DEMO-0005", CategoryId = 2,
                PurchaseCost = 24.0000m, SellingPrice = 30.00m, LowStockThreshold = 10.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 6, Name = "عصير برتقال 200 مل", Barcode = "DEMO-0006", CategoryId = 2,
                PurchaseCost = 7.0000m, SellingPrice = 9.00m, LowStockThreshold = 20.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 7, Name = "عصير تفاح 1 لتر", Barcode = "DEMO-0007", CategoryId = 2,
                PurchaseCost = 23.5000m, SellingPrice = 29.00m, LowStockThreshold = 10.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },

            // منظفات (Cleaning Products)
            new Product
            {
                Id = 8, Name = "صابون مواعين 1 لتر", Barcode = "DEMO-0008", CategoryId = 3,
                PurchaseCost = 28.0000m, SellingPrice = 35.00m, LowStockThreshold = 8.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 9, Name = "مسحوق غسيل 1 كجم", Barcode = "DEMO-0009", CategoryId = 3,
                PurchaseCost = 62.0000m, SellingPrice = 75.00m, LowStockThreshold = 6.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 10, Name = "كلور منظف 1 لتر", Barcode = "DEMO-0010", CategoryId = 3,
                PurchaseCost = 18.0000m, SellingPrice = 23.00m, LowStockThreshold = 8.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },

            // معلبات (Canned Foods)
            new Product
            {
                Id = 11, Name = "فول مدمس 400 جم", Barcode = "DEMO-0011", CategoryId = 4,
                PurchaseCost = 14.0000m, SellingPrice = 18.00m, LowStockThreshold = 12.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 12, Name = "تونة قطع 170 جم", Barcode = "DEMO-0012", CategoryId = 4,
                PurchaseCost = 42.0000m, SellingPrice = 52.00m, LowStockThreshold = 10.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 13, Name = "صلصة طماطم 320 جم", Barcode = "DEMO-0013", CategoryId = 4,
                PurchaseCost = 19.0000m, SellingPrice = 24.00m, LowStockThreshold = 10.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 14, Name = "ساردين معلب 125 جم", Barcode = "DEMO-0014", CategoryId = 4,
                PurchaseCost = 26.0000m, SellingPrice = 33.00m, LowStockThreshold = 8.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },

            // شيبسي ومقرمشات (Chips & Snacks)
            new Product
            {
                Id = 15, Name = "شيبسي بالملح عائلي", Barcode = "DEMO-0015", CategoryId = 5,
                PurchaseCost = 11.5000m, SellingPrice = 15.00m, LowStockThreshold = 15.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 16, Name = "شيبسي بالجبنة متوسط", Barcode = "DEMO-0016", CategoryId = 5,
                PurchaseCost = 7.5000m, SellingPrice = 10.00m, LowStockThreshold = 20.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 17, Name = "بسكويت مالح 100 جم", Barcode = "DEMO-0017", CategoryId = 5,
                PurchaseCost = 9.0000m, SellingPrice = 12.00m, LowStockThreshold = 15.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },

            // حلويات (Sweets)
            new Product
            {
                Id = 18, Name = "شوكولاتة بالحليب 45 جم", Barcode = "DEMO-0018", CategoryId = 6,
                PurchaseCost = 16.0000m, SellingPrice = 20.00m, LowStockThreshold = 12.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 19, Name = "بسكويت بالشوكولاتة 80 جم", Barcode = "DEMO-0019", CategoryId = 6,
                PurchaseCost = 10.0000m, SellingPrice = 13.00m, LowStockThreshold = 15.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            },
            new Product
            {
                Id = 20, Name = "كيك محشو بالفانيليا", Barcode = "DEMO-0020", CategoryId = 6,
                PurchaseCost = 6.0000m, SellingPrice = 8.00m, LowStockThreshold = 20.000m,
                IsActive = true, CreatedAt = SeedTimestamp, UpdatedAt = SeedTimestamp
            }
        );
    }
}
