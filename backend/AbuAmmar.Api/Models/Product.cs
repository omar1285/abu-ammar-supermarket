using System.ComponentModel.DataAnnotations.Schema;

namespace AbuAmmar.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public int CategoryId { get; set; }

    /// <summary>
    /// Current Weighted Average Cost (numeric(18,4)).
    /// </summary>
    public decimal PurchaseCost { get; set; }

    /// <summary>
    /// Current selling price in EGP (numeric(18,2)).
    /// </summary>
    public decimal SellingPrice { get; set; }

    /// <summary>
    /// Computed available stock summed from InventoryBatches.QuantityRemaining.
    /// Not persisted to the database; returns 0 when the product has no batches.
    /// </summary>
    [NotMapped]
    public decimal Quantity => InventoryBatches.Count == 0
        ? 0m
        : InventoryBatches.Sum(b => b.QuantityRemaining);

    public decimal LowStockThreshold { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<InventoryBatch> InventoryBatches { get; set; } = new List<InventoryBatch>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
