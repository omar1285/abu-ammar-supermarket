namespace AbuAmmar.Api.Models;

public class SalesReturnItem
{
    public int Id { get; set; }
    public int SalesReturnId { get; set; }
    public int SaleItemId { get; set; }
    public decimal Quantity { get; set; }
    public ReturnItemCondition Condition { get; set; }

    /// <summary>
    /// Refunded amount for this returned line item in EGP (numeric(18,2)).
    /// </summary>
    public decimal RefundAmount { get; set; }

    public SalesReturn SalesReturn { get; set; } = null!;
    public SaleItem SaleItem { get; set; } = null!;
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
