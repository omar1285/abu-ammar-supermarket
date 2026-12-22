namespace AbuAmmar.Api.Models;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int? InventoryBatchId { get; set; }
    public int? SaleItemId { get; set; }
    public int? SalesReturnItemId { get; set; }
    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public string? Reason { get; set; }
    public int PerformedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public InventoryBatch? InventoryBatch { get; set; }
    public SaleItem? SaleItem { get; set; }
    public SalesReturnItem? SalesReturnItem { get; set; }
    public User PerformedByUser { get; set; } = null!;
}
