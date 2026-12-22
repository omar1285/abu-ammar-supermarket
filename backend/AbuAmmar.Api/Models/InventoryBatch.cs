namespace AbuAmmar.Api.Models;

public class InventoryBatch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int SupplierId { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal QuantityRemaining { get; set; }

    /// <summary>
    /// Actual acquisition cost per unit for this incoming batch (numeric(18,4)).
    /// </summary>
    public decimal UnitCost { get; set; }

    public DateTimeOffset ReceivedAt { get; set; }
    public DateOnly? ExpiryDate { get; set; }

    public Product Product { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
