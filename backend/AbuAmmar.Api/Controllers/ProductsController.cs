using AbuAmmar.Api.Data;
using AbuAmmar.Api.DTOs.Products;
using AbuAmmar.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbuAmmar.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] bool includeInactive = false,
        [FromQuery] string? search = null)
    {
        var query = _db.Products.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern) ||
                (p.Barcode != null && EF.Functions.ILike(p.Barcode, pattern)));
        }

        var products = await query
            .OrderBy(p => p.Id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Barcode = p.Barcode,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                PurchaseCost = p.PurchaseCost,
                SellingPrice = p.SellingPrice,
                Quantity = p.InventoryBatches.Sum(b => (decimal?)b.QuantityRemaining) ?? 0m,
                LowStockThreshold = p.LowStockThreshold,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Barcode = p.Barcode,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                PurchaseCost = p.PurchaseCost,
                SellingPrice = p.SellingPrice,
                Quantity = p.InventoryBatches.Sum(b => (decimal?)b.QuantityRemaining) ?? 0m,
                LowStockThreshold = p.LowStockThreshold,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto input)
    {
        var name = input.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest(new { message = "Product name cannot be empty." });
        }

        var barcode = string.IsNullOrWhiteSpace(input.Barcode)
            ? null
            : input.Barcode.Trim();

        var category = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == input.CategoryId);

        if (category is null || !category.IsActive)
        {
            return BadRequest(new { message = "Category does not exist or is inactive." });
        }

        if (barcode is not null)
        {
            var barcodeExists = await _db.Products.AnyAsync(p => p.Barcode == barcode);
            if (barcodeExists)
            {
                return Conflict(new { message = "A product with this barcode already exists." });
            }
        }

        var now = DateTimeOffset.UtcNow;
        var product = new Product
        {
            Name = name,
            Barcode = barcode,
            CategoryId = input.CategoryId,
            PurchaseCost = input.PurchaseCost,
            SellingPrice = input.SellingPrice,
            LowStockThreshold = input.LowStockThreshold,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Barcode = product.Barcode,
            CategoryId = product.CategoryId,
            CategoryName = category.Name,
            PurchaseCost = product.PurchaseCost,
            SellingPrice = product.SellingPrice,
            Quantity = 0m,
            LowStockThreshold = product.LowStockThreshold,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto input)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        var name = input.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest(new { message = "Product name cannot be empty." });
        }

        var barcode = string.IsNullOrWhiteSpace(input.Barcode)
            ? null
            : input.Barcode.Trim();

        var category = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == input.CategoryId);

        if (category is null || (input.CategoryId != product.CategoryId && !category.IsActive))
        {
            return BadRequest(new { message = "Category does not exist or is inactive." });
        }

        if (barcode is not null)
        {
            var duplicateBarcode = await _db.Products
                .AnyAsync(p => p.Id != id && p.Barcode == barcode);
            if (duplicateBarcode)
            {
                return Conflict(new { message = "Another product with this barcode already exists." });
            }
        }

        product.Name = name;
        product.Barcode = barcode;
        product.CategoryId = input.CategoryId;
        product.PurchaseCost = input.PurchaseCost;
        product.SellingPrice = input.SellingPrice;
        product.LowStockThreshold = input.LowStockThreshold;
        product.IsActive = input.IsActive;
        product.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();

        var quantity = await _db.InventoryBatches
            .Where(b => b.ProductId == product.Id)
            .SumAsync(b => (decimal?)b.QuantityRemaining) ?? 0m;

        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Barcode = product.Barcode,
            CategoryId = product.CategoryId,
            CategoryName = category.Name,
            PurchaseCost = product.PurchaseCost,
            SellingPrice = product.SellingPrice,
            Quantity = quantity,
            LowStockThreshold = product.LowStockThreshold,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };

        return Ok(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        product.IsActive = false;
        product.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
