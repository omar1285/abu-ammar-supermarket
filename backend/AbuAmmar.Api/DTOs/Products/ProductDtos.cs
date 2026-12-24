using System.ComponentModel.DataAnnotations;

namespace AbuAmmar.Api.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal PurchaseCost { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal Quantity { get; set; }
    public decimal LowStockThreshold { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class CreateProductDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Barcode { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(0, 999999999999.9999)]
    public decimal PurchaseCost { get; set; }

    [Range(0, 999999999999.99)]
    public decimal SellingPrice { get; set; }

    [Range(0, 999999999999.999)]
    public decimal LowStockThreshold { get; set; }
}

public class UpdateProductDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Barcode { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(0, 999999999999.9999)]
    public decimal PurchaseCost { get; set; }

    [Range(0, 999999999999.99)]
    public decimal SellingPrice { get; set; }

    [Range(0, 999999999999.999)]
    public decimal LowStockThreshold { get; set; }

    public bool IsActive { get; set; } = true;
}
